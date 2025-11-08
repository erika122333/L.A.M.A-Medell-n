using Google.Cloud.Firestore;
using LAMA_API.Models;
using Microsoft.AspNetCore.Http;

namespace LAMA_API.Services
{
    public class FirestoreService
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FirestoreService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

            // 🔹 Cargar credenciales de Firebase (asegúrate que la ruta exista en el despliegue)
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "firebase-key.json");
            Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", path);

            _firestoreDb = FirestoreDb.Create("lama-medellin");
        }

        // -----------------------
        // Helpers
        // -----------------------

        private string? GetUserId()
        {
            return _httpContextAccessor.HttpContext?.Items["UserId"]?.ToString();
        }

        private string? GetOrganizationId()
        {
            return _httpContextAccessor.HttpContext?.Items["OrganizationId"]?.ToString();
        }

        private string? GetUserRole()
        {
            return _httpContextAccessor.HttpContext?.Items["UserRole"]?.ToString();
        }

        private CollectionReference GetOrganizationCollection(string organizationId)
        {
            if (string.IsNullOrEmpty(organizationId))
                throw new ArgumentNullException(nameof(organizationId));

            return _firestoreDb
                .Collection("organizations")
                .Document(organizationId)
                .Collection("miembros");
        }

        private CollectionReference GetUserCollection(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                throw new ArgumentNullException(nameof(userId));

            return _firestoreDb
                .Collection("users")
                .Document(userId)
                .Collection("miembros");
        }

        private void NormalizeDates(Miembro miembro)
        {
            DateTime Safe(DateTime? d) => d ?? DateTime.UtcNow;

            if (miembro.FechaIngreso != default)
                miembro.FechaIngreso = Safe(miembro.FechaIngreso).ToUniversalTime();

            if (miembro.FechaNacimiento != default)
                miembro.FechaNacimiento = Safe(miembro.FechaNacimiento).ToUniversalTime();

            if (miembro.FechaExpedicionLicenciaConduccion != default)
                miembro.FechaExpedicionLicenciaConduccion = Safe(miembro.FechaExpedicionLicenciaConduccion).ToUniversalTime();

            if (miembro.FechaExpedicionSOAT != default)
                miembro.FechaExpedicionSOAT = Safe(miembro.FechaExpedicionSOAT).ToUniversalTime();
        }

        // -----------------------
        // API pública usada por el controller
        // -----------------------

        public async Task<List<Miembro>> GetAllByUserAsync(string? userId = null)
        {
            userId ??= GetUserId();
            var organizationId = GetOrganizationId();

            if (string.IsNullOrEmpty(userId)) 
                throw new UnauthorizedAccessException("Usuario no autenticado");

            if (string.IsNullOrEmpty(organizationId))
            {
                var snapshot = await GetUserCollection(userId).GetSnapshotAsync();
                return snapshot.Documents
                    .Where(d => d.Exists)
                    .Select(d =>
                    {
                        var miembro = d.ConvertTo<Miembro>();
                        miembro.Id = d.Id;
                        miembro.UserId ??= userId;
                        return miembro;
                    })
                    .ToList();
            }

            var orgSnapshot = await GetOrganizationCollection(organizationId).GetSnapshotAsync();

            return orgSnapshot.Documents
                .Where(d => d.Exists)
                .Select(d =>
                {
                    var miembro = d.ConvertTo<Miembro>();
                    miembro.Id = d.Id;
                    miembro.OrganizationId = organizationId;
                    return miembro;
                })
                .ToList();
        }

        public async Task<Miembro?> GetByIdAsync(string? userId, string id)
        {
            userId ??= GetUserId();
            var organizationId = GetOrganizationId();

            if (string.IsNullOrEmpty(userId)) 
                throw new UnauthorizedAccessException("Usuario no autenticado");

            DocumentReference docRef;

            if (!string.IsNullOrEmpty(organizationId))
            {
                docRef = GetOrganizationCollection(organizationId).Document(id);
            }
            else
            {
                docRef = GetUserCollection(userId).Document(id);
            }

            var snap = await docRef.GetSnapshotAsync();
            if (!snap.Exists) return null;

            var miembro = snap.ConvertTo<Miembro>();
            miembro.Id = snap.Id;
            
            if (!string.IsNullOrEmpty(organizationId))
                miembro.OrganizationId = organizationId;
            else
                miembro.UserId ??= userId;
                
            return miembro;
        }

        public async Task<Miembro> AddAsync(Miembro miembro)
        {
            var userId = GetUserId();
            var organizationId = GetOrganizationId();
            var userRole = GetUserRole();

            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("Usuario no autenticado");

            if (!string.IsNullOrEmpty(organizationId))
            {
                if (!OrganizationRoles.CanEditMember(userRole ?? ""))
                    throw new UnauthorizedAccessException("No tienes permisos para agregar miembros");

                miembro.OrganizationId = organizationId;
                miembro.UserId = userId;
            }
            else
            {
                miembro.UserId = userId;
            }

            NormalizeDates(miembro);

            DocumentReference docRef;
            
            if (!string.IsNullOrEmpty(organizationId))
            {
                docRef = await GetOrganizationCollection(organizationId).AddAsync(miembro);
            }
            else
            {
                docRef = await GetUserCollection(userId).AddAsync(miembro);
            }

            miembro.Id = docRef.Id;
            return miembro;
        }

        public async Task UpdateAsync(string? userId, string id, Miembro miembro)
        {
            userId ??= GetUserId();
            var organizationId = GetOrganizationId();
            var userRole = GetUserRole();

            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("Usuario no autenticado");

            if (!string.IsNullOrEmpty(organizationId))
            {
                if (!OrganizationRoles.CanEditMember(userRole ?? ""))
                    throw new UnauthorizedAccessException("No tienes permisos para editar miembros");

                miembro.OrganizationId = organizationId;
            }

            NormalizeDates(miembro);
            miembro.Id = id;
            miembro.UserId = userId;

            DocumentReference docRef;
            
            if (!string.IsNullOrEmpty(organizationId))
            {
                docRef = GetOrganizationCollection(organizationId).Document(id);
            }
            else
            {
                docRef = GetUserCollection(userId).Document(id);
            }

            await docRef.SetAsync(miembro, SetOptions.Overwrite);
        }

        public async Task DeleteAsync(string? userId, string id)
        {
            userId ??= GetUserId();
            var organizationId = GetOrganizationId();
            var userRole = GetUserRole();

            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("Usuario no autenticado");

            if (!string.IsNullOrEmpty(organizationId))
            {
                if (!OrganizationRoles.CanDeleteMember(userRole ?? ""))
                    throw new UnauthorizedAccessException("No tienes permisos para eliminar miembros");
            }

            DocumentReference docRef;
            
            if (!string.IsNullOrEmpty(organizationId))
            {
                docRef = GetOrganizationCollection(organizationId).Document(id);
            }
            else
            {
                docRef = GetUserCollection(userId).Document(id);
            }

            await docRef.DeleteAsync();
        }
    }
}

using Google.Cloud.Firestore;
using LAMA_API.Models;

namespace LAMA_API.Service
{
    public class OrganizationService
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public OrganizationService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "firebase-key.json");
            Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", path);

            _firestoreDb = FirestoreDb.Create("lama-medellin");
        }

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

        public async Task<Organization> CreateAsync(Organization organization, string userId)
        {
            organization.OwnerId = userId;
            organization.CreatedAt = DateTime.UtcNow;
            organization.IsActive = true;

            if (string.IsNullOrEmpty(organization.Plan))
                organization.Plan = "free";

            if (organization.MemberLimit <= 0)
                organization.MemberLimit = 10;

            var docRef = await _firestoreDb.Collection("organizations").AddAsync(organization);
            organization.Id = docRef.Id;

            var orgMember = new OrganizationMember
            {
                UserId = userId,
                OrganizationId = docRef.Id,
                Role = OrganizationRoles.Owner,
                JoinedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _firestoreDb
                .Collection("organizations")
                .Document(docRef.Id)
                .Collection("members")
                .AddAsync(orgMember);

            return organization;
        }

        public async Task<Organization?> GetByIdAsync(string organizationId)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("Usuario no autenticado");

            var membership = await GetUserMembershipAsync(organizationId, userId);
            if (membership == null)
                throw new UnauthorizedAccessException("No tienes acceso a esta organización");

            var docRef = _firestoreDb.Collection("organizations").Document(organizationId);
            var snapshot = await docRef.GetSnapshotAsync();

            if (!snapshot.Exists)
                return null;

            return snapshot.ConvertTo<Organization>();
        }

        public async Task<List<Organization>> GetUserOrganizationsAsync(string userId)
        {
            var orgsSnapshot = await _firestoreDb
                .CollectionGroup("members")
                .WhereEqualTo("UserId", userId)
                .WhereEqualTo("IsActive", true)
                .GetSnapshotAsync();

            var organizations = new List<Organization>();

            foreach (var doc in orgsSnapshot.Documents)
            {
                var orgMember = doc.ConvertTo<OrganizationMember>();
                var org = await GetByIdAsync(orgMember.OrganizationId);
                
                if (org != null && org.IsActive)
                {
                    organizations.Add(org);
                }
            }

            return organizations;
        }

        public async Task<OrganizationMember?> GetUserMembershipAsync(string organizationId, string userId)
        {
            var snapshot = await _firestoreDb
                .Collection("organizations")
                .Document(organizationId)
                .Collection("members")
                .WhereEqualTo("UserId", userId)
                .Limit(1)
                .GetSnapshotAsync();

            if (snapshot.Count == 0)
                return null;

            return snapshot.Documents[0].ConvertTo<OrganizationMember>();
        }

        public async Task<bool> UpdateAsync(string organizationId, Organization organization)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("Usuario no autenticado");

            var membership = await GetUserMembershipAsync(organizationId, userId);
            if (membership == null || !OrganizationRoles.CanManageOrganization(membership.Role))
                throw new UnauthorizedAccessException("No tienes permisos para editar esta organización");

            organization.UpdatedAt = DateTime.UtcNow;

            var docRef = _firestoreDb.Collection("organizations").Document(organizationId);
            await docRef.SetAsync(organization, SetOptions.MergeAll);

            return true;
        }

        public async Task<bool> DeleteAsync(string organizationId)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("Usuario no autenticado");

            var membership = await GetUserMembershipAsync(organizationId, userId);
            if (membership == null || !OrganizationRoles.CanManageOrganization(membership.Role))
                throw new UnauthorizedAccessException("No tienes permisos para eliminar esta organización");

            var docRef = _firestoreDb.Collection("organizations").Document(organizationId);
            
            var update = new Dictionary<string, object>
            {
                { "IsActive", false },
                { "UpdatedAt", DateTime.UtcNow }
            };

            await docRef.UpdateAsync(update);

            return true;
        }

        public async Task<List<OrganizationMember>> GetOrganizationMembersAsync(string organizationId)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("Usuario no autenticado");

            var membership = await GetUserMembershipAsync(organizationId, userId);
            if (membership == null)
                throw new UnauthorizedAccessException("No tienes acceso a esta organización");

            var snapshot = await _firestoreDb
                .Collection("organizations")
                .Document(organizationId)
                .Collection("members")
                .WhereEqualTo("IsActive", true)
                .GetSnapshotAsync();

            return snapshot.Documents
                .Select(d => d.ConvertTo<OrganizationMember>())
                .ToList();
        }

        public async Task<OrganizationMember> AddMemberAsync(string organizationId, string userId, string role, string email)
        {
            if (!OrganizationRoles.IsValidRole(role))
                throw new ArgumentException($"Rol inválido: {role}");

            var currentUserId = GetUserId();
            if (string.IsNullOrEmpty(currentUserId))
                throw new UnauthorizedAccessException("Usuario no autenticado");

            var currentMembership = await GetUserMembershipAsync(organizationId, currentUserId);
            if (currentMembership == null || !OrganizationRoles.CanManageMembers(currentMembership.Role))
                throw new UnauthorizedAccessException("No tienes permisos para agregar miembros");

            var existingMember = await GetUserMembershipAsync(organizationId, userId);
            if (existingMember != null)
                throw new InvalidOperationException("El usuario ya es miembro de esta organización");

            var orgMember = new OrganizationMember
            {
                UserId = userId,
                OrganizationId = organizationId,
                Role = role,
                Email = email,
                JoinedAt = DateTime.UtcNow,
                IsActive = true,
                InvitedBy = currentUserId!
            };

            var docRef = await _firestoreDb
                .Collection("organizations")
                .Document(organizationId)
                .Collection("members")
                .AddAsync(orgMember);

            orgMember.Id = docRef.Id;
            return orgMember;
        }

        public async Task<bool> RemoveMemberAsync(string organizationId, string userId)
        {
            var currentUserId = GetUserId();
            if (string.IsNullOrEmpty(currentUserId))
                throw new UnauthorizedAccessException("Usuario no autenticado");

            var currentMembership = await GetUserMembershipAsync(organizationId, currentUserId);
            if (currentMembership == null || !OrganizationRoles.CanManageMembers(currentMembership.Role))
                throw new UnauthorizedAccessException("No tienes permisos para eliminar miembros");

            var memberToRemove = await GetUserMembershipAsync(organizationId, userId);
            if (memberToRemove == null)
                throw new InvalidOperationException("El usuario no es miembro de esta organización");

            if (memberToRemove.Role == OrganizationRoles.Owner)
                throw new InvalidOperationException("No se puede eliminar al propietario de la organización");

            var memberRef = _firestoreDb
                .Collection("organizations")
                .Document(organizationId)
                .Collection("members")
                .Document(memberToRemove.Id!);

            await memberRef.DeleteAsync();

            return true;
        }

        public async Task<bool> UpdateMemberRoleAsync(string organizationId, string userId, string newRole)
        {
            if (!OrganizationRoles.IsValidRole(newRole))
                throw new ArgumentException($"Rol inválido: {newRole}");

            var currentUserId = GetUserId();
            if (string.IsNullOrEmpty(currentUserId))
                throw new UnauthorizedAccessException("Usuario no autenticado");

            var currentMembership = await GetUserMembershipAsync(organizationId, currentUserId);
            if (currentMembership == null || !OrganizationRoles.CanManageOrganization(currentMembership.Role))
                throw new UnauthorizedAccessException("Solo el propietario puede cambiar roles");

            var memberToUpdate = await GetUserMembershipAsync(organizationId, userId);
            if (memberToUpdate == null)
                throw new InvalidOperationException("El usuario no es miembro de esta organización");

            if (memberToUpdate.Role == OrganizationRoles.Owner)
                throw new InvalidOperationException("No se puede cambiar el rol del propietario");

            var memberRef = _firestoreDb
                .Collection("organizations")
                .Document(organizationId)
                .Collection("members")
                .Document(memberToUpdate.Id!);

            await memberRef.UpdateAsync("Role", newRole);

            return true;
        }

        public async Task<int> GetMemberCountAsync(string organizationId)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("Usuario no autenticado");

            var membership = await GetUserMembershipAsync(organizationId, userId);
            if (membership == null)
                throw new UnauthorizedAccessException("No tienes acceso a esta organización");

            var snapshot = await _firestoreDb
                .Collection("organizations")
                .Document(organizationId)
                .Collection("members")
                .GetSnapshotAsync();

            return snapshot.Count;
        }

        public async Task<bool> CanAddMember(string organizationId)
        {
            var org = await GetByIdAsync(organizationId);
            if (org == null)
                return false;

            var currentCount = await GetMemberCountAsync(organizationId);
            return currentCount < org.MemberLimit;
        }
    }
}

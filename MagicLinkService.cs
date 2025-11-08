using Google.Cloud.Firestore;
using LAMA_API.Models;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LAMA_API.Services
{
    public class MagicLinkService
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly FirestoreService _firestoreService;

        public MagicLinkService(FirestoreService firestoreService)
        {
            _firestoreService = firestoreService;
            _firestoreDb = FirestoreDb.Create("lama-medellin");
        }

        public string GenerateSecureToken()
        {
            var randomBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }
            return Convert.ToBase64String(randomBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");
        }

        public async Task<MagicLinkToken?> CreateMagicLinkAsync(string cedula, string authenticatedUserId, int hoursValid = 24)
        {
            var miembro = await FindMiembroByCedulaAndUserIdAsync(cedula, authenticatedUserId);
            if (miembro == null)
                return null;

            var token = new MagicLinkToken
            {
                Token = GenerateSecureToken(),
                Cedula = cedula,
                UserId = miembro.UserId,
                MiembroId = miembro.Id ?? "",
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(hoursValid),
                IsUsed = false
            };

            var docRef = await _firestoreDb.Collection("magic_links").AddAsync(token);
            token.Id = docRef.Id;

            return token;
        }

        public async Task<MagicLinkToken?> ValidateTokenAsync(string token)
        {
            var query = _firestoreDb.Collection("magic_links")
                .WhereEqualTo("Token", token)
                .Limit(1);

            var snapshot = await query.GetSnapshotAsync();
            
            if (snapshot.Count == 0)
                return null;

            var doc = snapshot.Documents[0];
            var magicLink = doc.ConvertTo<MagicLinkToken>();
            magicLink.Id = doc.Id;

            if (magicLink.ExpiresAt < DateTime.UtcNow)
                return null;

            if (magicLink.IsUsed)
                return null;

            return magicLink;
        }

        public async Task<Miembro?> GetMiembroByTokenAsync(string token)
        {
            var magicLink = await ValidateTokenAsync(token);
            if (magicLink == null)
                return null;

            return await _firestoreService.GetByIdAsync(magicLink.UserId, magicLink.MiembroId);
        }

        public async Task<bool> UpdateMiembroByTokenAsync(string token, Miembro updatedMiembro)
        {
            var magicLink = await ValidateTokenAsync(token);
            if (magicLink == null)
                return false;

            updatedMiembro.Id = magicLink.MiembroId;
            updatedMiembro.UserId = magicLink.UserId;

            await _firestoreService.UpdateAsync(magicLink.UserId, magicLink.MiembroId, updatedMiembro);

            await MarkTokenAsUsedAsync(magicLink.Id);

            return true;
        }

        public async Task<bool> DeleteMiembroByTokenAsync(string token)
        {
            var magicLink = await ValidateTokenAsync(token);
            if (magicLink == null)
                return false;

            await _firestoreService.DeleteAsync(magicLink.UserId, magicLink.MiembroId);

            var docRef = _firestoreDb.Collection("magic_links").Document(magicLink.Id);
            await docRef.UpdateAsync("IsUsed", true);

            return true;
        }

        private async Task<Miembro?> FindMiembroByCedulaAndUserIdAsync(string cedula, string userId)
        {
            var miembrosSnapshot = await _firestoreDb
                .Collection("users")
                .Document(userId)
                .Collection("miembros")
                .WhereEqualTo("Cedula", cedula)
                .Limit(1)
                .GetSnapshotAsync();

            if (miembrosSnapshot.Count > 0)
            {
                var miembroDoc = miembrosSnapshot.Documents[0];
                var miembro = miembroDoc.ConvertTo<Miembro>();
                miembro.Id = miembroDoc.Id;
                miembro.UserId = userId;
                return miembro;
            }

            return null;
        }

        private async Task MarkTokenAsUsedAsync(string? tokenId)
        {
            if (string.IsNullOrEmpty(tokenId))
                return;

            var docRef = _firestoreDb.Collection("magic_links").Document(tokenId);
            await docRef.UpdateAsync("IsUsed", true);
        }
    }
}

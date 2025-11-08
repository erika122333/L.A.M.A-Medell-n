using Google.Cloud.Firestore;
using System;

namespace LAMA_API.Models
{
    [FirestoreData]
    public class MagicLinkToken
    {
        [FirestoreDocumentId]
        public string? Id { get; set; }

        [FirestoreProperty]
        public string Token { get; set; } = "";

        [FirestoreProperty]
        public string Cedula { get; set; } = "";

        [FirestoreProperty]
        public string UserId { get; set; } = "";

        [FirestoreProperty]
        public string MiembroId { get; set; } = "";

        private DateTime _expiresAt;
        [FirestoreProperty]
        public DateTime ExpiresAt
        {
            get => _expiresAt;
            set => _expiresAt = DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }

        private DateTime _createdAt;
        [FirestoreProperty]
        public DateTime CreatedAt
        {
            get => _createdAt;
            set => _createdAt = DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }

        [FirestoreProperty]
        public bool IsUsed { get; set; } = false;
    }
}

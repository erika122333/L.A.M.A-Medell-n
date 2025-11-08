using Google.Cloud.Firestore;
using System.ComponentModel.DataAnnotations;

namespace LAMA_API.Models
{
    [FirestoreData]
    public class Organization
    {
        [FirestoreDocumentId]
        public string? Id { get; set; }

        [FirestoreProperty, Required]
        public string Name { get; set; } = "";

        [FirestoreProperty]
        public string Description { get; set; } = "";

        [FirestoreProperty]
        public string Type { get; set; } = "motorcycle_club";

        [FirestoreProperty]
        public string City { get; set; } = "";

        [FirestoreProperty]
        public string Country { get; set; } = "Colombia";

        [FirestoreProperty]
        public string LogoUrl { get; set; } = "";

        [FirestoreProperty]
        public string OwnerId { get; set; } = "";

        [FirestoreProperty]
        public string Plan { get; set; } = "free";

        [FirestoreProperty]
        public int MemberLimit { get; set; } = 10;

        [FirestoreProperty]
        public bool IsActive { get; set; } = true;

        private DateTime _createdAt;
        [FirestoreProperty]
        public DateTime CreatedAt
        {
            get => _createdAt;
            set => _createdAt = DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }

        private DateTime? _updatedAt;
        [FirestoreProperty]
        public DateTime? UpdatedAt
        {
            get => _updatedAt;
            set => _updatedAt = value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : null;
        }

        [FirestoreProperty]
        public Dictionary<string, string> Settings { get; set; } = new Dictionary<string, string>();
    }
}

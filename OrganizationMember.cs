using Google.Cloud.Firestore;
using System.ComponentModel.DataAnnotations;

namespace LAMA_API.Models
{
    [FirestoreData]
    public class OrganizationMember
    {
        [FirestoreDocumentId]
        public string? Id { get; set; }

        [FirestoreProperty, Required]
        public string UserId { get; set; } = "";

        [FirestoreProperty, Required]
        public string OrganizationId { get; set; } = "";

        [FirestoreProperty, Required]
        public string Role { get; set; } = "member";

        [FirestoreProperty]
        public string Email { get; set; } = "";

        [FirestoreProperty]
        public string DisplayName { get; set; } = "";

        [FirestoreProperty]
        public bool IsActive { get; set; } = true;

        private DateTime _joinedAt;
        [FirestoreProperty]
        public DateTime JoinedAt
        {
            get => _joinedAt;
            set => _joinedAt = DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }

        [FirestoreProperty]
        public string InvitedBy { get; set; } = "";

        private DateTime? _lastAccessAt;
        [FirestoreProperty]
        public DateTime? LastAccessAt
        {
            get => _lastAccessAt;
            set => _lastAccessAt = value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : null;
        }
    }

    public static class OrganizationRoles
    {
        public const string Owner = "owner";
        public const string Admin = "admin";
        public const string Member = "member";
        public const string Viewer = "viewer";

        public static bool IsValidRole(string role)
        {
            return role == Owner || role == Admin || role == Member || role == Viewer;
        }

        public static bool CanManageMembers(string role)
        {
            return role == Owner || role == Admin;
        }

        public static bool CanEditMember(string role)
        {
            return role == Owner || role == Admin;
        }

        public static bool CanDeleteMember(string role)
        {
            return role == Owner || role == Admin;
        }

        public static bool CanManageOrganization(string role)
        {
            return role == Owner;
        }
    }
}

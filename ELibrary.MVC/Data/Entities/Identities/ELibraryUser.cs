using ELibrary.MVC.Common.Enums;
using Microsoft.AspNetCore.Identity;

namespace ELibrary.MVC.Data.Entities.Identities
{
    public class ELibraryUser : IdentityUser
    {
        public string? FullName { get; set; }
        public DateTime? DateOfBirth { get; set; }

        public GenderEnum Gender { get; set; }

        public string? Address { get; set; }
        public string? AvatarUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}

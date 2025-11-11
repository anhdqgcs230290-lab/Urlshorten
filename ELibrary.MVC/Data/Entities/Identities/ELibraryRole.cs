using Microsoft.AspNetCore.Identity;

namespace ELibrary.MVC.Data.Entities.Identities
{
    public class ELibraryRole : IdentityRole
    {
        public string? Description { get; set; }
        public string? DisplayName { get; set; }
        public bool IsActive { get; set; } = true;
        public int Level { get; set; } = 1;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}

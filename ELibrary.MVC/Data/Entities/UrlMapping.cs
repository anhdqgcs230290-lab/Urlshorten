using ELibrary.MVC.Data.Entities.Identities;
using Microsoft.Build.Framework;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrlShortenMVC.Data.Entities
{
    public class UrlMapping
    {
        public int Id { get; set; }

        [Required]
        public string OriginalUrl { get; set; } = string.Empty;

        [Required]
        public string ShortCode { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedAt { get; set; }

        public DateTime? ExpiredAt { get; set; }

        [Required]
        public bool IsActive { get; set; }

        public int ClickCount { get; set; }

        public DateTime? LastAccessedAt { get; set; }

        // Computed properties (NOT in database)
        [NotMapped]
        public bool IsExpired => ExpiredAt.HasValue && ExpiredAt.Value < DateTime.UtcNow;

        [NotMapped]
        public string DisplayUrl
        {
            get
            {
                if (OriginalUrl.Length > 50)
                    return OriginalUrl.Substring(0, 47) + "...";
                return OriginalUrl;
            }
        }
    }
}

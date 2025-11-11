// Common/Services/IUrlShortenerService.cs
using UrlShortenMVC.Data.Entities;
using System.Threading.Tasks;

namespace ELibrary.MVC.Common.Services
{
    public interface IUrlShortenerService
    {
        /// <summary>
        /// Creates a shortened URL with optional custom alias
        /// </summary>
        Task<UrlMapping> CreateShortUrlAsync(string originalUrl, string customAlias = null, DateTime? expiresAt = null);

        /// <summary>
        /// Retrieves URL mapping by short code
        /// </summary>
        Task<UrlMapping> GetByShortCodeAsync(string shortCode);

        /// <summary>
        /// Validates if URL is properly formatted
        /// </summary>
        bool IsValidUrl(string url);

        /// <summary>
        /// Generates a unique short code
        /// </summary>
        Task<string> GenerateUniqueShortCodeAsync(int length = 6);

        /// <summary>
        /// Checks if a short code is already taken
        /// </summary>
        Task<bool> IsShortCodeAvailableAsync(string shortCode);

        /// <summary>
        /// Checks if URL has expired
        /// </summary>
        bool IsExpired(UrlMapping urlMapping);

        /// <summary>
        /// Gets all active URLs with pagination
        /// </summary>
        Task<(List<UrlMapping> urls, int totalCount)> GetActiveUrlsAsync(int page = 1, int pageSize = 10);
    }
}
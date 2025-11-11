// Common/Services/UrlShortenerService.cs
using ELibrary.MVC.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UrlShortenMVC.Data.Entities;

namespace ELibrary.MVC.Common.Services
{
    public class UrlShortenerService : IUrlShortenerService
    {
        private readonly ELibraryDbContext _context;
        private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        private const int MaxRetries = 10;

        public UrlShortenerService(ELibraryDbContext context)
        {
            _context = context;
        }

        public async Task<UrlMapping> CreateShortUrlAsync(string originalUrl, string customAlias = null, DateTime? expiresAt = null)
        {
            if (!IsValidUrl(originalUrl))
            {
                throw new ArgumentException("Invalid URL format");
            }

            originalUrl = NormalizeUrl(originalUrl);

            // Generate meaningful short code from URL
            string shortCode = await GenerateShortCodeAsync(originalUrl);

            var urlMapping = new UrlMapping
            {
                OriginalUrl = originalUrl,
                ShortCode = shortCode,
                CreatedAt = DateTime.UtcNow,
                ExpiredAt = null, // No expiration
                IsActive = true,
                ClickCount = 0
            };

            _context.UrlMappings.Add(urlMapping);
            await _context.SaveChangesAsync();

            return urlMapping;
        }

        // Generate short codes from URL
        private async Task<string> GenerateShortCodeAsync(string url)
        {
            try
            {
                var uri = new Uri(url);

                // Extract meaningful parts from URL
                string domain = uri.Host.Replace("www.", "");
                string path = uri.AbsolutePath.TrimStart('/').TrimEnd('/');

                // Get keywords from domain and path
                List<string> keywords = new List<string>();

                // Add domain parts (e.g., "google.com" → "google")
                var domainParts = domain.Split('.').Where(p => p.Length > 2 && p != "com" && p != "org" && p != "net").ToList();
                keywords.AddRange(domainParts);

                // Add path parts (e.g., "/blog/my-post" → "blog", "my", "post")
                if (!string.IsNullOrEmpty(path))
                {
                    var pathParts = path.Split(new[] { '/', '-', '_' }, StringSplitOptions.RemoveEmptyEntries)
                        .Where(p => p.Length > 2)
                        .Take(3);
                    keywords.AddRange(pathParts);
                }

                // Clean and prepare keywords
                keywords = keywords.Select(k => CleanKeyword(k)).Where(k => k.Length >= 3).Take(3).ToList();

                if (keywords.Any())
                {
                    // Try different combinations of keywords
                    string[] attempts = new[]
                    {
                        string.Join("", keywords.Take(2)), // First 2 keywords
                        string.Join("", keywords.Take(1)) + GenerateRandomSuffix(3), // First keyword + random
                        keywords.First().Substring(0, Math.Min(4, keywords.First().Length)) + GenerateRandomSuffix(2), // Part of first + random
                    };

                    foreach (var attempt in attempts)
                    {
                        var code = attempt.ToLower();
                        if (code.Length >= 4 && code.Length <= 15)
                        {
                            // Check if available
                            if (await IsShortCodeAvailableAsync(code))
                            {
                                return code;
                            }

                            // Try with number suffix
                            for (int i = 1; i <= 99; i++)
                            {
                                var codeWithNum = code + i;
                                if (await IsShortCodeAvailableAsync(codeWithNum))
                                {
                                    return codeWithNum;
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // If meaningful generation fails, fall back to random
            }

            // Fallback: Generate readable random code
            return await GenerateUniqueShortCodeAsync(6);
        }

        private string CleanKeyword(string keyword)
        {
            // Remove non-alphanumeric characters
            keyword = Regex.Replace(keyword, @"[^a-zA-Z0-9]", "");

            // Remove common words
            string[] stopWords = { "the", "and", "for", "com", "www", "http", "https", "html", "php", "asp" };
            if (stopWords.Contains(keyword.ToLower()))
            {
                return "";
            }

            return keyword;
        }

        private string GenerateRandomSuffix(int length)
        {
            var bytes = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            var result = new StringBuilder(length);
            foreach (var b in bytes)
            {
                result.Append(Alphabet[b % Alphabet.Length]);
            }

            return result.ToString();
        }

        public async Task<UrlMapping> GetByShortCodeAsync(string shortCode)
        {
            if (string.IsNullOrWhiteSpace(shortCode))
                return null;

            var urlMapping = await _context.UrlMappings
                .FirstOrDefaultAsync(u => u.ShortCode == shortCode && u.IsActive);

            if (urlMapping != null && IsExpired(urlMapping))
            {
                urlMapping.IsActive = false;
                await _context.SaveChangesAsync();
                return null;
            }

            return urlMapping;
        }

        public async Task<bool> IncrementClickCountAsync(int urlId)
        {
            var urlMapping = await _context.UrlMappings.FindAsync(urlId);
            if (urlMapping == null)
                return false;

            urlMapping.ClickCount++;
            urlMapping.LastAccessedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public bool IsValidUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "https://" + url;
            }

            return Uri.TryCreate(url, UriKind.Absolute, out Uri uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }

        public async Task<string> GenerateUniqueShortCodeAsync(int length = 6)
        {
            string shortCode;
            int attempts = 0;

            do
            {
                shortCode = GenerateShortCode(length);
                attempts++;

                if (attempts > MaxRetries)
                {
                    length++;
                    attempts = 0;
                }

            } while (!await IsShortCodeAvailableAsync(shortCode));

            return shortCode;
        }

        public async Task<bool> IsShortCodeAvailableAsync(string shortCode)
        {
            return !await _context.UrlMappings.AnyAsync(u => u.ShortCode == shortCode);
        }

        public bool IsExpired(UrlMapping urlMapping)
        {
            return urlMapping.ExpiredAt.HasValue && urlMapping.ExpiredAt.Value < DateTime.UtcNow;
        }

        public async Task<(List<UrlMapping> urls, int totalCount)> GetActiveUrlsAsync(int page = 1, int pageSize = 10)
        {
            var query = _context.UrlMappings
                .Where(u => u.IsActive)
                .OrderByDescending(u => u.CreatedAt);

            var totalCount = await query.CountAsync();

            var urls = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (urls, totalCount);
        }

        private string GenerateShortCode(int length)
        {
            var bytes = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            var result = new StringBuilder(length);
            foreach (var b in bytes)
            {
                result.Append(Alphabet[b % Alphabet.Length]);
            }

            return result.ToString();
        }

        private string NormalizeUrl(string url)
        {
            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                return "https://" + url;
            }
            return url;
        }
    }
}
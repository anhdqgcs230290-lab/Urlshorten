using ELibrary.MVC.Common.Services;
using ELibrary.MVC.Data;
using ELibrary.MVC.ViewModels;
using ELibrary.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UrlShortenMVC.Data.Entities;
//using ELibrary.MVC.ViewModels;

namespace ELibrary.MVC.Controllers
{
    [Authorize]

    public class UrlsController : Controller
    {
        private readonly ELibraryDbContext _context;
        private readonly IUrlShortenerService _urlService;
        private readonly QrCodeService _qrCodeService;

        public UrlsController(
            IUrlShortenerService urlService,
            ELibraryDbContext context,
            QrCodeService qrCodeService)
        {
            _context = context;
            _urlService = urlService;
            _qrCodeService = qrCodeService;
        }

        // GET: Urls
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            var (urls, totalCount) = await _urlService.GetActiveUrlsAsync(page, pageSize);

            var viewModel = new UrlListViewModel
            {
                Urls = urls.Select(u => new UrlItemViewModel
                {
                    Id = u.Id,
                    OriginalUrl = u.OriginalUrl,
                    ShortCode = u.ShortCode,
                    ShortUrl = Url.Action("Redirect", "Urls", new { code = u.ShortCode }, Request.Scheme),
                    CreatedAt = u.CreatedAt,
                    IsActive = u.IsActive,
                }).ToList(),
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                TotalCount = totalCount,
                PageSize = pageSize
            };

            return View(viewModel);
            //return View(await _context.UrlMappings.ToListAsync());
        }

        // GET: Urls/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var urlMapping = await _context.UrlMappings
                .FirstOrDefaultAsync(m => m.Id == id);
            if (urlMapping == null)
            {
                return NotFound();
            }
            var daysSinceCreation = (DateTime.UtcNow - urlMapping.CreatedAt).Days;

            var viewModel = new UrlDetailsViewModel
            {
                Id = urlMapping.Id,
                OriginalUrl = urlMapping.OriginalUrl,
                ShortCode = urlMapping.ShortCode,
                ShortUrl = Url.Action("Redirect", "Urls", new { code = urlMapping.ShortCode }, Request.Scheme),
                CreatedAt = urlMapping.CreatedAt,
                IsActive = urlMapping.IsActive,
                DaysSinceCreation = daysSinceCreation
            };
            return View(viewModel);
        }

        // GET: Urls/Create
        public IActionResult Create()
        {
            return View(new CreateUrlViewModel());
        }

        // POST: Urls/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUrlViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var urlMapping = await _urlService.CreateShortUrlAsync(model.OriginalUrl);

                var shortUrl = Url.Action("RedirectToOriginal", "Urls", new { code = urlMapping.ShortCode }, Request.Scheme);

                string qrCodePath = string.Empty;
                try
                {
                    qrCodePath = _qrCodeService.Generate(urlMapping.OriginalUrl);
                }
                catch (Exception qrEx)
                {
                    Console.WriteLine($"QR Code generation failed: {qrEx.Message}");
                }

                var resultViewModel = new UrlResultViewModel
                {
                    Id = urlMapping.Id,
                    OriginalUrl = urlMapping.OriginalUrl,
                    ShortCode = urlMapping.ShortCode,
                    ShortUrl = shortUrl,
                    CreatedAt = urlMapping.CreatedAt,
                    QrCodePath = qrCodePath
                };

                return View("Success", resultViewModel);
            }
            catch (Exception ex)
            {
                var errorMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += " | " + ex.InnerException.Message;
                }
                ModelState.AddModelError("", errorMessage);
                return View(model);
            }
        }

        // GET: /{code} - The main redirect endpoint
        [HttpGet("/{code}")]
        public async Task<IActionResult> RedirectToOriginal(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return NotFound();
            }

            var urlMapping = await _urlService.GetByShortCodeAsync(code);

            if (urlMapping == null)
            {
                return NotFound("Short URL not found");
            }

            // Redirect to the original URL
            return Redirect(urlMapping.OriginalUrl);
        }

        // GET: Urls/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var urlMapping = await _context.UrlMappings.FindAsync(id);
            if (urlMapping == null)
            {
                return NotFound();
            }
            return View(urlMapping);
        }

        // POST: Urls/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,OriginalUrl,ShortCode,CreatedAt,ExpiredAt,IsActive")] UrlMapping urlMapping)
        {
            if (id != urlMapping.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Validate URL before updating
                    if (!_urlService.IsValidUrl(urlMapping.OriginalUrl))
                    {
                        ModelState.AddModelError("OriginalUrl", "Invalid URL format");
                        return View(urlMapping);
                    }

                    _context.Update(urlMapping);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "URL updated successfully!";
                    return RedirectToAction(nameof(Details), new { id = urlMapping.Id });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UrlMappingExists(urlMapping.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(urlMapping);
        }

        // GET: Urls/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var urlMapping = await _context.UrlMappings
                .FirstOrDefaultAsync(m => m.Id == id);
            if (urlMapping == null)
            {
                return NotFound();
            }

            return View(urlMapping);
        }

        // POST: Urls/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var urlMapping = await _context.UrlMappings.FindAsync(id);
            if (urlMapping != null)
            {
                _context.UrlMappings.Remove(urlMapping);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "URL deleted successfully!";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // API endpoint for checking if short code is available
        [HttpGet]
        public async Task<JsonResult> CheckShortCodeAvailability(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return Json(new { available = false, message = "Code cannot be empty" });
            }

            var isAvailable = await _urlService.IsShortCodeAvailableAsync(code);
            return Json(new { available = isAvailable });
        }

        private bool UrlMappingExists(int id)
        {
            return _context.UrlMappings.Any(e => e.Id == id);
        }
    }
}

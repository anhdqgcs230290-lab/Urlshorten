using ELibrary.MVC.Data;
using ELibrary.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELibrary.MVC.ViewComponents
{
    public class UrlList : ViewComponent
    {
        private readonly ELibraryDbContext _context;
        public UrlList(ELibraryDbContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var urls = await _context.UrlMappings
                .Select(m => new UrlResultViewModel
                {
                    Id = m.Id,
                    OriginalUrl = m.OriginalUrl,
                    ShortCode = m.ShortCode,
                })
                .ToArrayAsync();
            return View(urls);
        }
    }
}

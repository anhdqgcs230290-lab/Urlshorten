using ELibrary.MVC.Data;
using ELibrary.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ELibrary.MVC.ViewComponents
{
    public class MediaList : ViewComponent
    {
        private readonly ELibraryDbContext _context;
        public MediaList(ELibraryDbContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var media = await _context.Media
                .Select(m => new MediumVM
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    FileName = "/uploads/" + m.FileName,
                    Extension = m.Extension,
                })
                .ToArrayAsync();
            return View(media);
        }
    }
}

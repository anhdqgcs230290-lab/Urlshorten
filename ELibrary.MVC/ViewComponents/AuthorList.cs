using ELibrary.MVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ELibrary.MVC.ViewComponents
{
    public class AuthorList : ViewComponent
    {
        private readonly ELibraryDbContext _context;
        public AuthorList(ELibraryDbContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var authors = await _context.Authors
                //.OrderBy(a => a.FullName)
                .ToListAsync();

            return View(authors);
        }
    }
}

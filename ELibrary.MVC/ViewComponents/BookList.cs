using ELibrary.MVC.Data;
using ELibrary.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ELibrary.MVC.ViewComponents
{
    public class BookListViewComponent : ViewComponent
    {
        private readonly ELibraryDbContext _context;
        public BookListViewComponent(ELibraryDbContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var bookList = await _context.Books
                .Include(b =>b.Author)
                .Include(b => b.Category)
                .Select(b => new BookVM(b))
                //.Select(b => new BookVM
                //{
                //    Id = b.Id,
                //    Title = b.Title,
                //    Summary = b.Summary,
                //    Edition = b.Edition,
                //    DateOfPublish = b.DateOfPublish,
                //    AuthorId = b.AuthorId,
                //    Author = b.Author.FullName,
                //    CategoryId = b.CategoryId,
                //    Category = b.Category.Name,
                //})
                .AsNoTracking()
                .ToListAsync();
            return View(bookList);
        }
    }
}

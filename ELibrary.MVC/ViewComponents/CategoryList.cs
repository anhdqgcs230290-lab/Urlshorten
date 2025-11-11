using ELibrary.MVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Plugins;

namespace ELibrary.MVC.ViewComponents
{
    public class CategoryList : ViewComponent
    {
       
        private readonly ELibraryDbContext _dbContext;
        public CategoryList(ELibraryDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _dbContext.Categories
                .OrderBy(c => c.Position)
                .ToListAsync();
            //looks for Views / Shared / Components / CategoryList / Default.cshtml
            return View("CategoryView", categories);
            //return View(categories);
            //return View(nameof(CategoryView), categories);
        }
    }
}

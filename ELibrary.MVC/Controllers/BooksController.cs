using ELibrary.MVC.Common;
using ELibrary.MVC.Data;
using ELibrary.MVC.Data.Entities;
using ELibrary.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ELibrary.MVC.Controllers
{
    [Authorize]
    public class BooksController : Controller
    {
        private readonly ELibraryDbContext _context;

        public BooksController(ELibraryDbContext context)
        {
            _context = context;
        }

        // GET: Books
        public async Task<IActionResult> Index()
        {
            var eLibraryDbContext = _context.Books.Include(b => b.Author).Include(b => b.Category);
            return View(await eLibraryDbContext.ToListAsync());
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // GET: Books/Create
        public IActionResult Create()
        {
            ViewBag.AuthorId = new SelectList(_context.Authors, "Id", "FullName");
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // POST: Books/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookVM bookVM)
        {
            if (ModelState.IsValid)
            {

                var countBook = await _context.Books.CountAsync();
                var book = new Book
                {
                    AuthorId = bookVM.AuthorId,
                    CategoryId = bookVM.CategoryId,
                    DateOfPublish = bookVM.DateOfPublish,
                    Edition = bookVM.Edition,
                    Summary = bookVM.Summary?.Trim(),
                    Title = bookVM.Title.Trim(),
                    Position = ++countBook,
                };
                _context.Books.Add(book);

                var imageName = await ProcessMedia(bookVM.ImageFile);
                if (!string.IsNullOrEmpty(imageName))
                {
                    book.Image = imageName;
                }

                await _context.SaveChangesAsync();


                return RedirectToAction(nameof(Create));
            }
            ViewData["AuthorId"] = new SelectList(_context.Authors, "Id", "FullName", bookVM.AuthorId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", bookVM.CategoryId);
            return View(bookVM);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var book = await _context.Books.FindAsync(id);
            var bookVM = await _context.Books
                .Where(b => b.Id == id)
                .Select(b => new BookVM(b))
                //.Select(b => new BookVM
                //{
                //    Id = b.Id,
                //    AuthorId = b.AuthorId,
                //    CategoryId = b.CategoryId,
                //    DateOfPublish = b.DateOfPublish,
                //    Edition = b.Edition,
                //    Summary = b.Summary,
                //    Title = b.Title,
                //})
                .AsNoTracking()
                .SingleOrDefaultAsync();
            if (bookVM == null)
            {
                return NotFound();
            }
            ViewData["AuthorId"] = new SelectList(_context.Authors, "Id", "FullName", bookVM.AuthorId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", bookVM.CategoryId);
            return View(nameof(Create), bookVM);
        }

        // POST: Books/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookVM bookVM)
        {
            if (id != bookVM.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var book = await _context.Books
                        .Where(b => b.Id == id)
                        .SingleOrDefaultAsync();
                    if(book != null)
                    {
                        book.Title = bookVM.Title.Trim();
                        book.Summary = bookVM.Summary?.Trim();
                        book.AuthorId = bookVM.AuthorId;
                        book.CategoryId = bookVM.CategoryId;
                        book.Edition = bookVM.Edition;
                        book.DateOfPublish = bookVM.DateOfPublish;

                        var imageName = await ProcessMedia(bookVM.ImageFile);
                        if (!string.IsNullOrEmpty(imageName))
                        {
                            book.Image = imageName;
                        }

                        //_context.Update(book);
                        await _context.SaveChangesAsync();
                    }
                    
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookExists(bookVM.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Create));
            }
            ViewData["AuthorId"] = new SelectList(_context.Authors, "Id", "FullName", bookVM.AuthorId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", bookVM.CategoryId);
            return View(nameof(Create), bookVM);
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            return PartialView(book);
            //return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Reload()
        {
            //return ViewComponent(nameof(BookList));
            return ViewComponent("BookList");
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.Id == id);
        }

        private async Task<string> ProcessMedia(IFormFile? file)
        {
            string imageName = string.Empty;
            if (file != null && file.Length > 0)
            {
                //var file = bookVM.ImageFile;
                var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", AppConfigs.UPLOAD_FOLDER);
                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                var extension = Path.GetExtension(file.FileName);
                var fileNameWithoutExt = Path.GetFileNameWithoutExtension(file.FileName);
                imageName = Guid.NewGuid().ToString() + extension;

                //book.Image = imageName;

                var filePath = Path.Combine(uploadFolder, imageName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }
            }
            return imageName;
        }


    }
}

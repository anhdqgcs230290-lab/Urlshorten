using ELibrary.MVC.Data;
using ELibrary.MVC.Data.Entities;
using ELibrary.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ELibrary.MVC.Controllers
{
    [Authorize]
    public class AuthorsController : Controller
    {
        private readonly ELibraryDbContext _context;

        public AuthorsController(ELibraryDbContext context)
        {
            _context = context;
        }

        // GET: Authors
        public async Task<IActionResult> Index()
        {
            return View(await _context.Authors.ToListAsync());
        }

        // GET: Authors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var author = await _context.Authors
                .FirstOrDefaultAsync(m => m.Id == id);
            if (author == null)
            {
                return NotFound();
            }

            return View(author);
        }

        // GET: Authors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Authors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AuthorVM authorVM)
        {
            if (ModelState.IsValid)
            {
                var author = new Author
                {
                    FullName = authorVM.FullName.Trim(),
                    Gender = authorVM.Gender,
                    Address = authorVM.Address?.Trim(),
                    Email = authorVM.Email?.Trim(),
                    Phone = authorVM.Phone?.Trim(),
                };
                _context.Authors.Add(author);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Create));
            }
            return View(authorVM);
        }

        // GET: Authors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var author = await _context.Authors.FindAsync(id);
            var authorVM = await _context.Authors
                .Where(a => a.Id == id)
                .Select(a => new AuthorVM
                {
                    Id = a.Id,
                    FullName = a.FullName,
                    Gender = a.Gender,
                    Address = a.Address,
                    Email = a.Email,
                    Phone = a.Phone,
                })
                .SingleOrDefaultAsync();
            if (authorVM == null)
            {
                return NotFound();
            }
            return View(nameof(Create), authorVM);
        }

        // POST: Authors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AuthorVM authorVM)
        {
            if (id != authorVM.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var author = await _context.Authors
                        //.Where(a => a.Id == id)
                        .Where(a => a.Id.Equals(id))
                        .SingleOrDefaultAsync();
                    //_context.Update(author);
                    if (author != null)
                    {
                        author.FullName = authorVM.FullName.Trim();
                        author.Email = authorVM.Email?.Trim();
                        author.Phone = authorVM.Phone?.Trim();
                        author.Address = authorVM.Address?.Trim();
                    }
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AuthorExists(authorVM.Id))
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
            return View(nameof(Create), authorVM);
        }

        // GET: Authors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var author = await _context.Authors
                .FirstOrDefaultAsync(m => m.Id == id);
            if (author == null)
            {
                return NotFound();
            }

            return View(author);
        }

        // POST: Authors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author != null)
            {
                _context.Authors.Remove(author);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AuthorExists(int id)
        {
            return _context.Authors.Any(e => e.Id == id);
        }
    }
}

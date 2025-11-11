using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ELibrary.MVC.Data;
using ELibrary.MVC.Data.Entities;
using System.Diagnostics;
using ELibrary.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace ELibrary.MVC.Controllers
{
    [Authorize]
    public class CategoriesController : Controller
    {
        private readonly ELibraryDbContext _context;

        public CategoriesController(ELibraryDbContext context)
        {
            _context = context;
        }

        // GET: Categories
        public async Task<IActionResult> Index()
        {
            return View(await _context.Categories.ToListAsync());
        }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(m => m.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("Id,Name,Description,Position")] 
        public async Task<IActionResult> Create(CategoryVM categoryVM)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var countCategory = await _context.Categories.CountAsync();
                    var category = new Category
                    {
                        Name = categoryVM.Name.Trim(),
                        Description = categoryVM.Description?.Trim(),
                        Position = ++countCategory,
                    };
                    //category.Position = countCategory + 1;
                    //_context.Add(category);
                    _context.Categories.Add(category);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Create));
                }
                catch (Exception ex)
                {
                }

            }
            //else
            //{
            //    return View(category);
            //}
            return View(categoryVM);

        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            try
            {
                var stopWatch = new Stopwatch();
                stopWatch.Start();
                //var category = await _context.Categories.FindAsync(id);
                var categoryVM = await _context.Categories
                    .Where(c => c.Id == id)
                    .Select(c => new CategoryVM
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Description = c.Description,
                        Position = c.Position,
                    })
                    .AsNoTracking()
                    .SingleOrDefaultAsync();
                stopWatch.Stop();
                var mililSecond = stopWatch.Elapsed;
                if (categoryVM == null)
                {
                    return NotFound();
                }
                return View(nameof(Create), categoryVM);
            }
            catch
            //catch (Exception ex)
            {

                //throw;
            }
            return View(nameof(Create), null);

        }

        // POST: Categories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryVM categoryVM)
        {
            if (id != categoryVM.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var category = await _context.Categories.FindAsync(id);
                    //_context.Update(category);
                    if(category != null)
                    {
                        category.Name = categoryVM.Name.Trim();
                        category.Description = categoryVM.Description?.Trim();
                        await _context.SaveChangesAsync();
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(categoryVM.Id))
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
            return View(nameof(Create), categoryVM);
        }

        // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(m => m.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
    }
}

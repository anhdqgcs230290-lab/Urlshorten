using ELibrary.MVC.Common;
using ELibrary.MVC.Data;
using ELibrary.MVC.Data.Entities;
using ELibrary.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using SQLitePCL;

namespace ELibrary.MVC.Controllers
{
    public class MediaController : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ELibraryDbContext _dbContext;
        public MediaController(IWebHostEnvironment environment, ELibraryDbContext dbContext)
        {
            _environment = environment;
            _dbContext = dbContext;
        }


        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Upload()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(MediaUploadVM mediaUploadVM)
        {
            if(ModelState.IsValid)
            {
                var file = mediaUploadVM.MediaFile;
                if(file != null && file.Length > 0)
                {
                    long maxSize = (long)5 * 1024 * 1024 * 1024;
                    long fileSize = file.Length; // tính bằng byte
                    if(fileSize > maxSize)
                    {
                        ModelState.AddModelError(string.Empty, "File size exceeds the 5GB limit.");
                        return View(mediaUploadVM);
                    }

                    var allowedExtensions = new List<string> { ".jpg", ".jpeg", ".png", ".gif", ".mp4", ".mp3", ".pdf", ".docx", ".xlsx" };

                    // Thư mục lưu file (wwwroot/uploads)
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, AppConfigs.UPLOAD_FOLDER);
                    if(!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    // Tên file duy nhất để tránh trùng lặp
                    var extension = Path.GetExtension(file.FileName);
                    if(!allowedExtensions.Contains(extension.ToLower()))
                    {
                        ModelState.AddModelError(string.Empty, "Unsupported file type.");
                        return View(mediaUploadVM);
                    }

                    var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
                    var uniqueFileName = Guid.NewGuid().ToString() + extension;

                    var newMedia = new Medium
                    {
                        Name = fileNameWithoutExtension,
                        Description = mediaUploadVM.Description,
                        FileName = uniqueFileName,
                        Extension = extension
                    };
                    await _dbContext.Media.AddAsync(newMedia);
                    await _dbContext.SaveChangesAsync();

                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    // Lưu file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    return RedirectToAction(nameof(Upload));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Please select a valid media file.");
                }
            }
            return View(mediaUploadVM);
        }





    }
}

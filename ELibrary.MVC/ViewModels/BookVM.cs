using ELibrary.MVC.Common;
using ELibrary.MVC.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ELibrary.MVC.ViewModels
{
    [Bind("Id,Title,Summary,ImageFile,DateOfPublish,Edition,AuthorId,CategoryId")]
    public class BookVM
    {
        public BookVM()
        {

        }
        public BookVM(Book b)
        {
            Id = b.Id;
            Title = b.Title;
            Summary = b.Summary;
            AuthorId = b.AuthorId;
            CategoryId = b.CategoryId;
            DateOfPublish = b.DateOfPublish;
            Edition = b.Edition;
            Position = b.Position;
            Author = b.Author?.FullName;
            Category = b.Category?.Name;
            Image = b.Image != null ? "/" + AppConfigs.UPLOAD_FOLDER + "/" + b.Image : null;
        }
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Summary { get; set; }

        public string? Image { get; set; }
        public IFormFile? ImageFile { get; set; }

        public DateTime DateOfPublish { get; set; }
        public int Edition { get; set; }
        public int Position { get; set; }


        //=== Navigation Properties ===//
        public int AuthorId { get; set; }
        public string? Author { get; set; }

        public int CategoryId { get; set; }
        public string? Category { get; set; }
    }
}

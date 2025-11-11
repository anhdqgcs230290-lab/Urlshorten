using System.Xml.Schema;

namespace ELibrary.MVC.Data.Entities
{
    public class Book
    {
        //=== Properties ===//
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Summary { get; set; }

        public string? Image { get; set; }

        public DateTime DateOfPublish { get; set; }
        public int Edition { get; set; }
        public int Position { get; set; }

        //=== Navigation Properties ===//
        public int AuthorId { get; set; }
        public virtual Author? Author { get; set; }

        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }
    }
}

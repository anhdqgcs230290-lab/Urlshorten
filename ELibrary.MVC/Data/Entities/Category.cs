using System.Collections.ObjectModel;

namespace ELibrary.MVC.Data.Entities
{
    /// <summary>
    /// Thực thể Danh mục sách
    /// </summary>
    public class Category
    {
        public Category()
        {
            Books = new Collection<Book>();
        }
        //=== Properties ===//
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Position { get; set; }

        //=== Navigation Properties ===//
        public virtual ICollection<Book> Books { get; set; }
    }
}

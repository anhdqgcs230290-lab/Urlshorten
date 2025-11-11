using System.Collections.ObjectModel;

namespace ELibrary.MVC.Data.Entities
{
    public class Author
    {
        public Author()
        {
            Books = new Collection<Book>();
            //Books = new List<Book>();
            //Books = new HashSet<Book>();
            //Books = new ObservableCollection<Book>();
        }
        //=== Properties ===//

        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Gender { get; set; }

        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        //=== Navigation Properties ===//
        public virtual ICollection<Book> Books { get; set; }
        //public virtual ICollection<Book> Books { get; set; } = new Collection<Book>();
    }
}

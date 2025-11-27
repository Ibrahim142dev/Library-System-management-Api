using System.ComponentModel.DataAnnotations;

namespace LibrarySystemApi.DAL.Entity
{
    public class Author
    {
        public int Id { get; set; }
        [Required,MaxLength(100)]
        public string Name { get; set; }
        [Required, MaxLength(500)]
        public string Biography { get; set; }

        //================= the relation
        public List<Book> Books { get; set; }

        //============ another better way 
        //public ICollection<Book> Books { get; set; }

    }
}

using System.ComponentModel.DataAnnotations;

namespace LibrarySystemApi.DAL.Entity
{
    public class Book
    {
        
        public int Id { get; set; }
        [Required,MaxLength(100)]
        public string BookName { get; set; }
        [Required, MaxLength(500)]
        public string Description { get; set; }
        public bool IsAvailable { get; set; } = true;

        //==================== the relation
        public int AuthorId { get; set; }
        public Author AuthorName { get; set; }

        public List<Loan>? loans { get; set; }

    }
}

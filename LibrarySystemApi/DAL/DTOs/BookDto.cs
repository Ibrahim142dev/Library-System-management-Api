using System.ComponentModel.DataAnnotations;

namespace LibrarySystemApi.DAL.DTOs
{
    public class BookDto
    {

        public int Id { get; set; }
        public string BookName { get; set; }
        public string? Description { get; set; }
        public bool IsAvailable { get; set; } = true;
        public int AuthorId { get; set; }

    }
}

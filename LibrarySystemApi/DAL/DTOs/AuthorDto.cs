using System.ComponentModel.DataAnnotations;

namespace LibrarySystemApi.DAL.DTOs
{
    public class AuthorDto
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Biography { get; set; }
        public int BookId { get; set; }


    }
}

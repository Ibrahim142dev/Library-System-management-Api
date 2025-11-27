namespace LibrarySystemApi.DAL.DTOs
{
    public class LoanDto
    {

        public int Id { get; set; }
        public string BorrowerName { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int BookId { get; set; }



    }
}

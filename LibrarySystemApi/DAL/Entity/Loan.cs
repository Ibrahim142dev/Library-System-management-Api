namespace LibrarySystemApi.DAL.Entity
{
    public class Loan
    {
        public int Id { get; set; }
        public string BorrowerName { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get; set; }

        //==================== the relation
        public int BookId { get; set; }
        public Book? book { get; set; }


    }
}

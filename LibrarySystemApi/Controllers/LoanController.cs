using AutoMapper;
using LibrarySystemApi.DAL;
using LibrarySystemApi.DAL.DTOs;
using LibrarySystemApi.DAL.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystemApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly LibraryDbContext db;
        private readonly IMapper mapper;

        public LoanController(LibraryDbContext db , IMapper mapper )
        {
            this.db = db;
            this.mapper = mapper;
        }

        //[HttpPost("Borrow")]
        //public async Task<IActionResult> Borrow([FromBody] Loan brr)
        //{
        //    var TheBook = await db.books.FindAsync(Loan.BookId);
        //    if (TheBook == null || !Book.IsAvailable)
        //        return BadRequest("Book Is Not Available");

        //    Book.IsAvailable = true;
        //    db.loans.Add(brr);
        //    await db.SaveChangesAsync();

        //    return Ok(brr);
        //}



        [HttpPost("Borrow")]
        public async Task<IActionResult> BorrowBook([FromBody] Loan loan)
        {
            var book = await db.books.FindAsync(loan.BookId);
            if (book == null || !book.IsAvailable)
                return BadRequest("Book not available");

            book.IsAvailable = false;

            // ضبط تاريخ الاستعارة
            loan.BorrowDate = DateTime.Now;

            db.loans.Add(loan);
            await db.SaveChangesAsync();

            // رجّع DTO
            var result = mapper.Map<LoanDto>(loan);
            return Ok(result);
        }
        
        [HttpPut("Return/{loanId}")]
        public async Task<IActionResult> ReturnBook(int loanId)
        {
            var loan = await db.loans.Include(l => l.book).FirstOrDefaultAsync(l => l.Id == loanId);
            if (loan == null) return NotFound("Loan not found");


            loan.IsReturned = true;
            loan.ReturnDate = DateTime.Now;

            loan.book.IsAvailable = true;

            await db.SaveChangesAsync();

            var result = mapper.Map<LoanDto>(loan);
            return Ok(result);
        }
    }
}

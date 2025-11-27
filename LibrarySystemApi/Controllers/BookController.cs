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
    public class BookController : ControllerBase
    {
        private readonly LibraryDbContext db;
        private readonly IMapper mapper;

        public BookController(LibraryDbContext db , IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var data = db.books.ToList();
            var res = mapper.Map<List<BookDto>>(data);
            return Ok(res);
        }
        [HttpPost("Create")]
        public IActionResult Create(BookDto bookdto)
        {
            var data = mapper.Map<Book>(bookdto);
            db.books.Add(data);
            db.SaveChanges();

            var res = mapper.Map<Book>(data);
            return Ok(res);
        }

        [HttpPut("Edit")]
        public IActionResult Edit([FromBody] BookDto bookdto, int id) 
        {
            var book = db.books.FindAsync(id);
            if (book == null)
                return NotFound("Book not found");

            mapper.Map(bookdto, book);   // Update Existing Entity
            //var data = mapper.Map<Book>(bookdto);
            db.SaveChanges();
            var res = mapper.Map<Book>(book);

            return Ok(res);
        }
        [HttpDelete("Delete")]
        public IActionResult Delete(int id) 
        {
            var book = db.books.Find(id);
            if (book == null)
                return NotFound("Book not found");

            var res = db.books.Remove(book);
            db.SaveChanges();
            return Ok(new { massege = "The Book Has Been Deleted" });
        }
        
    }
}

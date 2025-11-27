using AutoMapper;
using LibrarySystemApi.DAL;
using LibrarySystemApi.DAL.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystemApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class authorsController : ControllerBase
    {
        private readonly LibraryDbContext db;
        private readonly IMapper mapper;


        public authorsController(LibraryDbContext db , IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }


        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var data = db.authors.ToList();
            return Ok(data);
        }
        [HttpPost("Create")]
        public IActionResult Create(Author author)
        {
            var data = db.authors.Add(author);
            db.SaveChanges();
            return Ok(data);
        }
        //[HttpPut("Edit")]
        //public IActionResult Edit([FromBody] Author author)
        //{
        //    var data = db.authors.Update(author);
        //    db.SaveChanges();
        //    return Ok(data);
        //}
        [HttpDelete("Delete")]
        public IActionResult Delete(int id)
        {
            var data = db.authors.Find(id);
            db.authors.Remove(data);
            db.SaveChanges();
            return Ok(new { massege = "The Author Has Been Deleted" });
        }
    }
}

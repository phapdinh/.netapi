using DotNetAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace DotNetAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BooksController : ControllerBase
    {
        static private List<Book> books = new List<Book> {
            new Book
            {
                Id = 1,
                Title = "Test",
                Author = "Peter",
                YearPublished = 1990
            },
            new Book
            {
                Id = 2,
                Title = "Second",
                Author = "Adam",
                YearPublished = 1991
            },
            new Book
            {
                Id = 3,
                Title = "Third",
                Author = "Morgan",
                YearPublished = 1981
            }
        };
        [HttpGet]
        public ActionResult<List<Book>> GetBooks()
        {
            return Ok(books);
        }
        [HttpGet("{id}")]
        public ActionResult<List<Book>> GetBooksById(int id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);
            if (book == null)
                return NotFound();

            return Ok(book);
        }
    }
}

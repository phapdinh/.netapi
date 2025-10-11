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
        public ActionResult<List<Book>> GetBookById(int id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);
            if (book == null)
                return NotFound();

            return Ok(book);
        }
        [HttpPost]
        public ActionResult<Book> AddBook(Book newBook)
        {
            if (newBook == null)
                return BadRequest();

            books.Add(newBook);
            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id}, newBook);
        }
        [HttpPut]
        public IActionResult UpdateBook(Book updatedBook)
        {
            var book = books.FirstOrDefault(x => x.Id == updatedBook.Id);
            if (book == null)
                return NotFound();
            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.YearPublished = updatedBook.YearPublished;

            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);
            if (book == null)
                return NotFound();
            books.Remove(book);
            return NoContent();
        }
    }
}

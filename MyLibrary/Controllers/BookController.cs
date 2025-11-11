using Microsoft.AspNetCore.Mvc;
using MyLibrary.Entities;
using MyLibrary.Services;

namespace MyLibrary.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly BookService _bookService;

    public BookController(BookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_bookService.GetBooksAsync());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var book = _bookService.GetBookByIdAsync(id);
        return book == null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public IActionResult Add(Book book)
    {
        _bookService.AddBookAsync(book);
        return Ok("Book added successfully");
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Book book)
    {
        var existing = _bookService.GetBookByIdAsync(id);
        if (existing == null) return NotFound();

        book.Id = id;
        _bookService.UpdateBookAsync(book);
        return Ok("Book updated successfully");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var existing = _bookService.GetBookByIdAsync(id);
        if (existing == null) return NotFound();

        _bookService.DeleteBookAsync(id);
        return Ok("Book deleted successfully");
    }
}
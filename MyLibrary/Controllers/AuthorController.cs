using Microsoft.AspNetCore.Mvc;
using MyLibrary.Entities;
using MyLibrary.Services;

namespace MyLibrary.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorController : ControllerBase
{
    private readonly AuthorService _authorService;

    public AuthorController()
    {
        _authorService = new AuthorService();
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var authors = _authorService.GetAuthorsAsync();
        return Ok(authors);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var author = _authorService.GetAuthorByIdAsync(id);
        if (author == null)
            return NotFound($"Author with ID {id} not found");
        return Ok(author);
    }

    [HttpPost]
    public IActionResult Add(Author author)
    {
        _authorService.AddAuthorAsync(author);
        return CreatedAtAction(nameof(GetById), new { id = author.Id }, author);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Author author)
    {
        var existing = _authorService.GetAuthorByIdAsync(id);
        if (existing == null)
            return NotFound($"Author with ID {id} not found");

        author.Id = id;
        _authorService.UpdateAuthorAsync(author);
        return Ok("Author updated successfully");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var existing = _authorService.GetAuthorByIdAsync(id);
        if (existing == null)
            return NotFound($"Author with ID {id} not found");

        _authorService.DeleteAuthorAsync(id);
        return Ok("Author deleted successfully");
    }
}
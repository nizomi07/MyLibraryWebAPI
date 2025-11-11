using Microsoft.AspNetCore.Mvc;
using MyLibrary.Entities;
using MyLibrary.Services;

namespace MyLibrary.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookLoanController : ControllerBase
{
    private readonly BookLoanServiceService _loanService;

    public BookLoanController(BookLoanServiceService loanService)
    {
        _loanService = loanService;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_loanService.GetBookLoans());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var loan = _loanService.GetBookLoanById(id);
        return loan == null ? NotFound() : Ok(loan);
    }

    [HttpPost]
    public IActionResult Add(BookLoan loan)
    {
        _loanService.AddBookLoan(loan);
        return Ok("Book loan added successfully");
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, BookLoan loan)
    {
        var existing = _loanService.GetBookLoanById(id);
        if (existing == null) return NotFound();

        loan.Id = id;
        _loanService.UpdateBookLoan(loan);
        return Ok("Book loan updated successfully");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var existing = _loanService.GetBookLoanById(id);
        if (existing == null) return NotFound();

        _loanService.DeleteBookLoan(id);
        return Ok("Book loan deleted successfully");
    }
}
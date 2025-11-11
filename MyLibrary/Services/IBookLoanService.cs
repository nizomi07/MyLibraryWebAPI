using MyLibrary.Entities;

namespace MyLibrary.Services;

public interface IBookLoanService
{
    public void AddBookLoan(BookLoan bookLoan);
    public void UpdateBookLoan(BookLoan bookLoan);
    public void DeleteBookLoan(int bookLoanId);
    public BookLoan? GetBookLoanById(int bookLoanId);
    public List<BookLoan> GetBookLoans();
}
using Dapper;
using MyLibrary.Data;
using MyLibrary.Entities;

namespace MyLibrary.Services;

public class BookLoanServiceService : IBookLoanService
{
    private readonly DataContext _context;
    public BookLoanServiceService()
    {
        _context = new DataContext();
    }
    
    public void AddBookLoan(BookLoan bookLoan)
    {
        using var connection = _context.GetConnection();
        connection.Open();

        string insertQuery = "INSERT INTO bookLoan(bookId, userId, loanDate, returnDate)  VALUES(@bookId, @userId, @loanDate, @returnDate)";
        connection.ExecuteAsync(insertQuery, new { bookLoan.BookId, bookLoan.UserId, bookLoan.LoanDate, bookLoan.ReturnDate });
    }

    public void UpdateBookLoan(BookLoan bookLoan)
    {
        using var connection = _context.GetConnection();
        connection.Open();

        string updateQuery = "UPDATE bookLoan set bookId,  userId, loanDate, returnDate where Id = @bookLoanId";
        connection.ExecuteAsync(updateQuery, new { bookLoan.BookId, bookLoan.UserId, bookLoan.LoanDate, bookLoan.ReturnDate, bookLoan.Id });
    }

    public void DeleteBookLoan(int bookLoanId)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string deleteQuery =  "DELETE FROM bookLoan WHERE Id = @bookLoanId";
        connection.ExecuteAsync(deleteQuery, new { bookLoanId });
    }

    public BookLoan? GetBookLoanById(int bookLoanId)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        string query = "SELECT * FROM bookLoan WHERE Id = @bookLoanId";
        return connection.QueryFirstOrDefault<BookLoan>(query, new { bookLoanId });
    }

    public List<BookLoan> GetBookLoans()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string selectQuery = "SELECT * FROM bookLoan";
        return connection.Query<BookLoan>(selectQuery).ToList();
    }
}
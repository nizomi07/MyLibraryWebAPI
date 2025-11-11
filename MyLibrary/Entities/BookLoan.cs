namespace MyLibrary.Entities;

public class BookLoan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int UserId { get; set; }
    public DateTime LoanDate { get; set; }
    public DateTime ReturnDate { get; set; }
    
    public BookLoan() { }

    public BookLoan(int bookId, int userId, DateTime loanDate, DateTime returnDate)
    {
        BookId = bookId;
        UserId = userId;
        LoanDate = loanDate;
        ReturnDate = returnDate;
    }
}

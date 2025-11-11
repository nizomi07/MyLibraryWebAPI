namespace MyLibrary.Services;
using MyLibrary.Entities;

public interface IBookService
{
    public void AddBookAsync(Book book);
    public void  UpdateBookAsync(Book book);
    public void DeleteBookAsync(int bookId);
    public Book? GetBookByIdAsync(int bookId);
    public List<Book> GetBooksAsync();
}
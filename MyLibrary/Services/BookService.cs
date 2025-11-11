using Dapper;
using MyLibrary.Data;
using MyLibrary.Entities;

namespace MyLibrary.Services;

public class BookService : IBookService
{
    private readonly DataContext _context;

    public BookService()
    {
        _context = new DataContext();
    }
    
    public void AddBookAsync(Book book)
    {
        using var connection = _context.GetConnection();
        connection.Open();

        string insertQuery = "INSERT INTO book(title, publishedYear, genre, authorId) VALUES(@title, @publishedYear, @genre, @authorId)";
        
        connection.ExecuteAsync(insertQuery, new { book.Title, book.PublishedYear, book.Genre, book.AuthorId });
    }

    public void UpdateBookAsync(Book book)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string updateQuery = "UPDATE book set title = @title, genre = @genre, authorId = @authorId where id = @id";
        connection.ExecuteAsync(updateQuery, new { book.Title, book.Genre, book.AuthorId, book.Id });
    }

    public void DeleteBookAsync(int bookId)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string deleteQuery = "DELETE FROM book WHERE id = @id";
        connection.ExecuteAsync(deleteQuery, new { bookId });
    }

    public Book? GetBookByIdAsync(int bookId)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        string getQuery = "SELECT * FROM book WHERE id = @id";
        return connection.QueryFirstOrDefault<Book>(getQuery, new { bookId });
    }

    public List<Book> GetBooksAsync()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string selectQuery = "SELECT * FROM book";
        return connection.Query<Book>(selectQuery).ToList();
    }
}
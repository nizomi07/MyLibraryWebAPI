using Dapper;
using MyLibrary.Data;
using MyLibrary.Entities;

namespace MyLibrary.Services;

public class AuthorService : IAuthorService
{
    private readonly DataContext _context;

    public AuthorService()
    {
        _context = new DataContext();
    }
    
    public void AddAuthorAsync(Author author)
    {
        using var connection = _context.GetConnection();
        connection.Open();

        string insertQuery = "INSERT INTO author(fullname, birthDate, country) VALUES(@fullname, @birthDate, @country)";

        connection.ExecuteAsync(insertQuery, new { author.FullName, author.BirthDate, author.Country });
    }

    public void UpdateAuthorAsync(Author author)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string updateQuery = "UPDATE author set fullname = @fullname, birthDate = @birthDate, country = @country where id = @id";
        connection.ExecuteAsync(updateQuery, new { author.FullName, author.BirthDate, author.Country, author.Id });
    }

    public void DeleteAuthorAsync(int authorId)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string deleteQuery = "DELETE FROM author WHERE id = @id";
        connection.ExecuteAsync(deleteQuery, new { authorId });
    }

    public Author? GetAuthorByIdAsync(int authorId)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string getQuery = "SELECT * FROM author WHERE id = @id";
        return connection.QueryFirstOrDefault<Author>(getQuery, new { authorId });
    }

    public List<Author> GetAuthorsAsync()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string selectQuery = "SELECT * FROM  author";
        return connection.Query<Author>(selectQuery).ToList();
    }
}
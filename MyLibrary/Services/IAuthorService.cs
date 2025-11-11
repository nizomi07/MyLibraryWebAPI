using MyLibrary.Entities;

namespace MyLibrary.Services;

public interface IAuthorService
{
    public void AddAuthorAsync(Author author);
    public void  UpdateAuthorAsync(Author author);
    public void DeleteAuthorAsync(int authorId);
    public Author? GetAuthorByIdAsync(int authorId);
    public List<Author> GetAuthorsAsync();
}
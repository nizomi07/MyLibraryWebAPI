namespace MyLibrary.Entities;

public class Book
{
    public  int Id { get; set; }
    public string? Title { get; set; }
    public int PublishedYear { get; set; } 
    public string? Genre { get; set; }
    public int AuthorId { get; set; }
    
    public Book() { }

    public Book(string title, int publishedYear, string genre, int authorId)
    {
        Title = title;
        PublishedYear = publishedYear;
        Genre = genre;
        AuthorId = authorId;
    }
}
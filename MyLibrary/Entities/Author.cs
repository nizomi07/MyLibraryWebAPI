namespace MyLibrary.Entities;

public class Author
{
    public int Id { get; set; }
    public string? FullName { get; set; }
    public DateTime BirthDate { get; set; }
    public string? Country { get; set; }
    
    public Author() { }

    public Author(string fullname, DateTime birthDate, string country)
    {
        FullName = fullname;
        BirthDate = birthDate;
        Country = country;
    }
}
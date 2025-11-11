namespace MyLibrary.Entities;

public class Users
{
    public int Id { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public DateTime RegisteredAt { get; set; }
    
    public Users() { }

    public Users(string fullName, string? email, DateTime registeredAt)
    {
        FullName = fullName;
        Email = email;
        RegisteredAt = registeredAt;
    }
}
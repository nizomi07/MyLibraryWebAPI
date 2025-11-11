using Dapper;
using MyLibrary.Data;
using MyLibrary.Entities;

namespace MyLibrary.Services;

public class UserService : IUserService
{
    private readonly DataContext  _context;

    public UserService()
    {
        _context = new DataContext();
    }
    
    public void AddUserAsync(Users user)
    {
        using var connection = _context.GetConnection();
        connection.Open();

        string insertQuery = "INSERT INTO users (fullname, email, registeredAt) VALUES (@fullname, @email, @registeredAt);";
        connection.ExecuteAsync(insertQuery, new { user.FullName, user.Email, user.RegisteredAt });
    }

    public void UpdateUserAsync(Users user)
    {
        using var connection = _context.GetConnection();
        connection.Open();

        string updateQuery = "UPDATE user SET fullname = @fullname, email = @email, registeredAt = @registeredAt WHERE id = @id;";
        connection.ExecuteAsync(updateQuery, new { user.FullName, user.Email, user.RegisteredAt });
    }

    public void DeleteUserAsync(int userId)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string deleteQuery = "DELETE FROM user WHERE id = @id;";
        connection.ExecuteAsync(deleteQuery, new { userId });
    }

    public Users? GetUserByIdAsync(int userId)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string getQuery = "SELECT * FROM user WHERE id = @id;";
        return connection.QueryFirstOrDefault<Users>(getQuery, new { userId });
    }

    public List<Users> GetUsersAsync()
    {
        using var connextion = _context.GetConnection();
        connextion.Open();
        
        string selectQuery = "SELECT * FROM user;";
        return connextion.Query<Users>(selectQuery).ToList();
    }
}
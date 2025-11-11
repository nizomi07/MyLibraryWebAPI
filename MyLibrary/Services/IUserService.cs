namespace MyLibrary.Services;
using MyLibrary.Entities;

public interface IUserService
{
    public void AddUserAsync(Users user);
    public void UpdateUserAsync(Users user);
    public void DeleteUserAsync(int userId);
    public Users? GetUserByIdAsync(int userId);
    public List<Users> GetUsersAsync();
}
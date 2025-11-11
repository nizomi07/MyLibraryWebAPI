using Microsoft.AspNetCore.Mvc;
using MyLibrary.Entities;
using MyLibrary.Services;

namespace MyLibrary.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserService _userService;

    public UserController(UserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_userService.GetUsersAsync());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var user = _userService.GetUserByIdAsync(id);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public IActionResult Add(Users user)
    {
        _userService.AddUserAsync(user);
        return Ok("User added successfully");
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Users user)
    {
        var existing = _userService.GetUserByIdAsync(id);
        if (existing == null) return NotFound();

        user.Id = id;
        _userService.UpdateUserAsync(user);
        return Ok("User updated successfully");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var existing = _userService.GetUserByIdAsync(id);
        if (existing == null) return NotFound();

        _userService.DeleteUserAsync(id);
        return Ok("User deleted successfully");
    }
}
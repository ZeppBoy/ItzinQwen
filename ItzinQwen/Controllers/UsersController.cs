using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ItzinQwen.DTOs;
using ItzinQwen.Models;
using ItzinQwen.Data;
using Microsoft.EntityFrameworkCore;

namespace ItzinQwen.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public UsersController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("profile")]
    [Authorize]
    public async Task<ActionResult<UserDto>> GetProfile()
    {
        var userId = Guid.Parse(User.FindFirst("nameid")?.Value ?? string.Empty);
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        var userDto = new UserDto
        {
            UserId = user.UserId,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PreferredLanguage = user.PreferredLanguage,
            CreatedDate = user.CreatedDate,
            LastLoginDate = user.LastLoginDate,
            IsEmailVerified = user.IsEmailVerified
        };

        return Ok(userDto);
    }

    [HttpPut("profile")]
    [Authorize]
    public async Task<ActionResult<UserDto>> UpdateProfile(UserDto model)
    {
        var userId = Guid.Parse(User.FindFirst("nameid")?.Value ?? string.Empty);
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        // Update user properties
        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.PreferredLanguage = model.PreferredLanguage;

        await _context.SaveChangesAsync();

        var updatedUserDto = new UserDto
        {
            UserId = user.UserId,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PreferredLanguage = user.PreferredLanguage,
            CreatedDate = user.CreatedDate,
            LastLoginDate = user.LastLoginDate,
            IsEmailVerified = user.IsEmailVerified
        };

        return Ok(updatedUserDto);
    }
}
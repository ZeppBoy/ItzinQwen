using Microsoft.AspNetCore.Mvc;
using ItzinQwen.DTOs;
using ItzinQwen.Models;
using ItzinQwen.Data;
using ItzinQwen.Utilities;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace ItzinQwen.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly JwtUtils _jwtUtils;

    public AuthController(ApplicationDbContext context, JwtUtils jwtUtils)
    {
        _context = context;
        _jwtUtils = jwtUtils;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterUserDto model)
    {
        // Check if user already exists
        if (await _context.Users.AnyAsync(u => u.Email == model.Email))
        {
            return BadRequest(new AuthResponseDto 
            { 
                Success = false, 
                Message = "User with this email already exists" 
            });
        }

        // Create new user
        var user = new User
        {
            UserId = Guid.NewGuid(),
            Email = model.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
            FirstName = model.FirstName,
            LastName = model.LastName,
            PreferredLanguage = model.PreferredLanguage,
            CreatedDate = DateTime.UtcNow,
            IsEmailVerified = false // In a full implementation, this would be set via email verification
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Generate JWT token
        var token = _jwtUtils.GenerateToken(user);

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

        return Ok(new AuthResponseDto
        {
            Success = true,
            Message = "User registered successfully",
            Token = token,
            Expiration = DateTime.UtcNow.AddMinutes(1440), // Same as JWT expiration
            User = userDto
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginUserDto model)
    {
        // Find user by email
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
        
        if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
        {
            return Unauthorized(new AuthResponseDto
            {
                Success = false,
                Message = "Invalid email or password"
            });
        }

        // Update last login date
        user.LastLoginDate = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // Generate JWT token
        var token = _jwtUtils.GenerateToken(user);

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

        return Ok(new AuthResponseDto
        {
            Success = true,
            Message = "Login successful",
            Token = token,
            Expiration = DateTime.UtcNow.AddMinutes(1440), // Same as JWT expiration
            User = userDto
        });
    }
}
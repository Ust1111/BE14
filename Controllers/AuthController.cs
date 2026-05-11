using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoinBackend.Data;
using CoinBackend.Models;
using CoinBackend.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using CoinBackend.Exceptions;
using CoinBackend.Filters;

namespace CoinBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
[PostExceptionFilter]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;
    
    public AuthController(AppDbContext context, JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }
    
    // РЕГИСТРАЦИЯ
    [HttpPost("register")]
    //[PostExceptionFilter]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        // Проверяем, существует ли пользователь
        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
        {
            throw new PostUserNotFoundException("Email уже зарегистрирован" );
        }
        
        // Создаём нового пользователя
        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };
        
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        
        // Генерируем токен
        var token = _jwtService.GenerateToken(user);
        
        return Ok(new AuthResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Token = token
        });
    }
    
    // ЛОГИН
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new PostUserNotFoundException("Неверный email или пароль");
        }
        
        var token = _jwtService.GenerateToken(user);
        
        return Ok(new AuthResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Token = token
        });
    }
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteUser(int id)
    {
        // Проверяем, что пользователь удаляет сам себя
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (currentUserId == null || int.Parse(currentUserId) != id)
        {
            throw new PostUserNotFoundException("Вы можете удалить только свою учётную запись");
        }
        
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            throw new PostUserNotFoundException($"Пользователь с ID {id} не найден");
        }
        
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        
        return NoContent(); // 204 - успешное удаление
    }

    // ПРОВЕРКА ТОКЕНА (для фронта)
    [HttpGet("me")]
    [Authorize] 
    public async Task<IActionResult> GetMe()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();
        
        var user = await _context.Users.FindAsync(int.Parse(userId));
        if (user == null) return NotFound();
        
        return Ok(new { user.Id, user.Username, user.Email });
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendingAPI.Data;
using VendingAPI.Models;

namespace VendingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;

    public AuthController(AppDbContext db)
    {
        _db = db;
    }

    // POST: api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        // Ищем пользователя по логину
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Login == request.Login);

        if (user == null)
            return Unauthorized(new { message = "Неверный логин или пароль" });

        // Временное решение: пока без хеширования пароля
        // Позже добавим bcrypt

        return Ok(new
        {
            success = true,
            userId = user.UserID,
            fullName = user.FullName,
            role = user.Role
        });
    }
}

// Класс для запроса логина
public class LoginRequest
{
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
}
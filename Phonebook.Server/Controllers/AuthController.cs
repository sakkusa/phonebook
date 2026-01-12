using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Phonebook.Server.Data;
using Phonebook.Server.Models;
using Phonebook.Server.Services;

namespace Phonebook.Server.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;

    public AuthController(AppDbContext db, TokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest("Логин и пароль обязательны.");

        if (await _db.Users.AnyAsync(u => u.Username == req.Username))
            return BadRequest("Пользователь с таким логином уже существует.");

        var (hash, salt) = PasswordService.HashPassword(req.Password);
        var user = new User
        {
            Username = req.Username,
            PasswordHash = hash,
            Salt = salt
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        await LogAction(user.Id, "Register");
        return Ok(new { message = "Пользователь успешно зарегистрирован." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
        if (user == null || !PasswordService.VerifyPassword(req.Password, user.PasswordHash, user.Salt))
            return Unauthorized("Неверный логин или пароль.");

        var token = _tokenService.GenerateToken(user.Id, user.Username);
        await LogAction(user.Id, "Login");
        return Ok(new { token });
    }

    [HttpPatch("changepassword")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req)
    {
        var userId = GetUserIdFromClaims();
        var user = await _db.Users.FirstAsync(u => u.Id == userId);

        if (!PasswordService.VerifyPassword(req.OldPassword, user.PasswordHash, user.Salt))
            return Unauthorized("Старый пароль указан неверно.");

        var (hash, salt) = PasswordService.HashPassword(req.NewPassword);
        user.PasswordHash = hash;
        user.Salt = salt;
        await _db.SaveChangesAsync();

        await LogAction(userId, "ChangePassword");
        var newToken = _tokenService.GenerateToken(user.Id, user.Username);
        return Ok(new { token = newToken });
    }

    private int GetUserIdFromClaims() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    private async Task LogAction(int userId, string action)
    {
        _db.History.Add(new HistoryEntry { UserId = userId, Action = action });
        await _db.SaveChangesAsync();
    }

    public class RegisterRequest { public string Username { get; set; } = ""; public string Password { get; set; } = ""; }
    public class LoginRequest { public string Username { get; set; } = ""; public string Password { get; set; } = ""; }
    public class ChangePasswordRequest { public string OldPassword { get; set; } = ""; public string NewPassword { get; set; } = ""; }
}
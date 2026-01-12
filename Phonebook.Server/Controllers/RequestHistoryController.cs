using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Phonebook.Server.Data;
using Phonebook.Server.Models;
using Phonebook.Server.Services;

namespace Phonebook.Server.Controllers;

[ApiController]
[Route("history")]
[Authorize]
public class RequestHistoryController : ControllerBase
{
    private readonly AppDbContext _db;

    public RequestHistoryController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetHistory()
    {
        var userId = GetUserId();
        var history = await _db.History
            .Where(h => h.UserId == userId)
            .OrderByDescending(h => h.Timestamp)
            .ToListAsync();
        return Ok(history);
    }

    [HttpDelete]
    public async Task<IActionResult> ClearHistory()
    {
        var userId = GetUserId();
        var entries = await _db.History.Where(h => h.UserId == userId).ToListAsync();
        _db.History.RemoveRange(entries);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}
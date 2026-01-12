using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Phonebook.Server.Data;
using Phonebook.Server.Models;
using Phonebook.Server.Services;
using System.Text.RegularExpressions;

namespace Phonebook.Server.Controllers;

[ApiController]
[Route("contacts")]
[Authorize]
public class ContactController : ControllerBase
{
    private readonly AppDbContext _db;

    public ContactController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllContacts()
    {
        var userId = GetUserId();
        var contacts = await _db.Contacts.Where(c => c.UserId == userId).ToListAsync();
        await LogAction(userId, "ViewAllContacts");
        return Ok(contacts);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetContact(int id)
    {
        var userId = GetUserId();
        var contact = await _db.Contacts.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        if (contact == null)
            return NotFound("Контакт не найден.");
        await LogAction(userId, "ViewContact");
        return Ok(contact);
    }

    [HttpPost]
    public async Task<IActionResult> AddContact([FromBody] ContactRequest req)
    {
        if (string.IsNullOrEmpty(req.Phone) || !Regex.IsMatch(req.Phone, @"^\d{11}$"))
            return BadRequest("Номер телефона должен содержать ровно 11 цифр.");

        var userId = GetUserId();
        var contact = new Contact
        {
            UserId = userId,
            Name = req.Name ?? "",
            Phone = req.Phone,
            Email = req.Email,
            Address = req.Address
        };
        _db.Contacts.Add(contact);
        await _db.SaveChangesAsync();
        await LogAction(userId, "AddContact");
        return CreatedAtAction(nameof(GetContact), new { id = contact.Id }, contact);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateContact(int id, [FromBody] ContactRequest req)
    {
        if (string.IsNullOrEmpty(req.Phone) || !Regex.IsMatch(req.Phone, @"^\d{11}$"))
            return BadRequest("Номер телефона должен содержать ровно 11 цифр.");

        var userId = GetUserId();
        var contact = await _db.Contacts.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        if (contact == null)
            return NotFound("Контакт не найден.");

        contact.Name = req.Name ?? "";
        contact.Phone = req.Phone;
        contact.Email = req.Email;
        contact.Address = req.Address;
        await _db.SaveChangesAsync();
        await LogAction(userId, "UpdateContact");
        return Ok(contact);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteContact(int id)
    {
        var userId = GetUserId();
        var contact = await _db.Contacts.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        if (contact == null)
            return NotFound("Контакт не найден.");

        _db.Contacts.Remove(contact);
        await _db.SaveChangesAsync();
        await LogAction(userId, "DeleteContact");
        return Ok(new { message = "Контакт успешно удалён." });
    }

    [HttpPost("search")]
    public async Task<IActionResult> SearchContacts([FromBody] SearchRequest req)
    {
        var userId = GetUserId();
        var query = _db.Contacts.AsQueryable().Where(c => c.UserId == userId);

        if (!string.IsNullOrWhiteSpace(req.Query))
        {
            var q = req.Query.Trim().ToLower(); 
            query = query.Where(c =>
                c.Name.ToLower().Contains(q) ||
                c.Phone.Contains(q) ||
                (c.Email != null && c.Email.ToLower().Contains(q)) ||
                (c.Address != null && c.Address.ToLower().Contains(q))
            );
        }
        var results = await query.ToListAsync();
        await LogAction(userId, "SearchContact");
        return Ok(results);
    }

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    private async Task LogAction(int userId, string action)
    {
        _db.History.Add(new HistoryEntry { UserId = userId, Action = action });
        await _db.SaveChangesAsync();
    }

    public class ContactRequest
    {
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
        public string? Email { get; set; }
        public string? Address { get; set; }
    }

    public class SearchRequest
    {
        public string Query { get; set; } = "";
    }
}
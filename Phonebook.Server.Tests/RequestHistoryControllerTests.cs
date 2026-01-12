using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phonebook.Server.Controllers;
using Phonebook.Server.Data;
using Phonebook.Server.Models;
using Xunit;

namespace Phonebook.Server.Tests;

public class RequestHistoryControllerTests
{
    private static ClaimsPrincipal CreateUserClaims(int userId) =>
        new(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "test"));

    [Fact]
    public async Task FT_017_GetHistory_ShouldReturnOk_WhenHistoryExists()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        context.History.Add(new HistoryEntry { UserId = 1, Action = "Login", Timestamp = DateTime.UtcNow });
        await context.SaveChangesAsync();

        var claims = CreateUserClaims(1);
        var httpContext = new DefaultHttpContext { User = claims };
        var controller = new RequestHistoryController(context)
        {
            ControllerContext = new() { HttpContext = httpContext }
        };

        var result = await controller.GetHistory();
        var okResult = Assert.IsType<OkObjectResult>(result);
        var history = Assert.IsAssignableFrom<List<HistoryEntry>>(okResult.Value);
        Assert.NotEmpty(history);
    }

    [Fact]
    public async Task FT_018_ClearHistory_ShouldReturnNoContent_WhenHistoryIsDeleted()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        context.History.Add(new HistoryEntry { UserId = 1, Action = "Register" });
        await context.SaveChangesAsync();

        var claims = CreateUserClaims(1);
        var httpContext = new DefaultHttpContext { User = claims };
        var controller = new RequestHistoryController(context)
        {
            ControllerContext = new() { HttpContext = httpContext }
        };

        var result = await controller.ClearHistory();

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(context.History.Where(h => h.UserId == 1));
    }
}
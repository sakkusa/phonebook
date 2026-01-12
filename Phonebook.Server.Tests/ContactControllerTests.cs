using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phonebook.Server.Controllers;
using Phonebook.Server.Data;
using Phonebook.Server.Models;
using Xunit;

namespace Phonebook.Server.Tests;

public class ContactControllerTests
{
    private static ClaimsPrincipal CreateUserClaims(int userId) =>
        new(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "test"));

    [Fact]
    public async Task FT_007_AddContact_ShouldReturnCreated_WhenContactIsValid()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        var claims = CreateUserClaims(1);
        var httpContext = new DefaultHttpContext { User = claims };
        var controller = new ContactController(context)
        {
            ControllerContext = new() { HttpContext = httpContext }
        };

        var request = new ContactController.ContactRequest
        {
            Name = "Alice",
            Phone = "79991234567"
        };

        var result = await controller.AddContact(request);
        Assert.IsType<CreatedAtActionResult>(result);
        Assert.NotNull(await context.Contacts.FirstOrDefaultAsync(c => c.Phone == "79991234567"));
    }

    [Theory]
    [InlineData("7999123456")]   // 10 digits
    [InlineData("799912345678")] // 12 digits
    [InlineData("abc")]
    public async Task FT_008_AddContact_ShouldReturnBadRequest_WhenPhoneIsInvalid(string phone)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        var claims = CreateUserClaims(1);
        var httpContext = new DefaultHttpContext { User = claims };
        var controller = new ContactController(context)
        {
            ControllerContext = new() { HttpContext = httpContext }
        };

        var request = new ContactController.ContactRequest { Phone = phone };

        var result = await controller.AddContact(request);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task FT_009_GetAllContacts_ShouldReturnOk_WhenUserHasContacts()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        context.Contacts.Add(new Contact { UserId = 1, Name = "Bob", Phone = "79991112233" });
        await context.SaveChangesAsync();

        var claims = CreateUserClaims(1);
        var httpContext = new DefaultHttpContext { User = claims };
        var controller = new ContactController(context)
        {
            ControllerContext = new() { HttpContext = httpContext }
        };

        var result = await controller.GetAllContacts();
        var okResult = Assert.IsType<OkObjectResult>(result);
        var contacts = Assert.IsAssignableFrom<List<Contact>>(okResult.Value);
        Assert.NotEmpty(contacts);
    }

    [Fact]
    public async Task FT_010_GetContactById_ShouldReturnOk_WhenContactExistsAndBelongsToUser()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        context.Contacts.Add(new Contact { Id = 10, UserId = 1, Name = "Charlie", Phone = "79994445566" });
        await context.SaveChangesAsync();

        var claims = CreateUserClaims(1);
        var httpContext = new DefaultHttpContext { User = claims };
        var controller = new ContactController(context)
        {
            ControllerContext = new() { HttpContext = httpContext }
        };

        var result = await controller.GetContact(10);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task FT_011_UpdateContact_ShouldReturnOk_WhenContactIsUpdated()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        context.Contacts.Add(new Contact { Id = 20, UserId = 1, Name = "Old", Phone = "79991112233" });
        await context.SaveChangesAsync();

        var claims = CreateUserClaims(1);
        var httpContext = new DefaultHttpContext { User = claims };
        var controller = new ContactController(context)
        {
            ControllerContext = new() { HttpContext = httpContext }
        };

        var request = new ContactController.ContactRequest
        {
            Name = "Updated",
            Phone = "79997778899"
        };

        var result = await controller.UpdateContact(20, request);
        var okResult = Assert.IsType<OkObjectResult>(result);
        var contact = Assert.IsType<Contact>(okResult.Value);
        Assert.Equal("Updated", contact.Name);
        Assert.Equal("79997778899", contact.Phone);
    }

    [Fact]
    public async Task FT_012_DeleteContact_ShouldReturnOk_WhenContactIsDeleted()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        context.Contacts.Add(new Contact { Id = 30, UserId = 1, Name = "ToDelete", Phone = "79990001122" });
        await context.SaveChangesAsync();

        var claims = CreateUserClaims(1);
        var httpContext = new DefaultHttpContext { User = claims };
        var controller = new ContactController(context)
        {
            ControllerContext = new() { HttpContext = httpContext }
        };

        var result = await controller.DeleteContact(30);

        Assert.IsType<OkObjectResult>(result);
        Assert.Null(await context.Contacts.FindAsync(30));
    }

    [Fact]
    public async Task FT_013_SearchContacts_ShouldReturnMatchingContacts()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        context.Contacts.AddRange(new[]
        {
            new Contact { UserId = 1, Name = "Anna", Phone = "79991112233" },
            new Contact { UserId = 1, Name = "Bob", Phone = "79994445566" }
        });
        await context.SaveChangesAsync();

        var claims = CreateUserClaims(1);
        var httpContext = new DefaultHttpContext { User = claims };
        var controller = new ContactController(context)
        {
            ControllerContext = new() { HttpContext = httpContext }
        };

        var result = await controller.SearchContacts(new ContactController.SearchRequest { Query = "ann" });
        var okResult = Assert.IsType<OkObjectResult>(result);
        var contacts = Assert.IsAssignableFrom<List<Contact>>(okResult.Value);
        Assert.Single(contacts);
        Assert.Contains("Anna", contacts[0].Name, StringComparison.OrdinalIgnoreCase);
    }
}
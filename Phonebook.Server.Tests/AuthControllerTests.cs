using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phonebook.Server.Controllers;
using Phonebook.Server.Data;
using Phonebook.Server.Models;
using Phonebook.Server.Services;
using Xunit;

namespace Phonebook.Server.Tests;

public class AuthControllerTests
{
    [Fact]
    public async Task FT_001_Register_ShouldReturnOk_WhenUserIsRegisteredSuccessfully()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        var controller = new AuthController(context, new TokenService());

        var request = new AuthController.RegisterRequest
        {
            Username = "newuser",
            Password = "pass123"
        };

        var result = await controller.Register(request);

        Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(await context.Users.FirstOrDefaultAsync(u => u.Username == "newuser"));
    }

    [Fact]
    public async Task FT_002_Register_ShouldReturnBadRequest_WhenUsernameAlreadyExists()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        context.Users.Add(new User { Username = "existing", PasswordHash = "hash", Salt = "salt" });
        await context.SaveChangesAsync();

        var controller = new AuthController(context, new TokenService());
        var request = new AuthController.RegisterRequest
        {
            Username = "existing",
            Password = "pass123"
        };

        var result = await controller.Register(request);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task FT_003_Login_ShouldReturnOk_WhenUserLogsInSuccessfully()
    {
        var (hash, salt) = PasswordService.HashPassword("correctpass");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        context.Users.Add(new User { Username = "test", PasswordHash = hash, Salt = salt });
        await context.SaveChangesAsync();

        var controller = new AuthController(context, new TokenService());
        var request = new AuthController.LoginRequest
        {
            Username = "test",
            Password = "correctpass"
        };

        var result = await controller.Login(request);
        var okResult = Assert.IsType<OkObjectResult>(result);

        var anon = okResult.Value;
        var tokenProperty = anon.GetType().GetProperty("token");
        Assert.NotNull(tokenProperty);
        var tokenValue = tokenProperty.GetValue(anon) as string;
        Assert.NotNull(tokenValue);
        Assert.False(string.IsNullOrEmpty(tokenValue!));
    }

    [Fact]
    public async Task FT_004_Login_ShouldReturnUnauthorized_WhenCredentialsAreInvalid()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        var controller = new AuthController(context, new TokenService());
        var request = new AuthController.LoginRequest
        {
            Username = "nonexistent",
            Password = "wrong"
        };

        var result = await controller.Login(request);

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task FT_005_ChangePassword_ShouldReturnOk_WhenPasswordIsChangedSuccessfully()
    {
        var (hash, salt) = PasswordService.HashPassword("oldpass");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        var user = new User { Username = "test", PasswordHash = hash, Salt = salt };
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var claims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        }, "test"));

        var httpContext = new DefaultHttpContext { User = claims };
        var controller = new AuthController(context, new TokenService())
        {
            ControllerContext = new() { HttpContext = httpContext }
        };

        var request = new AuthController.ChangePasswordRequest
        {
            OldPassword = "oldpass",
            NewPassword = "newpass123"
        };

        var result = await controller.ChangePassword(request);
        var okResult = Assert.IsType<OkObjectResult>(result);

        var anon = okResult.Value;
        var tokenProperty = anon.GetType().GetProperty("token");
        Assert.NotNull(tokenProperty);
        var tokenValue = tokenProperty.GetValue(anon) as string;
        Assert.NotNull(tokenValue);
        Assert.False(string.IsNullOrEmpty(tokenValue!));
    }

    [Fact]
    public async Task FT_006_ChangePassword_ShouldReturnUnauthorized_WhenOldPasswordIsWrong()
    {
        var (hash, salt) = PasswordService.HashPassword("oldpass");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        using var context = new AppDbContext(options);
        var user = new User { Username = "test", PasswordHash = hash, Salt = salt };
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var claims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        }, "test"));

        var httpContext = new DefaultHttpContext { User = claims };
        var controller = new AuthController(context, new TokenService())
        {
            ControllerContext = new() { HttpContext = httpContext }
        };

        var request = new AuthController.ChangePasswordRequest
        {
            OldPassword = "wrongpass",
            NewPassword = "newpass123"
        };

        var result = await controller.ChangePassword(request);

        Assert.IsType<UnauthorizedObjectResult>(result);
    }
}
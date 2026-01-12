using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Phonebook.Server.Services;
using Xunit;

namespace Phonebook.Server.Tests;

public class TokenServiceTests
{
    [Fact]
    public void FT_019_GenerateToken_ShouldReturnValidJwtToken()
    {
        var tokenService = new TokenService();
        var token = tokenService.GenerateToken(123, "testuser");

        var handler = new JwtSecurityTokenHandler();
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("SuperSecretKey_2025!ChangeInProd"));

        var validationParams = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "PhonebookApp",
            ValidAudience = "Users",
            IssuerSigningKey = key
        };

        var principal = handler.ValidateToken(token, validationParams, out _);
        Assert.NotNull(principal);
    }

    [Fact]
    public void FT_020_GenerateToken_ShouldIncludeUserIdAndUsernameInClaims()
    {
        var tokenService = new TokenService();
        var token = tokenService.GenerateToken(456, "alice");

        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        var usernameClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;

        Assert.Equal("456", userIdClaim);
        Assert.Equal("alice", usernameClaim);
    }
}
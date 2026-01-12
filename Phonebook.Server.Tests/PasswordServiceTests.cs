using Phonebook.Server.Services;
using Xunit;

namespace Phonebook.Server.Tests;

public class PasswordServiceTests
{
    [Fact]
    public void FT_014_HashPassword_ShouldGenerateDifferentHashesForSamePassword()
    {
        const string password = "mypassword";
        var (hash1, salt1) = PasswordService.HashPassword(password);
        var (hash2, salt2) = PasswordService.HashPassword(password);

        Assert.NotEqual(hash1, hash2);
        Assert.NotEqual(salt1, salt2);
    }

    [Fact]
    public void FT_015_VerifyPassword_ShouldReturnTrueForCorrectPassword()
    {
        const string password = "secret123";
        var (hash, salt) = PasswordService.HashPassword(password);
        var result = PasswordService.VerifyPassword(password, hash, salt);
        Assert.True(result);
    }

    [Fact]
    public void FT_016_VerifyPassword_ShouldReturnFalseForIncorrectPassword()
    {
        const string password = "secret123";
        var (hash, salt) = PasswordService.HashPassword(password);
        var result = PasswordService.VerifyPassword("wrong", hash, salt);
        Assert.False(result);
    }
}
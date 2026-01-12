using System.Security.Cryptography;
using System.Text;

namespace Phonebook.Server.Services;

public static class PasswordService
{
    public static (string hash, string salt) HashPassword(string password)
    {
        var salt = GenerateSalt();
        var hash = ComputeHash(password, salt);
        return (hash, salt);
    }

    public static bool VerifyPassword(string password, string storedHash, string storedSalt)
    {
        var hash = ComputeHash(password, storedSalt);
        return hash == storedHash;
    }

    private static string GenerateSalt()
    {
        var salt = new byte[16];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(salt);
        return Convert.ToBase64String(salt);
    }

    private static string ComputeHash(string password, string salt)
    {
        using var sha256 = SHA256.Create();
        var salted = Encoding.UTF8.GetBytes(password + salt);
        var hashBytes = sha256.ComputeHash(salted);
        return Convert.ToBase64String(hashBytes);
    }
}
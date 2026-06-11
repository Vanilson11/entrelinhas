using BetweenTheLines.Domain.Security.Criptography;
using BC = BCrypt.Net.BCrypt;

namespace BetweenTheLines.Infrastructure.Security.Criptography;
internal class BCrypt : IPasswordEncripter
{
    public string Encrypt(string password)
    {
        var hashPassword = BC.HashPassword(password);

        return hashPassword;
    }

    public bool Verify(string password, string passwordHash)
    {
        return BC.Verify(password, passwordHash);
    }
}

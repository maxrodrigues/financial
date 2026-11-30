using System.Security.Cryptography;
using Financial.Api.Services.Interfaces;
using Konscious.Security.Cryptography;

namespace Financial.Api.Services;

public class PasswordHash : IPasswordHash
{
    private const int DegreeOfParallelism = 1;
    private const int Iterations = 16;
    private const int MemorySize = 20 * 1024;
    private const int SaltSize = 16;
    private const int HashSize = 32;
    
    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        
        var hash = HashPassword(password, salt);
        
        var combinedHash = new byte[hash.Length + salt.Length];
        
        salt.CopyTo(combinedHash);
        hash.CopyTo(combinedHash, index: salt.Length);
        
        return Convert.ToBase64String(combinedHash);
    }

    public bool Verify(string password, string hashedPassword)
    {
        var combinedBytes = Convert.FromBase64String(hashedPassword);
        var salt = new byte[SaltSize];
        var hash = new byte[HashSize];
        
        Array.Copy(combinedBytes, salt, SaltSize);
        Array.Copy(combinedBytes, SaltSize, hash, 0, HashSize);

        var newHash = HashPassword(password, salt);
        
        return CryptographicOperations.FixedTimeEquals(newHash, hash);
    }

    private static byte[] HashPassword(string password, byte[] salt)
    {
        var passwordBytes = System.Text.Encoding.UTF8.GetBytes(password);

        var hashPassword = new Argon2id(passwordBytes)
        {
            DegreeOfParallelism = DegreeOfParallelism,
            MemorySize = MemorySize,
            Iterations = Iterations,
            Salt =  salt
        };

        return hashPassword.GetBytes(HashSize);
    }    
}
using System.Security.Cryptography;
using InlammningUseCase.Application.UseCases;

namespace InlammningUseCase.Infrastructure.Security;

/// <summary>
/// PBKDF2-SHA256 med slumpat salt per lösenord. Formatet bär sina egna
/// parametrar, så att iterationsantalet kan höjas utan att gamla hashar slutar
/// gå att verifiera.
/// </summary>
public sealed class PasswordHasher : IPasswordHasher
{
    private const int SaltBytes = 16;
    private const int HashBytes = 32;
    private const int Iterations = 210_000;

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltBytes);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashBytes);

        return $"pbkdf2.sha256.{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string hash)
    {
        var parts = hash.Split('.');

        if (parts.Length != 5 || parts[0] != "pbkdf2" || parts[1] != "sha256")
            return false;

        if (!int.TryParse(parts[2], out var iterations))
            return false;

        var salt = Convert.FromBase64String(parts[3]);
        var expected = Convert.FromBase64String(parts[4]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);

        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}

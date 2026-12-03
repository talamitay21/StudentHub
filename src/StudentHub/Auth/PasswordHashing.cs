using System.Security.Cryptography;

namespace StudentHub.Auth;

/// <summary>
/// Hashes and verifies passwords with PBKDF2-SHA256. Hashes are stored as "v1.{iterations}.{salt}.{key}" (salt and key in Base64).
/// </summary>
public static class PasswordHashing
{
  private const int Iterations = 100_000;
  private const int SaltSize = 16;
  private const int KeySize = 32;

  public static string Hash(string password)
  {
    byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
    byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
    return $"v1.{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
  }

  public static bool Verify(string password, string storedHash)
  {
    string[] parts = storedHash.Split('.');
    if (parts.Length != 4 || parts[0] != "v1" || !int.TryParse(parts[1], out int iterations))
    {
      return false;
    }

    byte[] salt = Convert.FromBase64String(parts[2]);
    byte[] expected = Convert.FromBase64String(parts[3]);
    byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
    return CryptographicOperations.FixedTimeEquals(actual, expected);
  }
}

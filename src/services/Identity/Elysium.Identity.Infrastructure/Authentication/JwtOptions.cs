using System.Text;

namespace Elysium.Identity.Infrastructure.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string SigningKey { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; } = 15;

    public byte[] GetSigningKeyBytes() => JwtSigningKey.Resolve(SigningKey);
}

public static class JwtSigningKey
{
    public static byte[] Resolve(string? configured)
    {
        if (string.IsNullOrWhiteSpace(configured))
        {
            throw new InvalidOperationException(
                "The JWT signing key must be configured.");
        }

        try
        {
            var decoded = Convert.FromBase64String(configured);
            if (decoded.Length >= 32)
            {
                return decoded;
            }
        }
        catch (FormatException)
        {
            // Local env files often store a raw secret, not Base64.
        }

        var utf8 = Encoding.UTF8.GetBytes(configured);
        if (utf8.Length >= 32)
        {
            return utf8;
        }

        throw new InvalidOperationException(
            "The JWT signing key must be valid Base64 of at least 32 bytes, or a raw secret of at least 32 characters.");
    }
}
using System.Text;

namespace Sprint3.Security;

public sealed class JwtOptions
{
    public const int MinimumSigningKeyBytes = 32;

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SigningKey { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;

    public static bool IsSigningKeyValid(string? signingKey) =>
        !string.IsNullOrWhiteSpace(signingKey)
        && Encoding.UTF8.GetByteCount(signingKey) >= MinimumSigningKeyBytes;
}

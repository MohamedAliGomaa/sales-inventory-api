namespace SalesInventory.Infrastructure.Identity;

/// <summary>
/// The JWT settings, read from the "Jwt" section of appsettings.json.
/// </summary>
public class JwtOptions
{
    public const string SectionName = "Jwt";

    /// <summary>The secret used to sign the token. Must be at least 32 characters.</summary>
    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    /// <summary>How long a token stays valid, in minutes.</summary>
    public int ExpiryMinutes { get; set; } = 480;
}

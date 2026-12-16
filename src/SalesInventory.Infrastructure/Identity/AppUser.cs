using Microsoft.AspNetCore.Identity;

namespace SalesInventory.Infrastructure.Identity;

/// <summary>
/// A user of the system. ASP.NET Identity already gives us Email, PasswordHash,
/// security stamps and so on; we only add the full name we want to show in the UI.
/// </summary>
public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

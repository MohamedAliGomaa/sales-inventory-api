namespace SalesInventory.Application.Common.Interfaces;

/// <summary>
/// Creates the JWT text for a signed-in user.
/// The Application layer only needs the result (a string), not the JWT library.
/// </summary>
public interface IJwtTokenService
{
    /// <returns>The token and the moment it expires (UTC).</returns>
    (string Token, DateTime ExpiresAt) CreateToken(string userId, string email, string fullName, IEnumerable<string> roles);
}

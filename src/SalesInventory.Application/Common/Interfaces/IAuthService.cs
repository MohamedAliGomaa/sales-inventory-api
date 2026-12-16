using SalesInventory.Application.Common.Models;

namespace SalesInventory.Application.Common.Interfaces;

/// <summary>Login, registration and "who am I" for the API users.</summary>
public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    /// <summary>Creates a user and gives it a role (Admin or Seller).</summary>
    Task<UserDto> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    Task<UserDto?> GetUserAsync(string userId, CancellationToken cancellationToken = default);

    Task<List<UserDto>> GetUsersAsync(CancellationToken cancellationToken = default);
}

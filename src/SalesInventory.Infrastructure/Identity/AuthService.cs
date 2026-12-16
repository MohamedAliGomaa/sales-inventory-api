using Microsoft.AspNetCore.Identity;
using SalesInventory.Application.Common.Exceptions;
using SalesInventory.Application.Common.Interfaces;
using SalesInventory.Application.Common.Models;

namespace SalesInventory.Infrastructure.Identity;

/// <summary>
/// Uses ASP.NET Identity to check the password and to create users,
/// and our JwtTokenService to produce the token.
/// </summary>
public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IJwtTokenService _tokenService;

    public AuthService(UserManager<AppUser> userManager, IJwtTokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email.Trim());

        // Deliberately the same message for "no such user" and "wrong password":
        // it stops an attacker from discovering which emails are registered.
        if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new BusinessRuleException("Email or password is incorrect.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var (token, expiresAt) = _tokenService.CreateToken(user.Id, user.Email ?? string.Empty, user.FullName, roles);

        return new LoginResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                FullName = user.FullName,
                Roles = roles.ToList()
            }
        };
    }

    public async Task<UserDto> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var role = request.Role.Trim();

        // Only the two roles the business actually has. Anything else is a mistake in the request.
        if (role != "Admin" && role != "Seller")
        {
            throw new BusinessRuleException("Role must be either 'Admin' or 'Seller'.");
        }

        var email = request.Email.Trim();
        var existing = await _userManager.FindByEmailAsync(email);
        if (existing is not null)
        {
            throw new BusinessRuleException($"The email '{email}' is already registered.");
        }

        var user = new AppUser
        {
            UserName = email,
            Email = email,
            FullName = request.FullName.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(" ", result.Errors.Select(e => e.Description));
            throw new BusinessRuleException(errors);
        }

        await _userManager.AddToRoleAsync(user, role);

        return new UserDto
        {
            Id = user.Id,
            Email = email,
            FullName = user.FullName,
            Roles = new List<string> { role }
        };
    }

    public async Task<UserDto?> GetUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Roles = roles.ToList()
        };
    }

    public async Task<List<UserDto>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = _userManager.Users.OrderBy(u => u.FullName).ToList();
        var result = new List<UserDto>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(new UserDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                FullName = user.FullName,
                Roles = roles.ToList()
            });
        }

        return result;
    }
}

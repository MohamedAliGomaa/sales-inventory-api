using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalesInventory.Application.Common.Interfaces;
using SalesInventory.Infrastructure.Data;
using SalesInventory.Infrastructure.Identity;

namespace SalesInventory.Infrastructure;

/// <summary>
/// Everything the API needs to talk to the database and to Identity.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // "SqlServer" (default) or "Sqlite". SQLite exists so the project also runs on
        // a machine without SQL Server, and so the tests can use a throw-away database.
        var provider = configuration["Database:Provider"] ?? "SqlServer";
        var useSqlite = provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase);

        services.AddDbContext<AppDbContext>(options =>
        {
            if (useSqlite)
            {
                var sqliteConnection = configuration.GetConnectionString("Sqlite") ?? "Data Source=salesinventory.db";
                options.UseSqlite(sqliteConnection);
            }
            else
            {
                var sqlServerConnection = configuration.GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
                options.UseSqlServer(sqlServerConnection);
            }
        });

        // The Application layer only sees the interface.
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddIdentityCore<AppUser>(options =>
        {
            // Keep the password rules, but tell the user clearly when they fail.
            options.Password.RequiredLength = 6;
            options.Password.RequireNonAlphanumeric = true;
            options.User.RequireUniqueEmail = true;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<AppDbContext>();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }

    /// <summary>
    /// Creates the database if it does not exist and fills it with the seed data.
    /// Called once when the API starts.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (db.Database.IsSqlite())
        {
            // SQLite gets its tables straight from the model, which is what makes it zero-setup.
            await db.Database.EnsureCreatedAsync();
        }
        else
        {
            // SQL Server uses the migrations in the Migrations folder.
            await db.Database.MigrateAsync();
        }

        await DbSeeder.SeedAsync(
            db,
            scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>(),
            scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>());
    }
}

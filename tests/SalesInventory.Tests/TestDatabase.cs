using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SalesInventory.Domain.Entities;
using SalesInventory.Infrastructure.Data;

namespace SalesInventory.Tests;

/// <summary>
/// Gives every test its own real database: SQLite kept in memory.
/// It is fast, it disappears when the test ends, and it follows the same rules
/// (foreign keys, unique indexes) as the real database.
/// </summary>
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public AppDbContext Context { get; }

    public TestDatabase()
    {
        // ":memory:" means "do not write a file". The connection has to stay open
        // for as long as the database is needed, which is why we keep it in a field.
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new AppDbContext(options);
        Context.Database.EnsureCreated();
    }

    /// <summary>Adds a product and saves it, so the test has something to sell.</summary>
    public Product AddProduct(
        string name = "Tea",
        decimal purchasePrice = 10m,
        decimal salePrice = 15m,
        int stock = 10,
        int lowStockThreshold = 3)
    {
        var product = new Product
        {
            Name = name,
            Sku = $"SKU-{Guid.NewGuid():N}".Substring(0, 12),
            PurchasePrice = purchasePrice,
            SalePrice = salePrice,
            StockQuantity = stock,
            LowStockThreshold = lowStockThreshold,
            IsActive = true
        };

        Context.Products.Add(product);
        Context.SaveChanges();

        return product;
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}

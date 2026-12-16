using Microsoft.EntityFrameworkCore;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Common.Interfaces;

/// <summary>
/// The Application layer does not know about SQL Server or the real DbContext.
/// It only knows this small interface, and the Infrastructure layer implements it.
/// This is what keeps the business code testable: the tests can plug in another database.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    DbSet<Category> Categories { get; }
    DbSet<Supplier> Suppliers { get; }
    DbSet<Customer> Customers { get; }
    DbSet<Sale> Sales { get; }
    DbSet<Purchase> Purchases { get; }
    DbSet<StockMovement> StockMovements { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Common.Interfaces;
using SalesInventory.Domain.Entities;
using SalesInventory.Infrastructure.Identity;

namespace SalesInventory.Infrastructure.Data;

/// <summary>
/// The EF Core database context: one DbSet per table, plus the rules for how the tables are built.
/// It inherits from IdentityDbContext so ASP.NET Identity (users, roles, ...) lives in the same database.
/// </summary>
public class AppDbContext : IdentityDbContext<AppUser>, IApplicationDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(c => c.Name).IsUnique();
        });

        builder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(150).IsRequired();
            entity.Property(p => p.Sku).HasMaxLength(50).IsRequired();
            entity.HasIndex(p => p.Sku).IsUnique();

            // 18 digits in total, 2 after the decimal point: the normal choice for money.
            entity.Property(p => p.PurchasePrice).HasPrecision(18, 2);
            entity.Property(p => p.SalePrice).HasPrecision(18, 2);

            // Computed in C#, not stored in the database.
            entity.Ignore(p => p.IsLowStock);

            // Deleting a category must not delete its products: they simply become uncategorised.
            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Supplier>(entity =>
        {
            entity.Property(s => s.Name).HasMaxLength(150).IsRequired();
            entity.Property(s => s.Phone).HasMaxLength(30);
            entity.Property(s => s.Email).HasMaxLength(150);
            entity.Property(s => s.Address).HasMaxLength(250);
            entity.Property(s => s.Notes).HasMaxLength(500);
        });

        builder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(150).IsRequired();
            entity.Property(c => c.Phone).HasMaxLength(30);
            entity.Property(c => c.Email).HasMaxLength(150);
            entity.Property(c => c.Address).HasMaxLength(250);
        });

        builder.Entity<Sale>(entity =>
        {
            entity.Property(s => s.TotalAmount).HasPrecision(18, 2);
            entity.Property(s => s.TotalCost).HasPrecision(18, 2);
            entity.Property(s => s.Profit).HasPrecision(18, 2);
            entity.Property(s => s.Notes).HasMaxLength(500);
            entity.Property(s => s.CreatedByUserId).HasMaxLength(450);
            entity.HasIndex(s => s.SaleDate);

            // We never delete a customer who already bought something.
            entity.HasOne(s => s.Customer)
                .WithMany(c => c.Sales)
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<SaleItem>(entity =>
        {
            entity.Property(i => i.ProductName).HasMaxLength(150).IsRequired();
            entity.Property(i => i.UnitPrice).HasPrecision(18, 2);
            entity.Property(i => i.UnitCost).HasPrecision(18, 2);
            entity.Ignore(i => i.LineTotal);
            entity.Ignore(i => i.LineProfit);

            // Deleting a sale deletes its lines: they have no meaning on their own.
            entity.HasOne(i => i.Sale)
                .WithMany(s => s.Items)
                .HasForeignKey(i => i.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            // A product that was sold can never be deleted (the invoice needs it).
            entity.HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Purchase>(entity =>
        {
            entity.Property(p => p.TotalAmount).HasPrecision(18, 2);
            entity.Property(p => p.Notes).HasMaxLength(500);
            entity.Property(p => p.CreatedByUserId).HasMaxLength(450);
            entity.HasIndex(p => p.PurchaseDate);

            entity.HasOne(p => p.Supplier)
                .WithMany(s => s.Purchases)
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<PurchaseItem>(entity =>
        {
            entity.Property(i => i.ProductName).HasMaxLength(150).IsRequired();
            entity.Property(i => i.UnitCost).HasPrecision(18, 2);
            entity.Ignore(i => i.LineTotal);

            entity.HasOne(i => i.Purchase)
                .WithMany(p => p.Items)
                .HasForeignKey(i => i.PurchaseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<StockMovement>(entity =>
        {
            entity.Property(m => m.Note).HasMaxLength(500);
            entity.HasIndex(m => m.CreatedAt);

            entity.HasOne(m => m.Product)
                .WithMany(p => p.StockMovements)
                .HasForeignKey(m => m.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // If a sale or a purchase were ever deleted, the history line must survive,
            // so the reference is only cleared. (In this app we never delete them anyway.)
            entity.HasOne(m => m.Sale)
                .WithMany()
                .HasForeignKey(m => m.SaleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Purchase)
                .WithMany()
                .HasForeignKey(m => m.PurchaseId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

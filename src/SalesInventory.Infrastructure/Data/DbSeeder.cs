using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SalesInventory.Domain.Entities;
using SalesInventory.Infrastructure.Identity;

namespace SalesInventory.Infrastructure.Data;

/// <summary>
/// Fills an empty database with two users and a small amount of realistic data,
/// so the API shows something useful the first time it runs.
/// Everything here is safe to run twice: it stops as soon as it sees data.
/// </summary>
public static class DbSeeder
{
    public const string AdminEmail = "admin@shop.local";
    public const string AdminPassword = "Admin@123";
    public const string SellerEmail = "seller@shop.local";
    public const string SellerPassword = "Seller@123";

    public static async Task SeedAsync(
        AppDbContext db,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        await SeedRolesAndUsersAsync(userManager, roleManager);

        // Already seeded? Nothing to do.
        if (await db.Products.AnyAsync())
        {
            return;
        }

        var categories = new List<Category>
        {
            new() { Name = "مشروبات" },
            new() { Name = "ألبان وأجبان" },
            new() { Name = "بقالة" },
            new() { Name = "منظفات" }
        };
        db.Categories.AddRange(categories);
        await db.SaveChangesAsync();

        var products = new List<Product>
        {
            new() { Name = "شاي العروسة 250 جم", Sku = "TEA-001", Category = categories[0], PurchasePrice = 32m, SalePrice = 40m, StockQuantity = 40, LowStockThreshold = 10 },
            new() { Name = "لبن جهينة 1 لتر", Sku = "MILK-001", Category = categories[1], PurchasePrice = 22m, SalePrice = 27m, StockQuantity = 3, LowStockThreshold = 8 },
            new() { Name = "أرز مصري 1 كجم", Sku = "RICE-001", Category = categories[2], PurchasePrice = 30m, SalePrice = 38m, StockQuantity = 25, LowStockThreshold = 5 },
            new() { Name = "سكر 1 كجم", Sku = "SUGAR-001", Category = categories[2], PurchasePrice = 25m, SalePrice = 31m, StockQuantity = 2, LowStockThreshold = 6 },
            new() { Name = "زيت عافية 1 لتر", Sku = "OIL-001", Category = categories[2], PurchasePrice = 60m, SalePrice = 72m, StockQuantity = 18, LowStockThreshold = 5 },
            new() { Name = "مكرونة إيطالية 400 جم", Sku = "PASTA-001", Category = categories[2], PurchasePrice = 12m, SalePrice = 16m, StockQuantity = 60, LowStockThreshold = 15 },
            new() { Name = "نسكافيه 100 جم", Sku = "COFFEE-001", Category = categories[0], PurchasePrice = 85m, SalePrice = 105m, StockQuantity = 12, LowStockThreshold = 4 },
            new() { Name = "صابون سائل 1 لتر", Sku = "SOAP-001", Category = categories[3], PurchasePrice = 35m, SalePrice = 45m, StockQuantity = 9, LowStockThreshold = 3 }
        };
        db.Products.AddRange(products);
        await db.SaveChangesAsync();

        // Opening stock is a stock movement too, so the history of each product starts from zero.
        foreach (var product in products)
        {
            db.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                Quantity = product.StockQuantity,
                StockAfter = product.StockQuantity,
                Type = StockMovementType.Adjustment,
                Note = "Opening stock",
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            });
        }

        var suppliers = new List<Supplier>
        {
            new() { Name = "شركة الجملة للمواد الغذائية", Phone = "01001234567", Address = "المنصورة - شارع الجيش" },
            new() { Name = "توزيع الألبان الحديثة", Phone = "01112345678", Address = "المنصورة - المشاية السفلية" },
            new() { Name = "مورد المشروبات", Phone = "01223456789", Address = "طلخا - السوق" }
        };
        db.Suppliers.AddRange(suppliers);

        var customers = new List<Customer>
        {
            new() { Name = "عم أحمد - بقالة الحاج سيد", Phone = "01098765432" },
            new() { Name = "سوبر ماركت النور", Phone = "01187654321" },
            new() { Name = "عميل نقدي" }
        };
        db.Customers.AddRange(customers);
        await db.SaveChangesAsync();

        var adminUserId = (await userManager.FindByEmailAsync(AdminEmail))!.Id;
        var sellerUserId = (await userManager.FindByEmailAsync(SellerEmail))!.Id;

        // One purchase from a supplier: it adds stock and updates the cost price.
        var purchaseDate = DateTime.UtcNow.AddDays(-5);
        var purchase = new Purchase
        {
            SupplierId = suppliers[0].Id,
            PurchaseDate = purchaseDate,
            CreatedByUserId = adminUserId,
            Notes = "فاتورة توريد أول الشهر"
        };

        AddPurchaseLine(db, purchase, products[0], 20, 31m);
        AddPurchaseLine(db, purchase, products[2], 15, 29m);
        AddPurchaseLine(db, purchase, products[4], 10, 58m);
        purchase.TotalAmount = purchase.Items.Sum(i => i.UnitCost * i.Quantity);
        db.Purchases.Add(purchase);

        // Two sales, so the reports and the dashboard have real numbers.
        var sale1 = AddSale(db, DateTime.UtcNow.AddDays(-3), customers[0], sellerUserId, products[0], products[1], products[2]);
        var sale2 = AddSale(db, DateTime.UtcNow.AddDays(-1), customers[1], sellerUserId, products[4], products[5], products[6]);

        db.Sales.AddRange(sale1, sale2);

        await db.SaveChangesAsync();
    }

    private static async Task SeedRolesAndUsersAsync(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { "Admin", "Seller" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        if (await userManager.FindByEmailAsync(AdminEmail) is null)
        {
            var admin = new AppUser
            {
                UserName = AdminEmail,
                Email = AdminEmail,
                FullName = "مدير النظام",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, AdminPassword);
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (await userManager.FindByEmailAsync(SellerEmail) is null)
        {
            var seller = new AppUser
            {
                UserName = SellerEmail,
                Email = SellerEmail,
                FullName = "بائع الفرع",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(seller, SellerPassword);
            await userManager.AddToRoleAsync(seller, "Seller");
        }
    }

    private static void AddPurchaseLine(AppDbContext db, Purchase purchase, Product product, int quantity, decimal unitCost)
    {
        purchase.Items.Add(new PurchaseItem
        {
            ProductId = product.Id,
            ProductName = product.Name,
            Quantity = quantity,
            UnitCost = unitCost
        });

        product.StockQuantity += quantity;
        product.PurchasePrice = unitCost;

        db.StockMovements.Add(new StockMovement
        {
            ProductId = product.Id,
            Quantity = quantity,
            StockAfter = product.StockQuantity,
            Type = StockMovementType.Purchase,
            Purchase = purchase,
            CreatedAt = purchase.PurchaseDate
        });
    }

    private static Sale AddSale(AppDbContext db, DateTime date, Customer customer, string userId, params Product[] lines)
    {
        // Each seeded sale sells 2 units of every product it receives.
        var sale = new Sale
        {
            CustomerId = customer.Id,
            SaleDate = date,
            CreatedByUserId = userId,
            Notes = "فاتورة بيع تجريبية"
        };

        foreach (var product in lines)
        {
            const int quantity = 2;

            sale.Items.Add(new SaleItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = quantity,
                UnitPrice = product.SalePrice,
                UnitCost = product.PurchasePrice
            });

            product.StockQuantity -= quantity;

            db.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                Quantity = -quantity,
                StockAfter = product.StockQuantity,
                Type = StockMovementType.Sale,
                Sale = sale,
                CreatedAt = date
            });
        }

        sale.TotalAmount = sale.Items.Sum(i => i.UnitPrice * i.Quantity);
        sale.TotalCost = sale.Items.Sum(i => i.UnitCost * i.Quantity);
        sale.Profit = sale.TotalAmount - sale.TotalCost;

        return sale;
    }
}

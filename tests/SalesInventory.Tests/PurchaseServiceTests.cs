using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Purchases;
using SalesInventory.Domain.Entities;
using Xunit;

namespace SalesInventory.Tests;

public class PurchaseServiceTests
{
    [Fact]
    public async Task Purchase_increases_the_stock_and_remembers_the_new_cost_price()
    {
        using var database = new TestDatabase();
        var product = database.AddProduct(purchasePrice: 10m, stock: 5);

        var supplier = new Supplier { Name = "Supplier" };
        database.Context.Suppliers.Add(supplier);
        await database.Context.SaveChangesAsync();

        var service = new PurchaseService(database.Context);
        var request = new CreatePurchaseRequest
        {
            SupplierId = supplier.Id,
            Items = { new CreatePurchaseItemRequest { ProductId = product.Id, Quantity = 20, UnitCost = 11m } }
        };

        var purchase = await service.CreateAsync(request, userId: "test-user");

        var updated = await database.Context.Products.SingleAsync(p => p.Id == product.Id);
        Assert.Equal(25, updated.StockQuantity);
        Assert.Equal(11m, updated.PurchasePrice);
        Assert.Equal(220m, purchase.TotalAmount);

        var movement = await database.Context.StockMovements.SingleAsync(m => m.ProductId == product.Id);
        Assert.Equal(20, movement.Quantity);
        Assert.Equal(StockMovementType.Purchase, movement.Type);
    }
}

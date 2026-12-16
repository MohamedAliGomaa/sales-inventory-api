using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Common.Exceptions;
using SalesInventory.Application.Sales;
using SalesInventory.Domain.Entities;
using Xunit;

namespace SalesInventory.Tests;

/// <summary>
/// The rules that matter most: a sale takes stock out, it can never take
/// more than there is, and the profit is calculated correctly.
/// </summary>
public class SaleServiceTests
{
    [Fact]
    public async Task Sale_reduces_the_stock_of_the_product()
    {
        using var database = new TestDatabase();
        var product = database.AddProduct(stock: 10);
        var service = new SaleService(database.Context);

        var request = new CreateSaleRequest
        {
            Items = { new CreateSaleItemRequest { ProductId = product.Id, Quantity = 3 } }
        };

        await service.CreateAsync(request, userId: "test-user");

        var updated = await database.Context.Products.SingleAsync(p => p.Id == product.Id);
        Assert.Equal(7, updated.StockQuantity);
    }

    [Fact]
    public async Task Sale_throws_when_there_is_not_enough_stock()
    {
        using var database = new TestDatabase();
        var product = database.AddProduct(stock: 2);
        var service = new SaleService(database.Context);

        var request = new CreateSaleRequest
        {
            Items = { new CreateSaleItemRequest { ProductId = product.Id, Quantity = 5 } }
        };

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CreateAsync(request, userId: "test-user"));

        Assert.Contains("Not enough stock", exception.Message);

        // Nothing was written: the stock is still 2 and no sale was saved.
        var unchanged = await database.Context.Products.SingleAsync(p => p.Id == product.Id);
        Assert.Equal(2, unchanged.StockQuantity);
        Assert.False(await database.Context.Sales.AnyAsync());
    }

    [Fact]
    public async Task Sale_calculates_profit_from_sale_price_minus_purchase_price()
    {
        using var database = new TestDatabase();
        var product = database.AddProduct(purchasePrice: 12m, salePrice: 20m, stock: 10);
        var service = new SaleService(database.Context);

        var request = new CreateSaleRequest
        {
            Items = { new CreateSaleItemRequest { ProductId = product.Id, Quantity = 4 } }
        };

        var sale = await service.CreateAsync(request, userId: "test-user");

        Assert.Equal(80m, sale.TotalAmount);   // 4 x 20
        Assert.Equal(48m, sale.TotalCost);     // 4 x 12
        Assert.Equal(32m, sale.Profit);        // 80 - 48
    }

    [Fact]
    public async Task Sale_writes_a_stock_movement_so_the_history_is_complete()
    {
        using var database = new TestDatabase();
        var product = database.AddProduct(stock: 10);
        var service = new SaleService(database.Context);

        var request = new CreateSaleRequest
        {
            Items = { new CreateSaleItemRequest { ProductId = product.Id, Quantity = 4 } }
        };

        var sale = await service.CreateAsync(request, userId: "test-user");

        var movement = await database.Context.StockMovements
            .SingleAsync(m => m.ProductId == product.Id);

        Assert.Equal(-4, movement.Quantity);
        Assert.Equal(6, movement.StockAfter);
        Assert.Equal(StockMovementType.Sale, movement.Type);
        Assert.Equal(sale.Id, movement.SaleId);
    }

    [Fact]
    public async Task Sale_rejects_the_same_product_twice_in_one_invoice()
    {
        using var database = new TestDatabase();
        var product = database.AddProduct(stock: 10);
        var service = new SaleService(database.Context);

        var request = new CreateSaleRequest
        {
            Items =
            {
                new CreateSaleItemRequest { ProductId = product.Id, Quantity = 1 },
                new CreateSaleItemRequest { ProductId = product.Id, Quantity = 2 }
            }
        };

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CreateAsync(request, userId: "test-user"));
    }
}

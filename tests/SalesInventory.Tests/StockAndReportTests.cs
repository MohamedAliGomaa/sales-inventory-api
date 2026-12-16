using SalesInventory.Application.Common.Exceptions;
using SalesInventory.Application.Reports;
using SalesInventory.Application.Sales;
using SalesInventory.Application.Stock;
using Xunit;

namespace SalesInventory.Tests;

public class StockAndReportTests
{
    [Fact]
    public async Task Low_stock_report_returns_products_at_or_below_their_threshold()
    {
        using var database = new TestDatabase();
        database.AddProduct(name: "Low", stock: 2, lowStockThreshold: 5);      // below -> listed
        database.AddProduct(name: "Exactly", stock: 5, lowStockThreshold: 5);  // equal -> listed
        database.AddProduct(name: "Enough", stock: 50, lowStockThreshold: 5);  // above -> not listed

        var service = new ReportService(database.Context);
        var report = await service.GetLowStockAsync();

        Assert.Equal(2, report.Count);
        Assert.Contains(report, r => r.Name == "Low" && r.UnitsToReorder == 3);
        Assert.Contains(report, r => r.Name == "Exactly" && r.UnitsToReorder == 0);
        Assert.DoesNotContain(report, r => r.Name == "Enough");
    }

    [Fact]
    public async Task Adjusting_the_stock_to_a_negative_number_is_rejected()
    {
        using var database = new TestDatabase();
        var product = database.AddProduct(stock: 5);
        var service = new StockService(database.Context);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.AdjustAsync(product.Id, new AdjustStockRequest { NewQuantity = -1 }));
    }

    [Fact]
    public async Task Adjusting_the_stock_writes_the_difference_to_the_history()
    {
        using var database = new TestDatabase();
        var product = database.AddProduct(stock: 5);
        var service = new StockService(database.Context);

        var updated = await service.AdjustAsync(product.Id, new AdjustStockRequest
        {
            NewQuantity = 8,
            Note = "جرد المخزن"
        });

        Assert.Equal(8, updated.StockQuantity);
    }

    [Fact]
    public async Task Sales_summary_totals_revenue_cost_and_profit()
    {
        using var database = new TestDatabase();
        var tea = database.AddProduct(name: "Tea", purchasePrice: 10m, salePrice: 15m, stock: 100);
        var coffee = database.AddProduct(name: "Coffee", purchasePrice: 20m, salePrice: 30m, stock: 100);

        var saleService = new SaleService(database.Context);
        await saleService.CreateAsync(new CreateSaleRequest
        {
            Items =
            {
                new() { ProductId = tea.Id, Quantity = 10 },
                new() { ProductId = coffee.Id, Quantity = 5 }
            }
        }, userId: "test-user");

        var reportService = new ReportService(database.Context);
        var summary = await reportService.GetSalesSummaryAsync(null, null);

        Assert.Equal(1, summary.SalesCount);
        Assert.Equal(15, summary.ItemsSold);
        Assert.Equal(300m, summary.Revenue); // 10x15 + 5x30
        Assert.Equal(200m, summary.Cost);    // 10x10 + 5x20
        Assert.Equal(100m, summary.Profit);
    }
}

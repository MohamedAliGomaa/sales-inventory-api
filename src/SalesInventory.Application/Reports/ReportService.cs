using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Common.Interfaces;

namespace SalesInventory.Application.Reports;

public class ReportService : IReportService
{
    private readonly IApplicationDbContext _db;

    public ReportService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<LowStockItemDto>> GetLowStockAsync(CancellationToken cancellationToken = default)
    {
        // "Low stock" means the quantity is at or below the threshold the shop set for that product.
        var products = await _db.Products
            .AsNoTracking()
            .Where(p => p.IsActive && p.StockQuantity <= p.LowStockThreshold)
            .OrderBy(p => p.StockQuantity)
            .Select(p => new LowStockItemDto
            {
                ProductId = p.Id,
                Name = p.Name,
                Sku = p.Sku,
                StockQuantity = p.StockQuantity,
                LowStockThreshold = p.LowStockThreshold,
                UnitsToReorder = p.LowStockThreshold - p.StockQuantity
            })
            .ToListAsync(cancellationToken);

        return products;
    }

    public async Task<SalesSummaryDto> GetSalesSummaryAsync(DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var (start, end) = NormalizePeriod(from, to);

        // The sales of the period are loaded once, then the totals are calculated in memory.
        // Reason: SQLite (the zero-setup database used by the tests) cannot SUM a decimal column,
        // and doing the maths in C# keeps this method identical on SQL Server and SQLite.
        // For a small shop (a few thousand invoices a month) this is perfectly fast.
        var sales = await _db.Sales
            .AsNoTracking()
            .Where(s => s.SaleDate >= start && s.SaleDate <= end)
            .Select(s => new { s.TotalAmount, s.TotalCost, s.Profit, ItemCount = s.Items.Sum(i => i.Quantity) })
            .ToListAsync(cancellationToken);

        return new SalesSummaryDto
        {
            From = start,
            To = end,
            SalesCount = sales.Count,
            ItemsSold = sales.Sum(s => s.ItemCount),
            Revenue = sales.Sum(s => s.TotalAmount),
            Cost = sales.Sum(s => s.TotalCost),
            Profit = sales.Sum(s => s.Profit)
        };
    }

    public async Task<List<ProductProfitDto>> GetProfitByProductAsync(DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var (start, end) = NormalizePeriod(from, to);

        var lines = await _db.Sales
            .AsNoTracking()
            .Where(s => s.SaleDate >= start && s.SaleDate <= end)
            .SelectMany(s => s.Items)
            .Select(i => new
            {
                i.ProductId,
                i.ProductName,
                i.Quantity,
                i.UnitPrice,
                i.UnitCost
            })
            .ToListAsync(cancellationToken);

        return lines
            .GroupBy(l => new { l.ProductId, l.ProductName })
            .Select(g => new ProductProfitDto
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.ProductName,
                QuantitySold = g.Sum(l => l.Quantity),
                Revenue = g.Sum(l => l.UnitPrice * l.Quantity),
                Cost = g.Sum(l => l.UnitCost * l.Quantity),
                Profit = g.Sum(l => (l.UnitPrice - l.UnitCost) * l.Quantity)
            })
            .OrderByDescending(p => p.Profit)
            .ToList();
    }

    public async Task<List<DailySalesDto>> GetDailySalesAsync(DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var (start, end) = NormalizePeriod(from, to);

        var sales = await _db.Sales
            .AsNoTracking()
            .Where(s => s.SaleDate >= start && s.SaleDate <= end)
            .Select(s => new { s.SaleDate, s.TotalAmount, s.Profit })
            .ToListAsync(cancellationToken);

        return sales
            .GroupBy(s => s.SaleDate.Date)
            .Select(g => new DailySalesDto
            {
                Date = g.Key,
                SalesCount = g.Count(),
                Revenue = g.Sum(s => s.TotalAmount),
                Profit = g.Sum(s => s.Profit)
            })
            .OrderBy(d => d.Date)
            .ToList();
    }

    /// <summary>
    /// Turns "no dates given" into the last 30 days, so every report has a period.
    /// </summary>
    private static (DateTime Start, DateTime End) NormalizePeriod(DateTime? from, DateTime? to)
    {
        var end = to ?? DateTime.UtcNow;
        var start = from ?? end.AddDays(-30);

        if (start > end)
        {
            throw new Common.Exceptions.BusinessRuleException("The 'from' date must be before the 'to' date.");
        }

        return (start, end);
    }
}

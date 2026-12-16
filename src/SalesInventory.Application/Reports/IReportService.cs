namespace SalesInventory.Application.Reports;

public interface IReportService
{
    /// <summary>Products whose stock is at or below their low-stock threshold.</summary>
    Task<List<LowStockItemDto>> GetLowStockAsync(CancellationToken cancellationToken = default);

    /// <summary>Revenue, cost and profit for a period. Defaults to the last 30 days.</summary>
    Task<SalesSummaryDto> GetSalesSummaryAsync(DateTime? from, DateTime? to, CancellationToken cancellationToken = default);

    /// <summary>Profit per product for a period, biggest profit first.</summary>
    Task<List<ProductProfitDto>> GetProfitByProductAsync(DateTime? from, DateTime? to, CancellationToken cancellationToken = default);

    /// <summary>Sales totals per day for a period, oldest day first.</summary>
    Task<List<DailySalesDto>> GetDailySalesAsync(DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
}

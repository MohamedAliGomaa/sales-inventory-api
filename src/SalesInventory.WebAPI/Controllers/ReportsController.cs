using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Application.Reports;

namespace SalesInventory.WebAPI.Controllers;

/// <summary>
/// The reports the shop owner looks at: what to reorder, how much was sold,
/// and where the profit comes from. Admin only.
/// </summary>
[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Admin")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    /// <summary>Products that need restocking: stock is at or below the threshold.</summary>
    [HttpGet("low-stock")]
    public async Task<ActionResult<List<LowStockItemDto>>> LowStock(CancellationToken cancellationToken)
    {
        return Ok(await _reportService.GetLowStockAsync(cancellationToken));
    }

    /// <summary>Revenue, cost and profit for a period (default: the last 30 days).</summary>
    [HttpGet("sales-summary")]
    public async Task<ActionResult<SalesSummaryDto>> SalesSummary(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _reportService.GetSalesSummaryAsync(from, to, cancellationToken));
    }

    /// <summary>Profit per product for a period, biggest profit first.</summary>
    [HttpGet("profit-by-product")]
    public async Task<ActionResult<List<ProductProfitDto>>> ProfitByProduct(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _reportService.GetProfitByProductAsync(from, to, cancellationToken));
    }

    /// <summary>Sales totals per day for a period, oldest day first.</summary>
    [HttpGet("daily-sales")]
    public async Task<ActionResult<List<DailySalesDto>>> DailySales(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _reportService.GetDailySalesAsync(from, to, cancellationToken));
    }
}

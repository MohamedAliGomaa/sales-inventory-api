using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Application.Common.Models;
using SalesInventory.Application.Products;
using SalesInventory.Application.Stock;

namespace SalesInventory.WebAPI.Controllers;

/// <summary>The stock history of every product, and manual corrections.</summary>
[ApiController]
[Route("api/stock")]
[Authorize]
public class StockController : ControllerBase
{
    private readonly IStockService _stockService;

    public StockController(IStockService stockService)
    {
        _stockService = stockService;
    }

    /// <summary>Lists stock movements, newest first. Pass a productId to see one product.</summary>
    [HttpGet("movements")]
    public async Task<ActionResult<PagedResult<StockMovementDto>>> GetMovements(
        [FromQuery] int? productId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _stockService.GetMovementsAsync(productId, page, pageSize, cancellationToken));
    }

    /// <summary>Corrects the stock of a product to the quantity that was counted (Admin only).</summary>
    [HttpPost("{productId:int}/adjust")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductDto>> Adjust(int productId, [FromBody] AdjustStockRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _stockService.AdjustAsync(productId, request, cancellationToken));
    }
}

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Application.Common.Models;
using SalesInventory.Application.Sales;

namespace SalesInventory.WebAPI.Controllers;

/// <summary>
/// Sales invoices. A seller records sales and sees only their own;
/// an Admin sees every sale.
/// </summary>
[ApiController]
[Route("api/sales")]
[Authorize]
public class SalesController : ControllerBase
{
    private readonly ISaleService _saleService;

    public SalesController(ISaleService saleService)
    {
        _saleService = saleService;
    }

    /// <summary>Records a sale and reduces the stock.</summary>
    /// <remarks>
    /// Only send the product ids and the quantities: the prices and the profit
    /// are taken from the product row, so the client cannot change them.
    /// </remarks>
    [HttpPost]
    [Authorize(Roles = "Admin,Seller")]
    public async Task<ActionResult<SaleDto>> Create([FromBody] CreateSaleRequest request, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var sale = await _saleService.CreateAsync(request, userId, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = sale.Id }, sale);
    }

    /// <summary>Lists sales in a period. A seller only sees their own sales.</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<SaleDto>>> GetAll(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int? customerId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new SaleQuery
        {
            From = from,
            To = to,
            CustomerId = customerId,
            Page = page,
            PageSize = pageSize
        };

        // A seller is not allowed to look at other sellers' invoices.
        if (!User.IsInRole("Admin"))
        {
            query.CreatedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        return Ok(await _saleService.GetPagedAsync(query, cancellationToken));
    }

    /// <summary>Returns one sale with its lines.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SaleDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await _saleService.GetByIdAsync(id, cancellationToken));
    }
}

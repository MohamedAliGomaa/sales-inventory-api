using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Application.Common.Models;
using SalesInventory.Application.Purchases;

namespace SalesInventory.WebAPI.Controllers;

/// <summary>Purchases from suppliers. Admin only, because they change cost prices.</summary>
[ApiController]
[Route("api/purchases")]
[Authorize(Roles = "Admin")]
public class PurchasesController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;

    public PurchasesController(IPurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    /// <summary>Records a purchase from a supplier and adds the quantities to the stock.</summary>
    [HttpPost]
    public async Task<ActionResult<PurchaseDto>> Create([FromBody] CreatePurchaseRequest request, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var purchase = await _purchaseService.CreateAsync(request, userId, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = purchase.Id }, purchase);
    }

    /// <summary>Lists purchases in a period.</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<PurchaseDto>>> GetAll(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int? supplierId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new PurchaseQuery
        {
            From = from,
            To = to,
            SupplierId = supplierId,
            Page = page,
            PageSize = pageSize
        };

        return Ok(await _purchaseService.GetPagedAsync(query, cancellationToken));
    }

    /// <summary>Returns one purchase with its lines.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PurchaseDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await _purchaseService.GetByIdAsync(id, cancellationToken));
    }
}

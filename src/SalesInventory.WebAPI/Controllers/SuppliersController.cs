using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Application.Suppliers;

namespace SalesInventory.WebAPI.Controllers;

/// <summary>The suppliers the shop buys from. Admin only.</summary>
[ApiController]
[Route("api/suppliers")]
[Authorize(Roles = "Admin")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    /// <summary>Lists all suppliers.</summary>
    [HttpGet]
    public async Task<ActionResult<List<SupplierDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _supplierService.GetAllAsync(cancellationToken));
    }

    /// <summary>Returns one supplier.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SupplierDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await _supplierService.GetByIdAsync(id, cancellationToken));
    }

    /// <summary>Adds a supplier.</summary>
    [HttpPost]
    public async Task<ActionResult<SupplierDto>> Create([FromBody] CreateSupplierRequest request, CancellationToken cancellationToken)
    {
        var supplier = await _supplierService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = supplier.Id }, supplier);
    }

    /// <summary>Updates a supplier.</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<SupplierDto>> Update(int id, [FromBody] CreateSupplierRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _supplierService.UpdateAsync(id, request, cancellationToken));
    }
}

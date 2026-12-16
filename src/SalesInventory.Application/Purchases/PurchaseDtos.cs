using System.ComponentModel.DataAnnotations;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Purchases;

public class PurchaseItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineTotal { get; set; }
}

public class PurchaseDto
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public string CreatedByUserId { get; set; } = string.Empty;
    public List<PurchaseItemDto> Items { get; set; } = new();
}

public class CreatePurchaseItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "ProductId must be a valid product id.")]
    public int ProductId { get; set; }

    [Range(1, 100_000, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }

    /// <summary>The price the supplier charged for one unit.</summary>
    [Range(0, 1_000_000, ErrorMessage = "Unit cost cannot be negative.")]
    public decimal UnitCost { get; set; }
}

/// <summary>Body of POST /api/purchases. Recording it adds stock to every product inside it.</summary>
public class CreatePurchaseRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "SupplierId must be a valid supplier id.")]
    public int SupplierId { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Required(ErrorMessage = "The purchase must contain at least one item.")]
    [MinLength(1, ErrorMessage = "The purchase must contain at least one item.")]
    public List<CreatePurchaseItemRequest> Items { get; set; } = new();
}

public class PurchaseQuery
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int? SupplierId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public static class PurchaseMapping
{
    public static PurchaseDto ToDto(this Purchase purchase) => new()
    {
        Id = purchase.Id,
        SupplierId = purchase.SupplierId,
        SupplierName = purchase.Supplier?.Name ?? string.Empty,
        PurchaseDate = purchase.PurchaseDate,
        TotalAmount = purchase.TotalAmount,
        Notes = purchase.Notes,
        CreatedByUserId = purchase.CreatedByUserId,
        Items = purchase.Items.Select(i => new PurchaseItemDto
        {
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            Quantity = i.Quantity,
            UnitCost = i.UnitCost,
            LineTotal = i.UnitCost * i.Quantity
        }).ToList()
    };
}

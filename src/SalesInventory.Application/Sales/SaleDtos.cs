using System.ComponentModel.DataAnnotations;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Sales;

public class SaleItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineTotal { get; set; }
}

public class SaleDto
{
    public int Id { get; set; }
    public int? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TotalCost { get; set; }
    public decimal Profit { get; set; }
    public string CreatedByUserId { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public List<SaleItemDto> Items { get; set; } = new();
}

public class CreateSaleItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "ProductId must be a valid product id.")]
    public int ProductId { get; set; }

    [Range(1, 100_000, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }
}

/// <summary>Body of POST /api/sales. The seller only sends what was sold; prices come from the product.</summary>
public class CreateSaleRequest
{
    /// <summary>Leave empty for a walk-in customer.</summary>
    public int? CustomerId { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Required(ErrorMessage = "The sale must contain at least one item.")]
    [MinLength(1, ErrorMessage = "The sale must contain at least one item.")]
    public List<CreateSaleItemRequest> Items { get; set; } = new();
}

/// <summary>Filters for GET /api/sales.</summary>
public class SaleQuery
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int? CustomerId { get; set; }

    /// <summary>When set, only sales recorded by this user are returned (used for the Seller role).</summary>
    public string? CreatedByUserId { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public static class SaleMapping
{
    public static SaleDto ToDto(this Sale sale) => new()
    {
        Id = sale.Id,
        CustomerId = sale.CustomerId,
        CustomerName = sale.Customer?.Name,
        SaleDate = sale.SaleDate,
        TotalAmount = sale.TotalAmount,
        TotalCost = sale.TotalCost,
        Profit = sale.Profit,
        CreatedByUserId = sale.CreatedByUserId,
        Notes = sale.Notes,
        Items = sale.Items.Select(i => new SaleItemDto
        {
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            UnitCost = i.UnitCost,
            LineTotal = i.UnitPrice * i.Quantity
        }).ToList()
    };
}

using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Stock;

/// <summary>One line of the stock history of a product.</summary>
public class StockMovementDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int StockAfter { get; set; }
    public string Type { get; set; } = string.Empty;
    public int? SaleId { get; set; }
    public int? PurchaseId { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>Body of POST /api/stock/{productId}/adjust.</summary>
public class AdjustStockRequest
{
    /// <summary>The real quantity the shop counted on the shelf.</summary>
    [System.ComponentModel.DataAnnotations.Range(0, 1_000_000, ErrorMessage = "Quantity cannot be negative.")]
    public int NewQuantity { get; set; }

    [System.ComponentModel.DataAnnotations.MaxLength(500)]
    public string? Note { get; set; }
}

public static class StockMapping
{
    public static StockMovementDto ToDto(this StockMovement movement) => new()
    {
        Id = movement.Id,
        ProductId = movement.ProductId,
        ProductName = movement.Product?.Name ?? string.Empty,
        Quantity = movement.Quantity,
        StockAfter = movement.StockAfter,
        Type = movement.Type.ToString(),
        SaleId = movement.SaleId,
        PurchaseId = movement.PurchaseId,
        Note = movement.Note,
        CreatedAt = movement.CreatedAt
    };
}

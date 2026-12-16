namespace SalesInventory.Domain.Entities;

/// <summary>
/// One line in the stock history of a product.
/// The product row holds the current quantity; these rows explain how it got there.
/// </summary>
public class StockMovement
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    /// <summary>Positive when stock went up, negative when it went down.</summary>
    public int Quantity { get; set; }

    /// <summary>The stock quantity right after this movement was applied.</summary>
    public int StockAfter { get; set; }

    public StockMovementType Type { get; set; }

    /// <summary>Set when the movement came from a sale.</summary>
    public int? SaleId { get; set; }
    public Sale? Sale { get; set; }

    /// <summary>Set when the movement came from a purchase from a supplier.</summary>
    public int? PurchaseId { get; set; }
    public Purchase? Purchase { get; set; }

    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

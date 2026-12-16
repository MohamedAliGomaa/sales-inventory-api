namespace SalesInventory.Domain.Entities;

/// <summary>
/// A product the shop buys from suppliers and sells to customers.
/// The stock quantity on this row is the "current" stock;
/// every change to it is also written to a <see cref="StockMovement"/> row
/// so we keep a history of what happened.
/// </summary>
public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Stock keeping unit: the shop's own code for the product. Must be unique.</summary>
    public string Sku { get; set; } = string.Empty;

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    /// <summary>What the shop pays the supplier for one unit. Used to calculate profit.</summary>
    public decimal PurchasePrice { get; set; }

    /// <summary>The price the shop sells one unit for.</summary>
    public decimal SalePrice { get; set; }

    /// <summary>How many units are in the store right now.</summary>
    public int StockQuantity { get; set; }

    /// <summary>When stock falls to this number (or below) the product shows up in the low-stock report.</summary>
    public int LowStockThreshold { get; set; } = 5;

    /// <summary>
    /// We never delete a product that was already sold, because old invoices point to it.
    /// Instead we deactivate it, and it disappears from the "new sale" screen.
    /// </summary>
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

    /// <summary>True when the product needs restocking. Read-only helper, not stored in the database.</summary>
    public bool IsLowStock => StockQuantity <= LowStockThreshold;
}

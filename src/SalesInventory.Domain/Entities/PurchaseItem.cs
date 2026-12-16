namespace SalesInventory.Domain.Entities;

/// <summary>One product line inside a purchase from a supplier.</summary>
public class PurchaseItem
{
    public int Id { get; set; }

    public int PurchaseId { get; set; }
    public Purchase Purchase { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    /// <summary>What the supplier charged for one unit.</summary>
    public decimal UnitCost { get; set; }

    public decimal LineTotal => UnitCost * Quantity;
}

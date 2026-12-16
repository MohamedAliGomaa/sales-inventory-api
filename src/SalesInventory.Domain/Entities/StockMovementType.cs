namespace SalesInventory.Domain.Entities;

/// <summary>Why the stock of a product changed.</summary>
public enum StockMovementType
{
    /// <summary>Stock added by a purchase from a supplier.</summary>
    Purchase = 1,

    /// <summary>Stock taken out by a sale to a customer.</summary>
    Sale = 2,

    /// <summary>A manual correction (damaged goods, stock count, opening balance...).</summary>
    Adjustment = 3
}

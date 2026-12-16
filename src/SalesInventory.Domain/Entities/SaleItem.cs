namespace SalesInventory.Domain.Entities;

/// <summary>One product line inside a sale.</summary>
public class SaleItem
{
    public int Id { get; set; }

    public int SaleId { get; set; }
    public Sale Sale { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    /// <summary>
    /// The product name copied at the moment of the sale.
    /// If the product is renamed later, the old invoice still shows what was actually sold.
    /// </summary>
    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    /// <summary>Selling price of one unit at the moment of the sale.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Purchase price of one unit at the moment of the sale (used for the profit).</summary>
    public decimal UnitCost { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;

    public decimal LineProfit => (UnitPrice - UnitCost) * Quantity;
}

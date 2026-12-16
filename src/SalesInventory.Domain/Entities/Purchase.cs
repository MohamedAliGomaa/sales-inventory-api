namespace SalesInventory.Domain.Entities;

/// <summary>
/// One purchase invoice from a supplier. Recording it adds stock to the products inside it.
/// </summary>
public class Purchase
{
    public int Id { get; set; }

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;

    public decimal TotalAmount { get; set; }

    public string? Notes { get; set; }

    /// <summary>Id of the user who recorded the purchase.</summary>
    public string CreatedByUserId { get; set; } = string.Empty;

    public ICollection<PurchaseItem> Items { get; set; } = new List<PurchaseItem>();
}

namespace SalesInventory.Domain.Entities;

/// <summary>
/// One sales invoice: what was sold, to whom, and the money involved.
/// The totals are calculated once when the sale is recorded and stored,
/// so an old invoice never changes when product prices change later.
/// </summary>
public class Sale
{
    public int Id { get; set; }

    /// <summary>Optional: a walk-in customer does not need to be registered.</summary>
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public DateTime SaleDate { get; set; } = DateTime.UtcNow;

    /// <summary>Sum of the line totals: what the customer paid.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>What these units cost the shop when they were bought.</summary>
    public decimal TotalCost { get; set; }

    /// <summary>TotalAmount - TotalCost.</summary>
    public decimal Profit { get; set; }

    /// <summary>Id of the user (seller) who recorded the sale. Comes from ASP.NET Identity.</summary>
    public string CreatedByUserId { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}

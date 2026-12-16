namespace SalesInventory.Domain.Entities;

/// <summary>
/// A simple grouping for products (for example "Drinks" or "Dairy").
/// Kept as its own table so the product list can be filtered by category.
/// </summary>
public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Products that belong to this category.</summary>
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

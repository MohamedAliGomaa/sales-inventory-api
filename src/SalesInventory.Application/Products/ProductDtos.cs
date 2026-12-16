using System.ComponentModel.DataAnnotations;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Products;

/// <summary>What the API returns for a product.</summary>
public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; }
    public bool IsLowStock { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>Body of POST /api/products.</summary>
public class CreateProductRequest
{
    [Required(ErrorMessage = "Product name is required.")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "SKU is required.")]
    [MaxLength(50)]
    public string Sku { get; set; } = string.Empty;

    public int? CategoryId { get; set; }

    [Range(0, 1_000_000, ErrorMessage = "Purchase price cannot be negative.")]
    public decimal PurchasePrice { get; set; }

    [Range(0, 1_000_000, ErrorMessage = "Sale price cannot be negative.")]
    public decimal SalePrice { get; set; }

    /// <summary>Opening stock. It is written to the stock history as an adjustment.</summary>
    [Range(0, 1_000_000, ErrorMessage = "Stock quantity cannot be negative.")]
    public int StockQuantity { get; set; }

    [Range(0, 1_000_000)]
    public int LowStockThreshold { get; set; } = 5;
}

/// <summary>Body of PUT /api/products/{id}.</summary>
public class UpdateProductRequest
{
    [Required(ErrorMessage = "Product name is required.")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public int? CategoryId { get; set; }

    [Range(0, 1_000_000)]
    public decimal PurchasePrice { get; set; }

    [Range(0, 1_000_000)]
    public decimal SalePrice { get; set; }

    [Range(0, 1_000_000)]
    public int LowStockThreshold { get; set; } = 5;

    public bool IsActive { get; set; } = true;
}

/// <summary>
/// The filters the client can send on GET /api/products.
/// Every property is optional, so calling the endpoint with no query string returns page 1 of everything.
/// </summary>
public class ProductQuery
{
    /// <summary>Free text matched against the name and the SKU.</summary>
    public string? Search { get; set; }

    public int? CategoryId { get; set; }

    /// <summary>When true, returns only products that need restocking.</summary>
    public bool? OnlyLowStock { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}

/// <summary>
/// Hand-written mapping instead of AutoMapper: it is one line per field, it is easy to debug,
/// and the compiler tells us when a field is missing.
/// </summary>
public static class ProductMapping
{
    public static ProductDto ToDto(this Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Sku = product.Sku,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name,
        PurchasePrice = product.PurchasePrice,
        SalePrice = product.SalePrice,
        StockQuantity = product.StockQuantity,
        LowStockThreshold = product.LowStockThreshold,
        IsLowStock = product.StockQuantity <= product.LowStockThreshold,
        IsActive = product.IsActive,
        CreatedAt = product.CreatedAt
    };
}

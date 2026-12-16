using System.ComponentModel.DataAnnotations;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Categories;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>How many products use this category.</summary>
    public int ProductCount { get; set; }
}

public class CreateCategoryRequest
{
    [Required(ErrorMessage = "Category name is required.")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}

public static class CategoryMapping
{
    public static CategoryDto ToDto(this Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        ProductCount = category.Products?.Count ?? 0
    };
}

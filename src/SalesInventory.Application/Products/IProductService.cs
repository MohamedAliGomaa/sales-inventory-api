using SalesInventory.Application.Common.Models;

namespace SalesInventory.Application.Products;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetPagedAsync(ProductQuery query, CancellationToken cancellationToken = default);

    Task<ProductDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);

    Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken = default);

    /// <summary>Deactivates a product instead of deleting it, so old invoices keep working.</summary>
    Task DeactivateAsync(int id, CancellationToken cancellationToken = default);
}

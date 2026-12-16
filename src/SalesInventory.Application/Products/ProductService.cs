using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Common.Exceptions;
using SalesInventory.Application.Common.Interfaces;
using SalesInventory.Application.Common.Models;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Products;

/// <summary>
/// All the business rules around products: unique SKU, prices are not negative,
/// and a product that was ever sold is deactivated instead of deleted.
/// </summary>
public class ProductService : IProductService
{
    private readonly IApplicationDbContext _db;

    public ProductService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<ProductDto>> GetPagedAsync(ProductQuery query, CancellationToken cancellationToken = default)
    {
        // Clamp the paging values so a client cannot ask for 1,000,000 rows by accident.
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;

        // AsNoTracking because we only read: EF does not need to watch these rows for changes.
        var products = _db.Products.AsNoTracking().Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            products = products.Where(p => p.Name.Contains(term) || p.Sku.Contains(term));
        }

        if (query.CategoryId is not null)
        {
            products = products.Where(p => p.CategoryId == query.CategoryId);
        }

        if (query.OnlyLowStock == true)
        {
            products = products.Where(p => p.StockQuantity <= p.LowStockThreshold);
        }

        var totalCount = await products.CountAsync(cancellationToken);

        var items = await products
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => p.ToDto())
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ProductDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            throw new NotFoundException($"Product {id} was not found.");
        }

        return product.ToDto();
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        var sku = request.Sku.Trim();

        var skuAlreadyUsed = await _db.Products.AnyAsync(p => p.Sku == sku, cancellationToken);
        if (skuAlreadyUsed)
        {
            throw new BusinessRuleException($"The SKU '{sku}' is already used by another product.");
        }

        if (request.CategoryId is not null)
        {
            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == request.CategoryId, cancellationToken);
            if (!categoryExists)
            {
                throw new NotFoundException($"Category {request.CategoryId} was not found.");
            }
        }

        var product = new Product
        {
            Name = request.Name.Trim(),
            Sku = sku,
            CategoryId = request.CategoryId,
            PurchasePrice = request.PurchasePrice,
            SalePrice = request.SalePrice,
            StockQuantity = request.StockQuantity,
            LowStockThreshold = request.LowStockThreshold,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.Products.Add(product);

        // The opening stock is a stock movement too, so the history starts from zero and adds up.
        if (request.StockQuantity > 0)
        {
            _db.StockMovements.Add(new StockMovement
            {
                Product = product,
                Quantity = request.StockQuantity,
                StockAfter = request.StockQuantity,
                Type = StockMovementType.Adjustment,
                Note = "Opening stock",
                CreatedAt = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync(cancellationToken);

        // Load the category name for the response.
        return await GetByIdAsync(product.Id, cancellationToken);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException($"Product {id} was not found.");
        }

        if (request.CategoryId is not null)
        {
            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == request.CategoryId, cancellationToken);
            if (!categoryExists)
            {
                throw new NotFoundException($"Category {request.CategoryId} was not found.");
            }
        }

        // Note: the stock quantity is NOT edited here. Stock only changes through
        // purchases, sales and explicit adjustments, so the history always explains it.
        product.Name = request.Name.Trim();
        product.CategoryId = request.CategoryId;
        product.PurchasePrice = request.PurchasePrice;
        product.SalePrice = request.SalePrice;
        product.LowStockThreshold = request.LowStockThreshold;
        product.IsActive = request.IsActive;

        await _db.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeactivateAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException($"Product {id} was not found.");
        }

        product.IsActive = false;
        await _db.SaveChangesAsync(cancellationToken);
    }
}

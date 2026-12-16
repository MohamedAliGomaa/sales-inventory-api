using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Common.Exceptions;
using SalesInventory.Application.Common.Interfaces;
using SalesInventory.Application.Common.Models;
using SalesInventory.Application.Products;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Stock;

public class StockService : IStockService
{
    private readonly IApplicationDbContext _db;

    public StockService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<StockMovementDto>> GetMovementsAsync(int? productId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 20 : pageSize;

        var movements = _db.StockMovements
            .AsNoTracking()
            .Include(m => m.Product)
            .AsQueryable();

        if (productId is not null)
        {
            movements = movements.Where(m => m.ProductId == productId);
        }

        var totalCount = await movements.CountAsync(cancellationToken);

        var items = await movements
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<StockMovementDto>
        {
            Items = items.Select(m => m.ToDto()).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ProductDto> AdjustAsync(int productId, AdjustStockRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);

        if (product is null)
        {
            throw new NotFoundException($"Product {productId} was not found.");
        }

        if (request.NewQuantity < 0)
        {
            throw new BusinessRuleException("Stock quantity cannot be negative.");
        }

        var difference = request.NewQuantity - product.StockQuantity;
        if (difference == 0)
        {
            throw new BusinessRuleException("The stock already has this quantity, so there is nothing to adjust.");
        }

        product.StockQuantity = request.NewQuantity;

        _db.StockMovements.Add(new StockMovement
        {
            ProductId = product.Id,
            Quantity = difference,
            StockAfter = product.StockQuantity,
            Type = StockMovementType.Adjustment,
            Note = string.IsNullOrWhiteSpace(request.Note) ? "Manual stock adjustment" : request.Note.Trim(),
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync(cancellationToken);

        return product.ToDto();
    }
}

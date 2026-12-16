using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Common.Exceptions;
using SalesInventory.Application.Common.Interfaces;
using SalesInventory.Application.Common.Models;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Purchases;

public class PurchaseService : IPurchaseService
{
    private readonly IApplicationDbContext _db;

    public PurchaseService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PurchaseDto> CreateAsync(CreatePurchaseRequest request, string userId, CancellationToken cancellationToken = default)
    {
        if (request.Items.Count == 0)
        {
            throw new BusinessRuleException("The purchase must contain at least one item.");
        }

        var duplicate = request.Items
            .GroupBy(i => i.ProductId)
            .FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
        {
            throw new BusinessRuleException(
                $"Product {duplicate.Key} appears more than once in this purchase. Increase its quantity instead.");
        }

        var supplierExists = await _db.Suppliers.AnyAsync(s => s.Id == request.SupplierId, cancellationToken);
        if (!supplierExists)
        {
            throw new NotFoundException($"Supplier {request.SupplierId} was not found.");
        }

        var productIds = request.Items.Select(i => i.ProductId).ToList();
        var products = await _db.Products
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync(cancellationToken);

        var purchase = new Purchase
        {
            SupplierId = request.SupplierId,
            Notes = request.Notes?.Trim(),
            PurchaseDate = DateTime.UtcNow,
            CreatedByUserId = userId
        };

        foreach (var line in request.Items)
        {
            var product = products.FirstOrDefault(p => p.Id == line.ProductId)
                ?? throw new NotFoundException($"Product {line.ProductId} was not found.");

            purchase.Items.Add(new PurchaseItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = line.Quantity,
                UnitCost = line.UnitCost
            });

            // A purchase adds stock...
            product.StockQuantity += line.Quantity;

            // ...and we remember the last cost price, because that is what the next
            // sale will use to calculate profit. (A bigger shop would use a weighted
            // average cost; this simple "last price" rule is easy to explain to the owner.)
            product.PurchasePrice = line.UnitCost;

            _db.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                Quantity = line.Quantity,
                StockAfter = product.StockQuantity,
                Type = StockMovementType.Purchase,
                Purchase = purchase,
                CreatedAt = purchase.PurchaseDate
            });
        }

        purchase.TotalAmount = purchase.Items.Sum(i => i.UnitCost * i.Quantity);

        _db.Purchases.Add(purchase);
        await _db.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(purchase.Id, cancellationToken);
    }

    public async Task<PagedResult<PurchaseDto>> GetPagedAsync(PurchaseQuery query, CancellationToken cancellationToken = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;

        var purchases = _db.Purchases
            .AsNoTracking()
            .Include(p => p.Supplier)
            .Include(p => p.Items)
            .AsQueryable();

        if (query.From is not null)
        {
            purchases = purchases.Where(p => p.PurchaseDate >= query.From);
        }

        if (query.To is not null)
        {
            purchases = purchases.Where(p => p.PurchaseDate <= query.To);
        }

        if (query.SupplierId is not null)
        {
            purchases = purchases.Where(p => p.SupplierId == query.SupplierId);
        }

        var totalCount = await purchases.CountAsync(cancellationToken);

        var items = await purchases
            .OrderByDescending(p => p.PurchaseDate)
            .ThenByDescending(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<PurchaseDto>
        {
            Items = items.Select(p => p.ToDto()).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PurchaseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var purchase = await _db.Purchases
            .AsNoTracking()
            .Include(p => p.Supplier)
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (purchase is null)
        {
            throw new NotFoundException($"Purchase {id} was not found.");
        }

        return purchase.ToDto();
    }
}

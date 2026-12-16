using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Common.Exceptions;
using SalesInventory.Application.Common.Interfaces;
using SalesInventory.Application.Common.Models;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Sales;

public class SaleService : ISaleService
{
    private readonly IApplicationDbContext _db;

    public SaleService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<SaleDto> CreateAsync(CreateSaleRequest request, string userId, CancellationToken cancellationToken = default)
    {
        if (request.Items.Count == 0)
        {
            throw new BusinessRuleException("The sale must contain at least one item.");
        }

        // Rule 1: the same product cannot appear twice in one invoice.
        // The seller should increase the quantity of the existing line instead.
        var duplicate = request.Items
            .GroupBy(i => i.ProductId)
            .FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
        {
            throw new BusinessRuleException(
                $"Product {duplicate.Key} appears more than once in this sale. Increase its quantity instead.");
        }

        if (request.CustomerId is not null)
        {
            var customerExists = await _db.Customers.AnyAsync(c => c.Id == request.CustomerId, cancellationToken);
            if (!customerExists)
            {
                throw new NotFoundException($"Customer {request.CustomerId} was not found.");
            }
        }

        // Load all the products in one query instead of one query per line.
        var productIds = request.Items.Select(i => i.ProductId).ToList();
        var products = await _db.Products
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync(cancellationToken);

        var sale = new Sale
        {
            CustomerId = request.CustomerId,
            Notes = request.Notes?.Trim(),
            SaleDate = DateTime.UtcNow,
            CreatedByUserId = userId
        };

        foreach (var line in request.Items)
        {
            var product = products.FirstOrDefault(p => p.Id == line.ProductId)
                ?? throw new NotFoundException($"Product {line.ProductId} was not found.");

            if (!product.IsActive)
            {
                throw new BusinessRuleException($"Product '{product.Name}' is not available for sale.");
            }

            // Rule 2: stock can never go negative.
            if (product.StockQuantity < line.Quantity)
            {
                throw new BusinessRuleException(
                    $"Not enough stock for '{product.Name}'. Available: {product.StockQuantity}, requested: {line.Quantity}.");
            }

            sale.Items.Add(new SaleItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = line.Quantity,
                UnitPrice = product.SalePrice,
                UnitCost = product.PurchasePrice
            });

            // Rule 3: a sale reduces the stock...
            product.StockQuantity -= line.Quantity;

            // ...and every change is written to the history, in the same transaction as the sale.
            _db.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                Quantity = -line.Quantity,
                StockAfter = product.StockQuantity,
                Type = StockMovementType.Sale,
                Sale = sale,
                CreatedAt = sale.SaleDate
            });
        }

        // Rule 4: profit is what the customer paid minus what the units cost the shop.
        sale.TotalAmount = sale.Items.Sum(i => i.UnitPrice * i.Quantity);
        sale.TotalCost = sale.Items.Sum(i => i.UnitCost * i.Quantity);
        sale.Profit = sale.TotalAmount - sale.TotalCost;

        _db.Sales.Add(sale);

        // One SaveChanges = one transaction: the sale, its lines, the new stock
        // and the stock history are all written together, or none of them is.
        await _db.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(sale.Id, cancellationToken);
    }

    public async Task<PagedResult<SaleDto>> GetPagedAsync(SaleQuery query, CancellationToken cancellationToken = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;

        var sales = _db.Sales
            .AsNoTracking()
            .Include(s => s.Customer)
            .Include(s => s.Items)
            .AsQueryable();

        if (query.From is not null)
        {
            sales = sales.Where(s => s.SaleDate >= query.From);
        }

        if (query.To is not null)
        {
            sales = sales.Where(s => s.SaleDate <= query.To);
        }

        if (query.CustomerId is not null)
        {
            sales = sales.Where(s => s.CustomerId == query.CustomerId);
        }

        if (!string.IsNullOrWhiteSpace(query.CreatedByUserId))
        {
            sales = sales.Where(s => s.CreatedByUserId == query.CreatedByUserId);
        }

        var totalCount = await sales.CountAsync(cancellationToken);

        var items = await sales
            .OrderByDescending(s => s.SaleDate)
            .ThenByDescending(s => s.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<SaleDto>
        {
            Items = items.Select(s => s.ToDto()).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<SaleDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var sale = await _db.Sales
            .AsNoTracking()
            .Include(s => s.Customer)
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (sale is null)
        {
            throw new NotFoundException($"Sale {id} was not found.");
        }

        return sale.ToDto();
    }
}

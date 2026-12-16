using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Common.Exceptions;
using SalesInventory.Application.Common.Interfaces;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Suppliers;

public class SupplierService : ISupplierService
{
    private readonly IApplicationDbContext _db;

    public SupplierService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<SupplierDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var suppliers = await _db.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);

        return suppliers.Select(s => s.ToDto()).ToList();
    }

    public async Task<SupplierDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var supplier = await _db.Suppliers.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (supplier is null)
        {
            throw new NotFoundException($"Supplier {id} was not found.");
        }

        return supplier.ToDto();
    }

    public async Task<SupplierDto> CreateAsync(CreateSupplierRequest request, CancellationToken cancellationToken = default)
    {
        var supplier = new Supplier
        {
            Name = request.Name.Trim(),
            Phone = request.Phone?.Trim(),
            Email = request.Email?.Trim(),
            Address = request.Address?.Trim(),
            Notes = request.Notes?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Suppliers.Add(supplier);
        await _db.SaveChangesAsync(cancellationToken);

        return supplier.ToDto();
    }

    public async Task<SupplierDto> UpdateAsync(int id, CreateSupplierRequest request, CancellationToken cancellationToken = default)
    {
        var supplier = await _db.Suppliers.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (supplier is null)
        {
            throw new NotFoundException($"Supplier {id} was not found.");
        }

        supplier.Name = request.Name.Trim();
        supplier.Phone = request.Phone?.Trim();
        supplier.Email = request.Email?.Trim();
        supplier.Address = request.Address?.Trim();
        supplier.Notes = request.Notes?.Trim();

        await _db.SaveChangesAsync(cancellationToken);

        return supplier.ToDto();
    }
}

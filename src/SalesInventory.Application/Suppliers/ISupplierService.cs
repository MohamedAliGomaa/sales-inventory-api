namespace SalesInventory.Application.Suppliers;

public interface ISupplierService
{
    Task<List<SupplierDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<SupplierDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<SupplierDto> CreateAsync(CreateSupplierRequest request, CancellationToken cancellationToken = default);

    Task<SupplierDto> UpdateAsync(int id, CreateSupplierRequest request, CancellationToken cancellationToken = default);
}

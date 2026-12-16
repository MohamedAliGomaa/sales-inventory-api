using SalesInventory.Application.Common.Models;

namespace SalesInventory.Application.Purchases;

public interface IPurchaseService
{
    /// <summary>Records a purchase from a supplier and adds the bought quantities to the stock.</summary>
    Task<PurchaseDto> CreateAsync(CreatePurchaseRequest request, string userId, CancellationToken cancellationToken = default);

    Task<PagedResult<PurchaseDto>> GetPagedAsync(PurchaseQuery query, CancellationToken cancellationToken = default);

    Task<PurchaseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}

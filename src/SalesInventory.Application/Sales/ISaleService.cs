using SalesInventory.Application.Common.Models;

namespace SalesInventory.Application.Sales;

public interface ISaleService
{
    /// <summary>
    /// Records a sale: checks the stock, reduces it, writes the stock history and
    /// calculates the profit. This is the most important method in the project.
    /// </summary>
    Task<SaleDto> CreateAsync(CreateSaleRequest request, string userId, CancellationToken cancellationToken = default);

    Task<PagedResult<SaleDto>> GetPagedAsync(SaleQuery query, CancellationToken cancellationToken = default);

    Task<SaleDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}

using SalesInventory.Application.Common.Models;
using SalesInventory.Application.Products;

namespace SalesInventory.Application.Stock;

public interface IStockService
{
    /// <summary>The stock history, newest first. Pass a product id to see one product only.</summary>
    Task<PagedResult<StockMovementDto>> GetMovementsAsync(int? productId, int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Corrects the stock to a counted quantity and writes the difference to the history.</summary>
    Task<ProductDto> AdjustAsync(int productId, AdjustStockRequest request, CancellationToken cancellationToken = default);
}

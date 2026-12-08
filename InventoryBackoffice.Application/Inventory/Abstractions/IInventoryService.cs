using InventoryBackoffice.Application.Inventory.Dtos;

namespace InventoryBackoffice.Application.Inventory.Abstractions
{
    public interface IInventoryService
    {
        Task<IReadOnlyList<StockItemDto>> GetStockByProductAsync(int productId, CancellationToken cancellationToken = default);

        Task<AdjustStockResponse?> AdjustQuantityAsync(AdjustStockRequest request, CancellationToken cancellationToken = default);
    }
}

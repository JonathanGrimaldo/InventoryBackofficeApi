using InventoryBackoffice.Application.Inventory.Dtos;
using InventoryBackoffice.Models;

namespace InventoryBackoffice.Application.Inventory.Abstractions
{
    public interface IInventoryStore
    {
        Task<ProductInventory?> GetProductInventoryAsync(AdjustStockRequest request, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<StockItemDto>> GetStockByProductAsync(
            int prodcutId, CancellationToken cancellationToken = default);

        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}

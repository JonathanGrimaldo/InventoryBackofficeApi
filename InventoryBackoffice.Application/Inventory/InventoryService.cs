using InventoryBackoffice.Application.Inventory.Abstractions;
using InventoryBackoffice.Application.Inventory.Dtos;

namespace InventoryBackoffice.Application.Inventory
{
    public sealed class InventoryService(IInventoryStore inventoryStore) : IInventoryService
    {
        private readonly IInventoryStore _inventoryStore = inventoryStore;

        public async Task<AdjustStockResponse?> AdjustQuantityAsync(AdjustStockRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var productInventory = await _inventoryStore.GetProductInventoryAsync(request);

                if (productInventory is null) throw new Exception("Product inventory record not found.");

                var newQuantity = checked((short)(productInventory.Quantity + request.QuantityDelta));
                if (newQuantity < 0) throw new Exception("Resulting stock cannot be negative.");

                short previousQuantity = productInventory.Quantity;

                productInventory.Quantity = newQuantity;
                productInventory.ModifiedDate = DateTime.UtcNow;

                await _inventoryStore.SaveChangesAsync(cancellationToken);

                return new AdjustStockResponse(
                    productInventory.ProductId,
                    productInventory.LocationId,
                    previousQuantity,
                    newQuantity
                );
            }
            catch
            {
                throw;
            }
        }

        public async Task<IReadOnlyList<StockItemDto>> GetStockByProductAsync(int productId, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _inventoryStore.GetStockByProductAsync(productId, cancellationToken);
            }
            catch
            {
                throw;
            }
        }
    }
}

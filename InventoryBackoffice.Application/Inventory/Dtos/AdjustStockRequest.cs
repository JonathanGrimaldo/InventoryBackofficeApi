namespace InventoryBackoffice.Application.Inventory.Dtos
{
    public sealed record AdjustStockRequest(
        int ProductId,
        short LocationId,
        short QuantityDelta
    );
}

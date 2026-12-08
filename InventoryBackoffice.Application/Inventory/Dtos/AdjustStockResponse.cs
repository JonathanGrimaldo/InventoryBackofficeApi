namespace InventoryBackoffice.Application.Inventory.Dtos
{
    public sealed record AdjustStockResponse(
         int ProductId,
        short LocationId,
        short PreviousQuantity,
        short NewQuantity
    );
}

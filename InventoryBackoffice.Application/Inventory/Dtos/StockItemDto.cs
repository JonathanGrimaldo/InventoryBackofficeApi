namespace InventoryBackoffice.Application.Inventory.Dtos
{
    public sealed record StockItemDto(
        int ProductId,
        string ProductNumber,
        string ProductName,
        short LocationId,
        string LocationName,
        string Shelf,
        byte Bin,
        short Quantity,
        short ReorderPoint
       );
}

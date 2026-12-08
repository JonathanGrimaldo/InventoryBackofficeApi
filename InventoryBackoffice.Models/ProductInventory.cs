namespace InventoryBackoffice.Models
{
    public class ProductInventory
    {
        public int ProductId { get; set; }
        public short LocationId { get; set; }
        public string Shelf { get; set; } = string.Empty;
        public byte Bin { get; set; }
        public short Quantity { get; set; }
        public DateTime ModifiedDate { get; set; }
        public Product Product { get; set; } = null!;
        public Location Location { get; set; } = null!;
    }
}

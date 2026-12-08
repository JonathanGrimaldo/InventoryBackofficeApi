namespace InventoryBackoffice.Models
{
    public class Location
    {
        public short LocationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal CostRate { get; set; }
        public decimal Availability { get; set; }

        public ICollection<ProductInventory> Inventories { get; set; } = [];
    }
}

using InventoryBackoffice.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryBackoffice.Infrastructure.Persistence
{
    public class AdventureWorksInventoryDbContext(DbContextOptions<AdventureWorksInventoryDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<ProductInventory> ProductInventories { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Product", "Production");
                entity.HasKey(e => e.ProductId);
                entity.Property(e => e.ProductId).HasColumnName("ProductID");
                entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
                entity.Property(e => e.ProductNumber).HasMaxLength(25).IsRequired();
                entity.Property(e => e.StandardCost).HasColumnType("money");
                entity.Property(e => e.ListPrice).HasColumnType("money");
            });

            modelBuilder.Entity<Location>(entity =>
            {
                entity.ToTable("Location", "Production");
                entity.HasKey(e => e.LocationId);
                entity.Property(e => e.LocationId).HasColumnName("LocationID");
                entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
                entity.Property(e => e.CostRate).HasColumnType("smallmoney");
                entity.Property(e => e.Availability).HasColumnType("decimal(8, 2)");
            });


            modelBuilder.Entity<ProductInventory>(entity =>
            {
                entity.ToTable("ProductInventory", "Production");
                entity.HasKey(e => new { e.ProductId, e.LocationId });
                entity.Property(e => e.ProductId).HasColumnName("ProductID");
                entity.Property(e => e.LocationId).HasColumnName("LocationID");
                entity.Property(e => e.Shelf).HasMaxLength(10).IsRequired();

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.Inventories)
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Location)
                    .WithMany(l => l.Inventories)
                    .HasForeignKey(e => e.LocationId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}

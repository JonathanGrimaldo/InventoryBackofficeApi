using InventoryBackoffice.Application.Inventory.Abstractions;
using InventoryBackoffice.Application.Inventory.Dtos;
using InventoryBackoffice.Infrastructure.Persistence;
using InventoryBackoffice.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryBackoffice.Infrastructure.Services
{
    public sealed class InventoryStoreService(AdventureWorksInventoryDbContext dbContext) : IInventoryStore
    {
        public async Task<ProductInventory?> GetProductInventoryAsync(AdjustStockRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                return await dbContext.ProductInventories
                .FirstOrDefaultAsync(
                    pi => pi.ProductId == request.ProductId && pi.LocationId == request.LocationId,
                    cancellationToken
                );
            }
            catch
            {
                throw;
            }
        }
        public async Task<IReadOnlyList<StockItemDto>> GetStockByProductAsync(int prodcutId, CancellationToken cancellationToken = default)
        {
            try
            {
                return await dbContext.ProductInventories.AsNoTracking()
                                                         .Where(x => x.ProductId == prodcutId)
                                                         .Select(x => new StockItemDto(
                                                             x.ProductId,
                                                             x.Product.ProductNumber,
                                                             x.Product.Name,
                                                             x.LocationId,
                                                             x.Location.Name,
                                                             x.Shelf,
                                                             x.Bin,
                                                             x.Quantity,
                                                             x.Product.ReorderPoint))
                                                         .ToListAsync(cancellationToken);
            }
            catch
            {
                throw;
            }
        }
        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                throw;
            }
        }
    }
}

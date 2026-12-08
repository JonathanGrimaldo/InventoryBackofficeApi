using InventoryBackoffice.Application.Inventory.Abstractions;
using InventoryBackoffice.Infrastructure.Persistence;
using InventoryBackoffice.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryBackoffice.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            
            // Database configuration
            var connectionString = configuration.GetConnectionString("AdventureWorks2022")
                ?? throw new InvalidOperationException("Missing connection string 'AdventureWorks2022'.");

            services.AddDbContext<AdventureWorksInventoryDbContext>(options =>
            options.UseSqlServer(connectionString));


            // Add services to the container.
            services.AddScoped<IInventoryStore, InventoryStoreService>();

            return services;
        }
    }
}

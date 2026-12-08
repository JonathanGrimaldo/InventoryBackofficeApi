using FluentValidation;
using InventoryBackoffice.Application.Inventory;
using InventoryBackoffice.Application.Inventory.Abstractions;
using InventoryBackoffice.Application.Inventory.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryBackoffice.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Fluent validation assembly source
            services.AddValidatorsFromAssemblyContaining<AdjustStockValidator>();

            // Add services to the container.
            services.AddScoped<IInventoryService, InventoryService>();

            return services;
        }
    }
}

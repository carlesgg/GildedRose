using GildedRose.Application.Contracts;
using GildedRose.Application.Services.Implementations;
using Microsoft.Extensions.DependencyInjection;


namespace GildedRose.Application.Services.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static void AddApplication(this IServiceCollection services)
        {
            services.AddServicesLayer();
        }

        public static void AddServicesLayer(this IServiceCollection services)
        {
            // Register services here
            services
                .AddScoped<IInventoryUpdateService, InventoryUpdateService>();
        }
    }
}

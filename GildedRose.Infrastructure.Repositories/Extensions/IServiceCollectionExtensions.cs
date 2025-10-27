using GildedRose.Domain.RepositoryContracts;
using GildedRose.Infrastructure.Repositories.Implementations;
using Microsoft.Extensions.DependencyInjection;

namespace GildedRose.Infrastructure.Repositories.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static void AddInfrastructure(this IServiceCollection services)
        {
            services.AddServicesLayer();
        }

        public static void AddServicesLayer(this IServiceCollection services)
        {
            // Register services here
            services
                .AddScoped<IItemRepository, ItemRepository>();
        }
    }
}

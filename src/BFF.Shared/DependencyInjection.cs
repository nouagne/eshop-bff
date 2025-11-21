using BFF.Shared.Services.Catalog;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BFF.Shared;

public static class DependencyInjection
{
    public static IServiceCollection AddBFFShared(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient("catalogService", (serviceProvider, client) =>
        {
            client.BaseAddress = new Uri(configuration["CatalogServiceUrl"] ??
                                         throw new Exception("Missing CatalogServiceUrl configuration value"));
        });
        
        services.AddScoped<ICatalogService, CatalogService>();
        
        return services;
    }
}
using ProductService.BusinessLogicLayer.Mappers;
using Microsoft.Extensions.DependencyInjection;

namespace ProductService.BusinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {
        services.AddAutoMapper(c=>c.AddMaps(typeof(ProductAddRequestToProductMappingProfile).Assembly));
        return services;
    }
}
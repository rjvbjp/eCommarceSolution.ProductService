using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProductService.BusinessLogicLayer.Mappers;
using ProductService.BusinessLogicLayer.ServiceContracts;
using ProductService.BusinessLogicLayer.Validators;
using ProductService.BusinessLogicLayer.Services;

namespace ProductService.BusinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {
        services.AddAutoMapper(c=>c.AddMaps(typeof(ProductAddRequestToProductMappingProfile).Assembly));

        services.AddValidatorsFromAssemblyContaining<ProductAddRequestValidator>();

        services.AddScoped<IProductsService, ProductsService>();
        return services;
    }
}
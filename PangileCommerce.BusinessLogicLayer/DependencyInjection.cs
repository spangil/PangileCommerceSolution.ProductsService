using eCommerce.BusinessLogicLayer.Mappers;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PangileCommerce.BusinessLogicLayer.Mappers;
using PangileCommerce.BusinessLogicLayer.ServiceContracts;
using PangileCommerce.BusinessLogicLayer.Services;
using PangileCommerce.BusinessLogicLayer.Validators;


namespace PangileCommerce.BusinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {
        //add business access layer into the IoC container.

        // Provide an explicit (possibly empty) configuration action first, then the Assembly.
        // This matches an overload that accepts Action<IMapperConfigurationExpression> as the first parameter
        // and assemblies afterwards, avoiding the CS1503 error.
        services.AddAutoMapper(cfg => { }, typeof(ProductAddRequestToProductMappingProfile).Assembly);

        //services.AddAutoMapper(cfg => cfg.AddProfile(new ProductAddRequestToProductMappingProfile()));

        services.AddScoped<IProductsService, ProductsService>();
        services.AddValidatorsFromAssemblyContaining<ProductAddRequestValidator>();
        //services.AddAutoMapper(cfg => cfg.AddProfile(new ProductUpdateRequestToProductMappingProfile()));
        //services.AddAutoMapper(cfg => cfg.AddProfile(new ProductToProductResponseMappingProfile()));

        return services;
    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PangileCommerce.DataAccessLayer.Context;
using PangileCommerce.DataAccessLayer.Repositories;
using PangileCommerce.DataAccessLayer.RepositoryContracts;


namespace PangileCommerce.DataAccessLayer;

public static class DependencyInjection
{
    
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, IConfiguration configuration)
    {
        //add data access layer into the IoC container.

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseMySQL(configuration.GetConnectionString("DefaultConnection")!);
        });

        services.AddScoped<IProductsRepository, ProductsRepository>();

        return services;
    }
}

using Microsoft.EntityFrameworkCore;
using WebService.Infrastructure.Data;
using WebService.Infrastructure.Repositories;
using WebService.Services;

namespace WebService;

public static class RegisterModule
{
    public static IServiceCollection AddAppDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MainConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:MainConnection is not configured.");

        services.AddDbContext<WarehouseDbContext>(options => options.UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention());

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductService, ProductService>();

        return services;
    }
}


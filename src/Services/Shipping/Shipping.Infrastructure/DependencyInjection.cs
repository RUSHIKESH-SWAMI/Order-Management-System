using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Shipping.Application;
using Shipping.Infrastructure.Persistence;

namespace Shipping.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddShippingInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ShippingDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IShipmentRepository, ShipmentRepository>();

        return services;
    }
}

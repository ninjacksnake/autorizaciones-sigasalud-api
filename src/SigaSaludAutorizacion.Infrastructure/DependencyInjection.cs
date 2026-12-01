using SigaSaludAutorizacion.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SigaSaludAutorizacion.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SigaSaludAutorizacionConnectionString");
        
        services.AddDbContext<SigaSaludAutorizacionDbContext>(options =>
            options.UseSqlServer(connectionString));
        return services;
    }
}
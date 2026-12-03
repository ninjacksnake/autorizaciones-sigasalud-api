using SigaSaludAutorizacion.Infrastructure.Identity;
using SigaSaludAutorizacion.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SigaSaludAutorizacion.Infrastructure;
public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
       var connectionString = configuration.GetConnectionString("SigaSaludAuthorization");
      
      if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string 'SigaSaludAuthorization' not found.");
        }
       
        services.AddDbContext<SigaSaludAutorizacionDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddApplicationIdentity();

        return services;
    }
}
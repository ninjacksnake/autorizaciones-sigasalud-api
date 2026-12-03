using SigaSaludAutorizacion.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace SigaSaludAutorizacion.Infrastructure.Tests.Identity;
public class IdentityConfigurationTests
{
    public static IdentityOptions GetOptions()
    {
       var services = new ServiceCollection();
       
       services.AddApplicationIdentity();

       using var provider = services.BuildServiceProvider();
       
       return  provider
       .GetRequiredService<IOptions<IdentityOptions>>()
       .Value;

    }
}
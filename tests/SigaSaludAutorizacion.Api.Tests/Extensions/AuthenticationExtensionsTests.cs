using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SigaSaludAutorizacion.Api.Extensions;

namespace SigaSaludAutorizacion.Api.Tests.Extensions;

public class AuthenticationExtensionsTests
{
    [Fact]
    public void AddJwtAuthentication_WithValidConfiguration_ShouldConfigureJwtBearer()
    {
        var key = Convert.ToBase64String(new byte[32]);
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "SigaSalud",
                ["Jwt:Audience"] = "SigaSalud.Client",
                ["Jwt:SecretKey"] = key,
                ["Jwt:ExpiryMinutes"] = "15"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddJwtAuthentication(config);

        using var provider = services.BuildServiceProvider();
        var authOptions = provider.GetRequiredService<IOptions<AuthenticationOptions>>().Value;
        var jwtBearerOptions = provider.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
            .Get(JwtBearerDefaults.AuthenticationScheme);

        Assert.Equal(JwtBearerDefaults.AuthenticationScheme, authOptions.DefaultAuthenticateScheme);
        Assert.Equal("SigaSalud", jwtBearerOptions.TokenValidationParameters.ValidIssuer);
        Assert.Equal("SigaSalud.Client", jwtBearerOptions.TokenValidationParameters.ValidAudience);
    }

    [Fact]
    public void AddJwtAuthentication_WhenJwtSectionMissing_ShouldThrowInvalidOperationException()
    {
        var config = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();

        Assert.Throws<InvalidOperationException>(() => services.AddJwtAuthentication(config));
    }
}

using SigaSaludAutorizacion.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace SigaSaludAutorizacion.Infrastructure.Tests.Identity;

public class IdentityConfigurationTests
{
    private static IdentityOptions GetOptions()
    {
        var services = new ServiceCollection();

        services.AddApplicationIdentity();

        using var provider = services.BuildServiceProvider();

        return provider
        .GetRequiredService<IOptions<IdentityOptions>>()
        .Value;
    }

    [Fact]
    public void Password_Should_Have_AtLeast_twelve_Characters()
    {
        var options = GetOptions();
        Assert.True(12 >= options.Password.RequiredLength);
    }

    [Fact]
    public void Password_Should_RequireComplexity()
    {
        var options = GetOptions();
        Assert.True(options.Password.RequireDigit);
        Assert.True(options.Password.RequireLowercase);
        Assert.True(options.Password.RequireUppercase);
        Assert.True(options.Password.RequireNonAlphanumeric);
    }

    [Fact]
    public void Lockout_Should_Have_AtLeast_Five_Attempts()
    {
        var options = GetOptions();
        Assert.True(5 >= options.Lockout.MaxFailedAccessAttempts);
    }

    [Fact]
    public void Lockout_Should_Have_AtLeast_Five_Minutes()
    {
        var options = GetOptions();
        Assert.True(TimeSpan.FromMinutes(5) >= options.Lockout.DefaultLockoutTimeSpan);
    }
    
    [Fact]
    public void User_Should_Require_Unique_Email()
    {
        var options = GetOptions();
        Assert.True(options.User.RequireUniqueEmail);
    }
}
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using SigaSaludAutorizacion.Application.Abstractions.Security;
using SigaSaludAutorizacion.Infrastructure.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;


namespace SigaSaludAutorizacion.Infrastructure.Tests.Security;

public class JwtTokenServiceTests
{
    private readonly JwtOptions _options = new()
    {
        Issuer = "SigaSaludAutorizacion.Tests",
        Audience = "SigaSaludAutorizacion.Client",
        SecretKey = Convert.ToBase64String(new byte[32]),
        ExpiryMinutes = 15
    };

    private readonly TokenUser _user = new(
        Guid.NewGuid(),
        "operator@example.com",
        new[] { "Operator" },
        new[]
        {
            "authorization.create",
            "authorization.read"
        }
    );

    private JwtTokenService CreateService()
    {
        return new JwtTokenService(
            Options.Create(_options),
            TimeProvider.System
        );
    }

    [Fact]
    public void GenerateAccessToken_ShouldReturnValidToken()
    {
        var service = CreateService();

        var result = service.GenerateAccessToken(_user);

        Assert.False(string.IsNullOrWhiteSpace(result.Token));
    }

    [Fact]
    public void GenerateAccessToken_ShouldContainUserId()
    {
        var service = CreateService();

        var result = service.GenerateAccessToken(_user);

        var jwt = new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Token);

        Assert.Equal(_user.Id.ToString(), jwt.Subject);
    }

    [Fact]
    public void GenerateAccessToken_ShouldContainRoles()
    {
        var service = CreateService();

        var result = service.GenerateAccessToken(_user);

        var jwt = new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Token);

        Assert.Contains(jwt.Claims, claim =>
            claim.Type == "role" &&
            claim.Value == "Operator");
    }

    [Fact]
    public void GenerateAccessToken_ShouldContainPermissions()
    {
        var service = CreateService();

        var result = service.GenerateAccessToken(_user);

        var jwt = new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Token);

        Assert.Contains(jwt.Claims, claim =>
            claim.Type == "permission" &&
            claim.Value == "authorization.create");

        Assert.Contains(jwt.Claims, claim =>
            claim.Type == "permission" &&
            claim.Value == "authorization.read");
    }

    [Fact]
    public void GenerateAccessToken_ShouldHaveCorrectExpiration()
    {
        var service = CreateService();

        var before = DateTime.UtcNow;

        var result = service.GenerateAccessToken(_user);

        var after = DateTime.UtcNow;

        Assert.InRange(
            result.Expiration,
            before.AddMinutes(15),
            after.AddMinutes(15)
        );
    }

    [Fact]
    public void GenerateAccessToken_ShouldHaveValidSignature()
    {
        var service = CreateService();

        var result = service.GenerateAccessToken(_user);

        var handler = new JwtSecurityTokenHandler
        {
            MapInboundClaims = false
        };

        var principal = handler.ValidateToken(
            result.Token,
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _options.Issuer,

                ValidateAudience = true,
                ValidAudience = _options.Audience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Convert.FromBase64String(_options.SecretKey)
                ),

                ValidAlgorithms = new[]
                {
                    SecurityAlgorithms.HmacSha256
                },

                ClockSkew = TimeSpan.Zero
            },
            out _
        );

        Assert.Equal(
            _user.Id.ToString(),
            principal.FindFirst("sub")?.Value
        );
    }
}
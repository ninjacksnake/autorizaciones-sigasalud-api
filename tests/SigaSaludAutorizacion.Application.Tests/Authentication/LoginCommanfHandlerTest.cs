using SigaSaludAutorizacion.Application.Abstractions.Security;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using SigaSaludAutorizacion.Application.Features.Authentication.Commands.Login;
using NSubstitute;
using Xunit;

namespace SigaSaludAutorizacion.Application.Tests.Authentication;

public class LoginCommandHandlerTests
{
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;

    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _identityService = Substitute.For<IIdentityService>();
        _tokenService = Substitute.For<ITokenService>();

        _handler = new LoginCommandHandler(
            _identityService,
            _tokenService);
    }

    [Fact]
    public async Task Handle_ShouldReturnToken_WhenCredentialsAreValid()
    {
        // Arrange
        var command = new LoginCommand(
            "operator@example.com",
            "SecurePassword123!"
        );

        var user = new TokenUser(
            Guid.NewGuid(),
            command.Email,
            new[] { "Operator" },
            new[] { "authorization.read" }
        );

        var expiration = DateTime.UtcNow.AddMinutes(15);

        _identityService.AuthenticateAsync(
            command.Email,
            command.Password,
            Arg.Any<CancellationToken>()
        ).Returns(user);

        _tokenService.GenerateAccessToken(user)
            .Returns(new AccessToken("test-token", expiration));

        // Act
        var result = await _handler.Handle(
            command,
            CancellationToken.None
        );

        // Assert
        Assert.Equal("test-token", result.AccessToken);
        Assert.Equal(expiration, result.ExpiresAtUtc);
        Assert.Equal("Bearer", result.TokenType);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenCredentialsAreInvalid()
    {
        // Arrange
        var command = new LoginCommand(
            "operator@example.com",
            "WrongPassword"
        );

        _identityService.AuthenticateAsync(
            command.Email,
            command.Password,
            Arg.Any<CancellationToken>()
        ).Returns((TokenUser?)null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidCredentialException>(
            () => _handler.Handle(
                command,
                CancellationToken.None)
        );
    }

    [Fact]
    public async Task Handle_ShouldNotGenerateToken_WhenAuthenticationFails()
    {
        // Arrange
        var command = new LoginCommand(
            "operator@example.com",
            "WrongPassword"
        );

        _identityService.AuthenticateAsync(
            command.Email,
            command.Password,
            Arg.Any<CancellationToken>()
        ).Returns((TokenUser?)null);

        // Act
        await Assert.ThrowsAsync<InvalidCredentialException>(
            () => _handler.Handle(
                command,
                CancellationToken.None)
        );

        // Assert
        _tokenService.DidNotReceive()
            .GenerateAccessToken(Arg.Any<TokenUser>());
    }

    [Fact]
    public async Task Handle_ShouldForwardCancellationToken()
    {
        // Arrange
        using var cts = new CancellationTokenSource();

        var command = new LoginCommand(
            "operator@example.com",
            "SecurePassword123!"
        );

        var user = new TokenUser(
            Guid.NewGuid(),
            command.Email,
            Array.Empty<string>(),
            Array.Empty<string>()
        );

        _identityService.AuthenticateAsync(
            command.Email,
            command.Password,
            cts.Token
        ).Returns(user);

        _tokenService.GenerateAccessToken(user)
            .Returns(new AccessToken(
                "test-token",
                DateTime.UtcNow.AddMinutes(15)));

        // Act
        await _handler.Handle(command, cts.Token);

        // Assert
        await _identityService.Received(1)
            .AuthenticateAsync(
                command.Email,
                command.Password,
                cts.Token);
    }
}
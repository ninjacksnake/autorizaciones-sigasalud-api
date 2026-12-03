using FluentValidation.TestHelper;
using SigaSaludAutorizacion.Application.Features.Authentication.Commands.Login;
using Xunit;

namespace SigaSaludAutorizacion.Application.Tests.Authentication;

public class LoginCommandValidatorTests
{
    private readonly LoginCommandValidator _validator = new();

    [Theory]
    [InlineData("")]
    [InlineData("invalid-email")]
    [InlineData(" ")]
    public void ShouldRejectInvalidEmail(string email)
    {
        var command = new LoginCommand(
            email,
            "SecurePassword123!"
        );

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void ShouldRejectEmptyPassword()
    {
        var command = new LoginCommand(
            "operator@example.com",
            ""
        );

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void ShouldRejectExcessivelyLongPassword()
    {
        var command = new LoginCommand(
            "operator@example.com",
            new string('a', 1025)
        );

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void ShouldAcceptValidRequest()
    {
        var command = new LoginCommand(
            "operator@example.com",
            "SecurePassword123!"
        );

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
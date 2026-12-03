using FluentValidation;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Commands.DeactivateAuthorization;

public sealed class DeactivateAuthorizationCommandValidator : AbstractValidator<DeactivateAuthorizationCommand>
{
    public DeactivateAuthorizationCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id es requerido.");
    }
}

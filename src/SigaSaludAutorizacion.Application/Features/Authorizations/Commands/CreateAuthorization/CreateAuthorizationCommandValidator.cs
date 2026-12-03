using FluentValidation;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.Common;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Commands.CreateAuthorization;

public sealed class CreateAuthorizationCommandValidator : AbstractValidator<CreateAuthorizationCommand>
{
    public CreateAuthorizationCommandValidator()
    {
        RuleFor(x => x.AffiliateId)
            .NotEmpty()
            .WithMessage("AffiliateId es requerido.");

        RuleFor(x => x.ProviderId)
            .NotEmpty()
            .WithMessage("ProviderId es requerido.");

        RuleFor(x => x.Details)
            .NotNull()
            .WithMessage("Debe especificar al menos un servicio.")
            .NotEmpty()
            .WithMessage("Toda autorización debe contener al menos un servicio asociado.");

        RuleForEach(x => x.Details)
            .SetValidator(new AuthorizationDetailItemValidator());

        RuleFor(x => x.IdempotencyKey)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.IdempotencyKey));
    }
}

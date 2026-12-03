using FluentValidation;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.Common;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Commands.UpdateAuthorization;

public sealed class UpdateAuthorizationCommandValidator : AbstractValidator<UpdateAuthorizationCommand>
{
    public UpdateAuthorizationCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id es requerido.");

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

        RuleFor(x => x.RowVersion)
            .Must(BeValidBase64)
            .When(x => !string.IsNullOrWhiteSpace(x.RowVersion))
            .WithMessage("RowVersion debe ser una cadena Base64 válida.");
    }

    private static bool BeValidBase64(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return true;

        Span<byte> buffer = stackalloc byte[value.Length];
        return Convert.TryFromBase64String(value, buffer, out _);
    }
}

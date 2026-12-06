using FluentValidation;

namespace SigaSaludAutorizacion.Application.Features.Affiliates.Commands.CreateAffiliate;

public sealed class CreateAffiliateCommandValidator : AbstractValidator<CreateAffiliateCommand>
{
    public CreateAffiliateCommandValidator()
    {
        RuleFor(x => x.ContractingPartyId)
            .NotEmpty()
            .WithMessage("ContractingPartyId es requerido.");

        RuleFor(x => x.BrokerId)
            .NotEmpty()
            .WithMessage("BrokerId es requerido.");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("FirstName es requerido.")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("LastName es requerido.")
            .MaximumLength(100);

        RuleFor(x => x.IdentificationNumber)
            .NotEmpty()
            .WithMessage("IdentificationNumber es requerido.")
            .MaximumLength(30);
    }
}

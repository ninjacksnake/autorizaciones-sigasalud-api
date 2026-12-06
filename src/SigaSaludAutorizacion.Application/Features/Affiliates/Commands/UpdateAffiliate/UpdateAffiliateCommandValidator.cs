using FluentValidation;

namespace SigaSaludAutorizacion.Application.Features.Affiliates.Commands.UpdateAffiliate;

public sealed class UpdateAffiliateCommandValidator : AbstractValidator<UpdateAffiliateCommand>
{
    public UpdateAffiliateCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id es requerido.");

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

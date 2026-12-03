using FluentValidation;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizationById;

public sealed class GetAuthorizationByIdQueryValidator : AbstractValidator<GetAuthorizationByIdQuery>
{
    public GetAuthorizationByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id es requerido.");
    }
}

using FluentValidation;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizations;

public sealed class GetAuthorizationsQueryValidator : AbstractValidator<GetAuthorizationsQuery>
{
    public GetAuthorizationsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page debe ser mayor o igual a 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("PageSize debe estar entre 1 y 100.");

        RuleFor(x => x)
            .Must(x => !x.FromDateUtc.HasValue || !x.ToDateUtc.HasValue || x.FromDateUtc <= x.ToDateUtc)
            .WithMessage("FromDateUtc debe ser menor o igual a ToDateUtc.");

        RuleFor(x => x.Search)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.Search));
    }
}

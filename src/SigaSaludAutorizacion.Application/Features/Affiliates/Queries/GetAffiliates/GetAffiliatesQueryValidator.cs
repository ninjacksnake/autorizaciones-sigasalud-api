using FluentValidation;

namespace SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliates;

public sealed class GetAffiliatesQueryValidator : AbstractValidator<GetAffiliatesQuery>
{
    public GetAffiliatesQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page debe ser mayor o igual a 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("PageSize debe estar entre 1 y 100.");

        RuleFor(x => x.Search)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.Search));
    }
}

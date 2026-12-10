using BuildingBlocks.Application.Lecture;
using FluentValidation;

namespace Scolarite.Application.Eleves.Queries.RechercherEleves;

internal sealed class RechercherElevesValidator : AbstractValidator<RechercherElevesQuery>
{
    public RechercherElevesValidator()
    {
        RuleFor(q => q.Pagination).NotNull().SetValidator(new PaginationValidator());
        RuleFor(q => q.Recherche).MaximumLength(100);
    }
}

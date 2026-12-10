using BuildingBlocks.Application.Lecture;
using FluentValidation;

namespace Identite.Application.Comptes.Queries.ListerUtilisateursEcole;

internal sealed class ListerUtilisateursEcoleValidator : AbstractValidator<ListerUtilisateursEcoleQuery>
{
    public ListerUtilisateursEcoleValidator()
    {
        RuleFor(q => q.Pagination).NotNull().SetValidator(new PaginationValidator());
        RuleFor(q => q.Recherche).MaximumLength(100);
    }
}

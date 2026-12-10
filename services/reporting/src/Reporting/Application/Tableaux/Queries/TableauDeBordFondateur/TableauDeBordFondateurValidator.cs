using FluentValidation;

namespace Reporting.Application.Tableaux.Queries.TableauDeBordFondateur;

internal sealed class TableauDeBordFondateurValidator : AbstractValidator<TableauDeBordFondateurQuery>
{
    public TableauDeBordFondateurValidator()
    {
        RuleFor(c => c.EcoleIds).Must(e => e is null || e.Count <= 50).WithMessage("Au plus 50 écoles.");
    }
}

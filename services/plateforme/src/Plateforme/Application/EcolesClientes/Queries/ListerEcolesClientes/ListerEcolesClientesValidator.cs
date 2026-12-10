using BuildingBlocks.Application.Lecture;
using FluentValidation;

namespace Plateforme.Application.EcolesClientes.Queries.ListerEcolesClientes;

internal sealed class ListerEcolesClientesValidator : AbstractValidator<ListerEcolesClientesQuery>
{
    public ListerEcolesClientesValidator()
    {
        RuleFor(q => q.Pagination).NotNull().SetValidator(new PaginationValidator());
        RuleFor(q => q.Recherche).MaximumLength(100);
    }
}

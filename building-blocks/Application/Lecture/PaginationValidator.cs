using FluentValidation;

namespace BuildingBlocks.Application.Lecture;

public sealed class PaginationValidator : AbstractValidator<Pagination>
{
    public PaginationValidator()
    {
        RuleFor(p => p.Page).GreaterThanOrEqualTo(1);
        RuleFor(p => p.Taille).InclusiveBetween(1, Pagination.TailleMaximale);
    }
}

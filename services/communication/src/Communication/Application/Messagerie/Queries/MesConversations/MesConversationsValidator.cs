using BuildingBlocks.Application.Lecture;
using FluentValidation;

namespace Communication.Application.Messagerie.Queries.MesConversations;

internal sealed class MesConversationsValidator : AbstractValidator<MesConversationsQuery>
{
    public MesConversationsValidator()
    {
        RuleFor(q => q.Pagination).NotNull().SetValidator(new PaginationValidator());
    }
}

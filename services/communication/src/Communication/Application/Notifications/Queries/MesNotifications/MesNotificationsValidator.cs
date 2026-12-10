using BuildingBlocks.Application.Lecture;
using FluentValidation;

namespace Communication.Application.Notifications.Queries.MesNotifications;

internal sealed class MesNotificationsValidator : AbstractValidator<MesNotificationsQuery>
{
    public MesNotificationsValidator()
    {
        RuleFor(q => q.Pagination).NotNull().SetValidator(new PaginationValidator());
    }
}

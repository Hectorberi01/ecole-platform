using FluentValidation;

namespace Scolarite.Application.Mobilite.Commands.RefuserTransfert;

internal sealed class RefuserTransfertValidator : AbstractValidator<RefuserTransfertCommand>
{
    public RefuserTransfertValidator() => RuleFor(c => c.Motif).NotEmpty().MaximumLength(400);
}

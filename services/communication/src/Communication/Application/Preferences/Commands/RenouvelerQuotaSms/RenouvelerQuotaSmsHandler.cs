using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;

namespace Communication.Application.Preferences.Commands.RenouvelerQuotaSms;

internal sealed class RenouvelerQuotaSmsHandler(IQuotaSmsRepository quotas) : ICommandHandler<RenouvelerQuotaSmsCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(RenouvelerQuotaSmsCommand request, CancellationToken cancellationToken) =>
        await quotas.DeLEcoleAsync(cancellationToken) is { } quota && quota.Renouveler(request.Jour);
}

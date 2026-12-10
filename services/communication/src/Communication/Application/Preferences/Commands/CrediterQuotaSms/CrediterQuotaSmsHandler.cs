using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;
using Communication.Domain.Quotas;

namespace Communication.Application.Preferences.Commands.CrediterQuotaSms;

internal sealed class CrediterQuotaSmsHandler(IQuotaSmsRepository quotas, IUtilisateurCourant courant) : ICommandHandler<CrediterQuotaSmsCommand, Result>
{
    public async Task<Result> Handle(CrediterQuotaSmsCommand request, CancellationToken cancellationToken)
    {
        if (request.Segments == 0)
        {
            return Result.Success();
        }

        var quota = await quotas.DeLEcoleAsync(cancellationToken);
        if (quota is null)
        {
            quota = QuotaSms.Ouvrir(new EcoleId(courant.RequireEcoleId()));
            quotas.Add(quota);
        }

        return quota.Crediter(request.Segments);
    }
}

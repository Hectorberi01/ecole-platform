using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;
using Communication.Domain.Quotas;

namespace Communication.Application.Preferences.Commands.DefinirQuotaInclus;

internal sealed class DefinirQuotaInclusHandler(IQuotaSmsRepository quotas, IUtilisateurCourant courant) : ICommandHandler<DefinirQuotaInclusCommand, Result>
{
    public async Task<Result> Handle(DefinirQuotaInclusCommand request, CancellationToken cancellationToken)
    {
        var quota = await quotas.DeLEcoleAsync(cancellationToken);
        if (quota is null)
        {
            quota = QuotaSms.Ouvrir(new EcoleId(courant.RequireEcoleId()));
            quotas.Add(quota);
        }

        return quota.DefinirInclus(request.QuotaMensuel, request.Jour);
    }
}

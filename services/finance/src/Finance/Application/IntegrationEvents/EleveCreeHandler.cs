using BuildingBlocks.Application.Abstractions;
using Finance.Application.Abstractions;
using Finance.Domain.Facturation;
using Scolarite.Contracts.V1;

namespace Finance.Application.IntegrationEvents;

/// <summary>Ouvre le compte financier de l'élève créé par Scolarite, pour la même école.</summary>
internal sealed class EleveCreeHandler(ICompteEleveRepository comptes, TimeProvider timeProvider) : IIntegrationEventHandler<EleveCree>
{
    public async Task HandleAsync(EleveCree data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        if (await comptes.ExistsForEleveAsync(data.EleveId, cancellationToken))
        {
            return;
        }

        comptes.Add(CompteEleve.Ouvrir(context.TenantId, data.EleveId, data.Matricule, timeProvider.GetUtcNow(), $"{data.Prenoms} {data.Nom}".Trim()));
    }
}

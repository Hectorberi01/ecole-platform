using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Eleves.Commands.ImporterEleves;

namespace Scolarite.Application.Eleves.Queries.ObtenirRapportImport;

internal sealed class ObtenirRapportImportHandler(IStockageFichiers stockage, IUtilisateurCourant courant) : IQueryHandler<ObtenirRapportImportQuery, Result<RapportImport>>
{
    public async Task<Result<RapportImport>> Handle(ObtenirRapportImportQuery request, CancellationToken cancellationToken)
    {
        var rapport = await RapportsImport.LireAsync(stockage, courant.RequireEcoleId(), request.ImportId, cancellationToken);
        return rapport is null ? ScolariteErrors.ImportIntrouvable : rapport;
    }
}

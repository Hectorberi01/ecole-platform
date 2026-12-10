using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Facturation.Queries.ObtenirSoldeEleve;

/// <summary>Le parent ne voit que ses enfants : contrôle par l'Api avec la fiche Scolarite (voir docs).</summary>
internal sealed class ObtenirSoldeEleveHandler(ILecteurFinance lecteur) : IQueryHandler<ObtenirSoldeEleveQuery, Result<SoldeEleveDto>>
{
    public async Task<Result<SoldeEleveDto>> Handle(ObtenirSoldeEleveQuery request, CancellationToken cancellationToken) =>
        await lecteur.SoldeEleveAsync(request.EleveId, cancellationToken) is { } solde ? solde : FinanceErrors.EcheancierIntrouvable;
}

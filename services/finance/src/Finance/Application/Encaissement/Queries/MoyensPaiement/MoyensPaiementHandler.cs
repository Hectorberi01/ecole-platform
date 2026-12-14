using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Application.Echanges;
using Finance.Domain.Encaissement;

namespace Finance.Application.Encaissement.Queries.MoyensPaiement;

internal sealed class MoyensPaiementHandler(IMoyenPaiementRepository moyens, IUtilisateurCourant courant) : IQueryHandler<MoyensPaiementQuery, Result<IReadOnlyList<MoyenPaiementDto>>>
{
    public async Task<Result<IReadOnlyList<MoyenPaiementDto>>> Handle(MoyensPaiementQuery request, CancellationToken cancellationToken)
    {
        var regles = await moyens.DeLEcoleAsync(cancellationToken);
        var ecole = new EcoleId(courant.RequireEcoleId());
        IReadOnlyList<MoyenPaiementDto> liste = Enum.GetValues<Operateur>()
            .Select(o => regles.SingleOrDefault(m => m.Operateur == o) ?? MoyenPaiement.ParDefaut(ecole, o))
            .Select(m => new MoyenPaiementDto(m.Operateur.VersDto(), m.OuvertParents, m.OuvertCaisse, m.TauxFrais, m.FraisAuParent))
            .ToList();
        return Result.Success(liste);
    }
}

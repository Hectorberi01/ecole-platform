using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;

namespace Scolarite.Application.Mobilite.Queries.ListerEcolesAccueil;

internal sealed class ListerEcolesAccueilHandler(IAnnuaireEcoles annuaire, IUtilisateurCourant courant) : IQueryHandler<ListerEcolesAccueilQuery, Result<IReadOnlyList<EcoleAccueilDto>>>
{
    public async Task<Result<IReadOnlyList<EcoleAccueilDto>>> Handle(ListerEcolesAccueilQuery request, CancellationToken cancellationToken)
    {
        var ecole = courant.RequireEcoleId();
        var toutes = await annuaire.ToutesAsync(cancellationToken);
        var groupe = toutes.FirstOrDefault(e => e.Id == ecole)?.Groupe;
        IReadOnlyList<EcoleAccueilDto> liste = toutes
            .Where(e => e.Id != ecole)
            .Select(e => new EcoleAccueilDto(e.Id, e.Nom, groupe is not null && e.Groupe == groupe))
            .ToList();
        return Result.Success(liste);
    }
}

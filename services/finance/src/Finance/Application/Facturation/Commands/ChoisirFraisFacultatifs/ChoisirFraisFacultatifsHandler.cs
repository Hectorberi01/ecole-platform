using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Application.Echanges;
using Finance.Domain.Facturation;
using Finance.Domain.Tarification;

namespace Finance.Application.Facturation.Commands.ChoisirFraisFacultatifs;

internal sealed class ChoisirFraisFacultatifsHandler(IEcheancierRepository echeanciers, IGrilleTarifaireRepository grilles, IContexteScolaire contexte, TimeProvider temps)
    : ICommandHandler<ChoisirFraisFacultatifsCommand, Result>
{
    public async Task<Result> Handle(ChoisirFraisFacultatifsCommand request, CancellationToken cancellationToken)
    {
        var echeancier = await echeanciers.GetAsync(new EcheancierId(request.EcheancierId), cancellationToken);
        if (echeancier is null)
        {
            return Result.Failure(FinanceErrors.EcheancierIntrouvable);
        }

        if (await contexte.PourAsync(echeancier.Eleve, request.ClasseId, cancellationToken) is not { } eleve)
        {
            return Result.Failure(FinanceErrors.ContexteInconnu);
        }

        var grille = await grilles.PublieePourAsync(echeancier.AnneeScolaire, eleve.Niveau, cancellationToken);
        if (grille is null)
        {
            return Result.Failure(FinanceErrors.GrilleNonPubliee);
        }

        var types = request.Types.Select(t => t.VersDomaine()).ToHashSet();
        var facultatifs = grille.Frais.Where(f => !f.Obligatoire).Select(f => f.Type).ToHashSet();
        var choisis = CalculateurReductions.Calculer(grille, eleve.Situation with { FraisFacultatifsChoisis = types })
            .Where(f => facultatifs.Contains(f.Type))
            .ToList();
        if (types.Any(t => !facultatifs.Contains(t)))
        {
            return Result.Failure(FacturationErrors.FraisFacultatifInvalide);
        }

        return echeancier.ChangerFraisFacultatifs(facultatifs, choisis, await contexte.DatesTranchesAsync(echeancier.AnneeScolaire, cancellationToken), temps);
    }
}

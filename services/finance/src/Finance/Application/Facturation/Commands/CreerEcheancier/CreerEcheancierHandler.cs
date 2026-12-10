using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Domain.Facturation;
using Finance.Domain.Tarification;

namespace Finance.Application.Facturation.Commands.CreerEcheancier;

internal sealed class CreerEcheancierHandler(
    IEcheancierRepository echeanciers,
    IGrilleTarifaireRepository grilles,
    IContexteScolaire contexte,
    IUtilisateurCourant courant,
    TimeProvider temps) : ICommandHandler<CreerEcheancierCommand, Result>
{
    public async Task<Result> Handle(CreerEcheancierCommand request, CancellationToken cancellationToken)
    {
        if (await echeanciers.DeLInscriptionAsync(request.InscriptionId, cancellationToken) is not null)
        {
            return Result.Success();
        }

        if (await contexte.PourAsync(request.EleveId, request.ClasseId, cancellationToken) is not { } eleve)
        {
            return Result.Failure(FinanceErrors.ContexteInconnu);
        }

        var grille = await grilles.PublieePourAsync(request.AnneeScolaireId, eleve.Niveau, cancellationToken);
        if (grille is null)
        {
            return Result.Failure(FinanceErrors.GrilleNonPubliee);
        }

        var echeancier = Echeancier.Generer(
            new EcoleId(courant.RequireEcoleId()),
            request.EleveId,
            request.AnneeScolaireId,
            request.InscriptionId,
            CalculateurReductions.Calculer(grille, eleve.Situation),
            await contexte.DatesTranchesAsync(request.AnneeScolaireId, cancellationToken),
            temps);
        if (echeancier.IsFailure)
        {
            return Result.Failure(echeancier.Error);
        }

        echeanciers.Add(echeancier.Value);
        return Result.Success();
    }
}

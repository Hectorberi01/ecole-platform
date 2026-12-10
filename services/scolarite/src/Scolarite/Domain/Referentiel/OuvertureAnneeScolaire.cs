using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Referentiel;

/// <summary>Service de domaine : une seule année scolaire ouverte à la fois par école.</summary>
public static class OuvertureAnneeScolaire
{
    public static Result Ouvrir(AnneeScolaire annee, IReadOnlyCollection<AnneeScolaire> anneesDeLEcole, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(annee);
        ArgumentNullException.ThrowIfNull(anneesDeLEcole);
        if (anneesDeLEcole.Any(a => a.TenantId != annee.TenantId))
        {
            throw new ArgumentException("Les années comparées doivent appartenir à la même école.", nameof(anneesDeLEcole));
        }

        if (anneesDeLEcole.Any(a => a.Id != annee.Id && a.EstOuverte))
        {
            return Result.Failure(AnneeScolaireErrors.UneAutreAnneeEstOuverte);
        }

        return annee.Ouvrir(temps);
    }
}

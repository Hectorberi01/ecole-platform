using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.Support;

/// <summary>Plage horaire de l'accès d'assistance : 15 minutes à 24 heures.</summary>
public sealed class FenetreAcces : ValueObject
{
    public static readonly TimeSpan DureeMinimale = TimeSpan.FromMinutes(15);
    public static readonly TimeSpan DureeMaximale = TimeSpan.FromHours(24);

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private FenetreAcces()
    {
    }
#pragma warning restore CS8618

    private FenetreAcces(DateTimeOffset debut, DateTimeOffset fin)
    {
        Debut = debut;
        Fin = fin;
    }

    public DateTimeOffset Debut { get; }

    public DateTimeOffset Fin { get; }

    public static Result<FenetreAcces> Depuis(DateTimeOffset debut, TimeSpan duree) =>
        duree >= DureeMinimale && duree <= DureeMaximale ? new FenetreAcces(debut, debut + duree) : SupportErrors.FenetreInvalide;

    public bool Contient(DateTimeOffset instant) => instant >= Debut && instant < Fin;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Debut;
        yield return Fin;
    }
}

using BuildingBlocks.Domain;

namespace Administratif.Domain.Examens;

/// <summary>Résultat officiel d'un candidat, saisi après publication des résultats nationaux.</summary>
public sealed class Resultat : Entity<ResultatId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Resultat()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Resultat(ResultatId id, decimal moyenne, Mention? mention, DateTimeOffset enregistreLe)
        : base(id)
    {
        Moyenne = moyenne;
        Mention = mention;
        EnregistreLe = enregistreLe;
    }

    public decimal Moyenne { get; private set; }

    public Mention? Mention { get; private set; }

    public bool Admis => Moyenne >= 10;

    public DateTimeOffset EnregistreLe { get; private set; }

    internal static Resultat Creer(decimal moyenne, DateTimeOffset enregistreLe) => new(ResultatId.Nouveau(), moyenne, Mention.Pour(moyenne), enregistreLe);
}

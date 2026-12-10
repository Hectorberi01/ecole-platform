using BuildingBlocks.Domain;

namespace Finance.Domain.GrandLivre;

public sealed class LigneEcriture : Entity<LigneEcritureId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private LigneEcriture()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private LigneEcriture(LigneEcritureId id, CompteComptable compte, SensEcriture sens, Money montant)
        : base(id)
    {
        Compte = compte;
        Sens = sens;
        Montant = montant;
    }

    public CompteComptable Compte { get; private set; }

    public SensEcriture Sens { get; private set; }

    public Money Montant { get; private set; }

    internal static LigneEcriture Creer(CompteComptable compte, SensEcriture sens, Money montant) => new(LigneEcritureId.Nouveau(), compte, sens, montant);
}

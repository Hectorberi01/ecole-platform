using BuildingBlocks.Domain;

namespace Plateforme.Domain.CreditsSms;

/// <summary>Achat de crédits ; prix nul pour le quota inclus dans l'abonnement.</summary>
public sealed class AchatPack : Entity<AchatPackId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private AchatPack()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private AchatPack(AchatPackId id, int credits, Money prix, DateTimeOffset acheteLe)
        : base(id)
    {
        Credits = credits;
        Prix = prix;
        AcheteLe = acheteLe;
    }

    public int Credits { get; private set; }

    public Money Prix { get; private set; }

    public DateTimeOffset AcheteLe { get; private set; }

    internal static AchatPack Creer(int credits, Money prix, DateTimeOffset acheteLe) => new(AchatPackId.Nouveau(), credits, prix, acheteLe);
}

using BuildingBlocks.Domain;

namespace Finance.Domain.Tarification;

/// <summary>Réduction en pourcentage sur certains frais ; pour la fratrie, à partir du rang RangMinimal (2 = deuxième enfant).</summary>
public sealed class RegleReduction : Entity<RegleReductionId>
{
    private readonly List<TypeFrais> _fraisConcernes;

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private RegleReduction()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private RegleReduction(RegleReductionId id, TypeReduction type, Pourcentage taux, List<TypeFrais> fraisConcernes, int rangMinimal)
        : base(id)
    {
        Type = type;
        Taux = taux;
        _fraisConcernes = fraisConcernes;
        RangMinimal = rangMinimal;
    }

    public TypeReduction Type { get; private set; }

    public Pourcentage Taux { get; private set; }

    public IReadOnlyCollection<TypeFrais> FraisConcernes => _fraisConcernes.AsReadOnly();

    public int RangMinimal { get; private set; }

    public bool Concerne(TypeFrais frais) => _fraisConcernes.Contains(frais);

    internal static RegleReduction Creer(TypeReduction type, Pourcentage taux, List<TypeFrais> fraisConcernes, int rangMinimal) =>
        new(RegleReductionId.Nouveau(), type, taux, fraisConcernes, rangMinimal);
}

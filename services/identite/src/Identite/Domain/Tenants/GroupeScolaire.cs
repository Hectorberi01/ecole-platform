using BuildingBlocks.Domain;

namespace Identite.Domain.Tenants;

/// <summary>Ensemble d'écoles d'un même fondateur (niveau plateforme, PAS un tenant).</summary>
public sealed class GroupeScolaire : AggregateRoot<GroupeScolaireId>
{
    private GroupeScolaire(GroupeScolaireId id, NomEcole nom, DateTimeOffset creeLe)
        : base(id)
    {
        Nom = nom;
        CreeLe = creeLe;
    }

    public NomEcole Nom { get; private set; }

    public DateTimeOffset CreeLe { get; private set; }

    public static GroupeScolaire Creer(NomEcole nom, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(nom);
        ArgumentNullException.ThrowIfNull(temps);
        return new GroupeScolaire(GroupeScolaireId.Nouveau(), nom, temps.GetUtcNow());
    }

    public void Renommer(NomEcole nom)
    {
        ArgumentNullException.ThrowIfNull(nom);
        Nom = nom;
    }
}

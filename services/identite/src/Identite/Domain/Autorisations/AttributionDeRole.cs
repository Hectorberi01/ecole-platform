using BuildingBlocks.Domain;

namespace Identite.Domain.Autorisations;

/// <summary>Rôle d'un utilisateur sur une portée. Retiré, il reste dans l'historique.</summary>
public sealed class AttributionDeRole : Entity<AttributionDeRoleId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private AttributionDeRole()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private AttributionDeRole(AttributionDeRoleId id, Role role, Portee portee, DateTimeOffset attribueLe)
        : base(id)
    {
        Role = role;
        Portee = portee;
        AttribueLe = attribueLe;
        Etat = EtatAttribution.Active;
    }

    public Role Role { get; private set; }

    public Portee Portee { get; private set; }

    public EtatAttribution Etat { get; private set; }

    public DateTimeOffset AttribueLe { get; private set; }

    public DateTimeOffset? RetireLe { get; private set; }

    public bool EstEnVigueur => Etat != EtatAttribution.Retiree;

    internal static AttributionDeRole Creer(Role role, Portee portee, DateTimeOffset attribueLe) => new(AttributionDeRoleId.Nouveau(), role, portee, attribueLe);

    internal void Retirer(DateTimeOffset retireLe)
    {
        Etat = EtatAttribution.Retiree;
        RetireLe = retireLe;
    }

    internal void PasserEnLectureSeule() => Etat = EtatAttribution.LectureSeule;

    internal void Reactiver() => Etat = EtatAttribution.Active;
}

namespace Reporting.Infrastructure.Persistence.Projections;

/// <summary>École et son groupe scolaire (identite.ecole.v1), toutes écoles.</summary>
internal sealed class EcoleDuGroupe(Guid ecole, Guid? groupe)
{
    public Guid Ecole { get; private set; } = ecole;

    public Guid? Groupe { get; private set; } = groupe;
}

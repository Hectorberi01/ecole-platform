namespace Reporting.Infrastructure.Reconstructions;

/// <summary>Demande de reconstruction (table technique hors RLS). Battement : preuve de vie du travailleur pendant EnCours.</summary>
internal sealed class Reconstruction
{
    public Guid Id { get; init; }

    public Guid? EcoleId { get; init; }

    public string Statut { get; set; } = StatutReconstruction.Demandee;

    public DateTimeOffset DemandeeLe { get; init; }

    public DateTimeOffset? DebutLe { get; set; }

    public DateTimeOffset? Battement { get; set; }

    public DateTimeOffset? FinLe { get; set; }

    public int Lus { get; set; }

    public int Traites { get; set; }

    public int Echecs { get; set; }

    public string? Erreur { get; set; }
}

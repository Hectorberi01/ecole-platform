namespace Communication.Infrastructure.Persistence.Annuaire;

/// <summary>Élève de l'école (tenant_id caché, RLS) : nom affiché et classe en cours (scolarite.eleve.v1, scolarite.inscription.v1).</summary>
internal sealed class EleveConnu(Guid id)
{
    public Guid Id { get; private set; } = id;

    public string? Nom { get; set; }

    public string? Prenoms { get; set; }

    public Guid? Classe { get; set; }
}

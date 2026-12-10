namespace Administratif.Infrastructure.Persistence.Projections;

/// <summary>Élève de l'école : champs imprimés sur les documents (scolarite.eleve.v1, scolarite.inscription.v1).</summary>
internal sealed class EleveConnu(Guid id)
{
    public Guid Id { get; private set; } = id;

    public string? Matricule { get; set; }

    public string? Nom { get; set; }

    public string? Prenoms { get; set; }

    public Guid? Classe { get; set; }
}

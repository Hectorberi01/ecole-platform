namespace VieScolaire.Infrastructure.Persistence.Referentiel;

/// <summary>Classe en cours d'un élève (liste d'appel).</summary>
internal sealed class EleveConnu(Guid id, Guid classe)
{
    public Guid Id { get; private set; } = id;

    public Guid Classe { get; set; } = classe;
}

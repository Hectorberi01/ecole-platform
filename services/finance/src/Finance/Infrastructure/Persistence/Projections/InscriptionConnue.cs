namespace Finance.Infrastructure.Persistence.Projections;

/// <summary>Classe en cours d'une inscription validée.</summary>
internal sealed class InscriptionConnue(Guid id, Guid eleve, Guid classe)
{
    public Guid Id { get; private set; } = id;

    public Guid Eleve { get; private set; } = eleve;

    public Guid Classe { get; set; } = classe;
}

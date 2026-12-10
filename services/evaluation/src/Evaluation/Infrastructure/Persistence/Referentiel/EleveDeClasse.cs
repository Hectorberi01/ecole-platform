namespace Evaluation.Infrastructure.Persistence.Referentiel;

internal sealed class EleveDeClasse(Guid classe, Guid eleve)
{
    public Guid Classe { get; private set; } = classe;

    public Guid Eleve { get; private set; } = eleve;
}

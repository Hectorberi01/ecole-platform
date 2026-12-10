namespace Evaluation.Infrastructure.Persistence.Referentiel;

internal sealed class ClasseConnue(Guid id, Guid annee, string niveau, string? serie)
{
    public Guid Id { get; private set; } = id;

    public Guid Annee { get; private set; } = annee;

    public string Niveau { get; private set; } = niveau;

    public string? Serie { get; private set; } = serie;
}

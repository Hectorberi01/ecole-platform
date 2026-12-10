namespace Administratif.Infrastructure.Persistence.Projections;

internal sealed class ClasseConnue(Guid id, string nom)
{
    public Guid Id { get; private set; } = id;

    public string Nom { get; private set; } = nom;
}

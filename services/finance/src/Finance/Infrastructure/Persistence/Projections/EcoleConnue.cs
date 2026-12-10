namespace Finance.Infrastructure.Persistence.Projections;

/// <summary>Nom des écoles (vérification publique des reçus), toutes écoles.</summary>
internal sealed class EcoleConnue(Guid id, string nom)
{
    public Guid Id { get; private set; } = id;

    public string Nom { get; set; } = nom;
}

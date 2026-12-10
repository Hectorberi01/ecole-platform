namespace Finance.Infrastructure.Persistence.Projections;

/// <summary>Classe connue de Scolarité (niveau pour la grille tarifaire, nom pour les impayés).</summary>
internal sealed class ClasseConnue(Guid id, Guid annee, string niveau, string nom)
{
    public Guid Id { get; private set; } = id;

    public Guid Annee { get; private set; } = annee;

    public string Niveau { get; private set; } = niveau;

    public string Nom { get; private set; } = nom;
}

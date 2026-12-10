using BuildingBlocks.Domain;

namespace Administratif.Domain.Archives;

/// <summary>Pièce du parcours de l'élève : référence vers l'objet d'origine (bulletin, document...) et clé du fichier figé.</summary>
public sealed class ElementArchive : Entity<ElementArchiveId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private ElementArchive()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private ElementArchive(ElementArchiveId id, NatureElement nature, Guid reference, string libelle, DateOnly date, string? fichier)
        : base(id)
    {
        Nature = nature;
        Reference = reference;
        Libelle = libelle;
        Date = date;
        Fichier = fichier;
    }

    public NatureElement Nature { get; private set; }

    public Guid Reference { get; private set; }

    public string Libelle { get; private set; }

    public DateOnly Date { get; private set; }

    public string? Fichier { get; private set; }

    internal static ElementArchive Creer(NatureElement nature, Guid reference, string libelle, DateOnly date, string? fichier) =>
        new(ElementArchiveId.Nouveau(), nature, reference, libelle.Trim(), date, fichier);
}

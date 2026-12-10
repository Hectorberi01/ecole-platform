using BuildingBlocks.Domain;

namespace Scolarite.Domain.Eleves;

/// <summary>Pièce jointe du dossier (acte de naissance, ancien bulletin...) : libellé et clé du fichier stocké.</summary>
public sealed class PieceDossier : Entity<PieceDossierId>
{
    public const int LongueurMaximaleLibelle = 100;

    private PieceDossier(PieceDossierId id, string libelle, string fichier, DateTimeOffset ajouteeLe)
        : base(id)
    {
        Libelle = libelle;
        Fichier = fichier;
        AjouteeLe = ajouteeLe;
    }

    public string Libelle { get; private set; }

    public string Fichier { get; private set; }

    public DateTimeOffset AjouteeLe { get; private set; }

    internal static PieceDossier Creer(string libelle, string fichier, DateTimeOffset ajouteeLe) =>
        new(PieceDossierId.Nouveau(), libelle.Trim(), fichier.Trim(), ajouteeLe);
}

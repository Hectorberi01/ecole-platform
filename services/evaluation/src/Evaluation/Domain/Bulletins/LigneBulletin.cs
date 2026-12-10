using BuildingBlocks.Domain;
using Evaluation.Domain.Calcul;
using Evaluation.Domain.Programme;

namespace Evaluation.Domain.Bulletins;

/// <summary>Une matière du bulletin : coefficient, moyenne de l'élève (nulle s'il n'a aucune note), rang, appréciation.</summary>
public sealed class LigneBulletin : Entity<LigneBulletinId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private LigneBulletin()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private LigneBulletin(LigneBulletinId id, CodeMatiere matiere, string libelle, Coefficient coefficient, Moyenne? moyenne, Rang? rang)
        : base(id)
    {
        Matiere = matiere;
        Libelle = libelle;
        Coefficient = coefficient;
        Moyenne = moyenne;
        Rang = rang;
    }

    public CodeMatiere Matiere { get; private set; }

    public string Libelle { get; private set; }

    public Coefficient Coefficient { get; private set; }

    public Moyenne? Moyenne { get; private set; }

    public Rang? Rang { get; private set; }

    public Appreciation? Appreciation { get; private set; }

    internal static LigneBulletin Creer(LigneCalculee ligne) =>
        new(LigneBulletinId.Nouveau(), ligne.Matiere, ligne.Libelle, ligne.Coefficient, ligne.Moyenne, ligne.Rang);

    internal void Apprecier(Appreciation appreciation) => Appreciation = appreciation;
}

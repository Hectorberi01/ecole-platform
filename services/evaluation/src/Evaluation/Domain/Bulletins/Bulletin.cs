using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Evaluation.Domain.Calcul;

namespace Evaluation.Domain.Bulletins;

/// <summary>Bulletin d'un élève pour une période (EV-04) : généré, apprécié, validé (verrouillé), puis publié aux parents en PDF.</summary>
public sealed class Bulletin : AggregateRoot<BulletinId>, ITenantOwned
{
    private readonly List<LigneBulletin> _lignes = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Bulletin()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Bulletin(BulletinId id, Guid tenantId, Guid eleve, Guid classe, Guid periode, Moyenne? moyenneGenerale, Rang? rang)
        : base(id)
    {
        TenantId = tenantId;
        Eleve = eleve;
        Classe = classe;
        Periode = periode;
        MoyenneGenerale = moyenneGenerale;
        Rang = rang;
        Statut = StatutBulletin.Brouillon;
    }

    public Guid TenantId { get; private set; }

    public Guid Eleve { get; private set; }

    public Guid Classe { get; private set; }

    public Guid Periode { get; private set; }

    public Moyenne? MoyenneGenerale { get; private set; }

    public Rang? Rang { get; private set; }

    public Appreciation? AppreciationGenerale { get; private set; }

    public StatutBulletin Statut { get; private set; }

    public Guid? ValidePar { get; private set; }

    /// <summary>Clé du PDF dans le stockage de fichiers.</summary>
    public string? Pdf { get; private set; }

    public IReadOnlyCollection<LigneBulletin> Lignes => _lignes.AsReadOnly();

    /// <summary>Lignes calculées par CalculateurMoyennes ; régénérer = créer un nouveau brouillon.</summary>
    public static Result<Bulletin> Generer(EcoleId ecole, Guid eleve, Guid classe, Guid periode, IReadOnlyCollection<LigneCalculee> lignes, Moyenne? moyenneGenerale, Rang? rang)
    {
        ArgumentNullException.ThrowIfNull(lignes);
        if (lignes.Count == 0)
        {
            return BulletinsErrors.SansLigne;
        }

        if (lignes.Select(l => l.Matiere).Distinct().Count() != lignes.Count)
        {
            return BulletinsErrors.MatiereEnDouble;
        }

        var bulletin = new Bulletin(BulletinId.Nouveau(), ecole.Value, eleve, classe, periode, moyenneGenerale, rang);
        bulletin._lignes.AddRange(lignes.Select(LigneBulletin.Creer));
        return bulletin;
    }

    public Result Apprecier(Programme.CodeMatiere matiere, Appreciation appreciation)
    {
        ArgumentNullException.ThrowIfNull(appreciation);
        if (Statut != StatutBulletin.Brouillon)
        {
            return Result.Failure(BulletinsErrors.Verrouille);
        }

        var ligne = _lignes.SingleOrDefault(l => l.Matiere == matiere);
        if (ligne is null)
        {
            return Result.Failure(BulletinsErrors.MatiereIntrouvable);
        }

        ligne.Apprecier(appreciation);
        return Result.Success();
    }

    public Result ApprecierGlobalement(Appreciation appreciation)
    {
        ArgumentNullException.ThrowIfNull(appreciation);
        if (Statut != StatutBulletin.Brouillon)
        {
            return Result.Failure(BulletinsErrors.Verrouille);
        }

        AppreciationGenerale = appreciation;
        return Result.Success();
    }

    /// <summary>Par le censeur ou le directeur : le bulletin et les notes de la période sont verrouillés.</summary>
    public Result Valider(Guid validePar, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutBulletin.Brouillon)
        {
            return Result.Failure(BulletinsErrors.TransitionInterdite(Statut, StatutBulletin.Valide));
        }

        Statut = StatutBulletin.Valide;
        ValidePar = validePar;
        Raise(new BulletinValide(Id, Eleve, Classe, Periode, validePar, temps.GetUtcNow()));
        return Result.Success();
    }

    public Result Publier(string pdf, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutBulletin.Valide)
        {
            return Result.Failure(BulletinsErrors.TransitionInterdite(Statut, StatutBulletin.Publie));
        }

        if (string.IsNullOrWhiteSpace(pdf) || pdf.Any(char.IsWhiteSpace) || pdf.Contains("..", StringComparison.Ordinal))
        {
            return Result.Failure(BulletinsErrors.PdfInvalide);
        }

        Statut = StatutBulletin.Publie;
        Pdf = pdf;
        Raise(new BulletinPublie(Id, Eleve, Classe, Periode, MoyenneGenerale, Rang, temps.GetUtcNow()));
        return Result.Success();
    }
}

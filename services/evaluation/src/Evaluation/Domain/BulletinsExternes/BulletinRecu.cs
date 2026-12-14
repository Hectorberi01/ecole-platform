using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.BulletinsExternes;

/// <summary>Bulletin d'une période passée dans une autre école : reçu avec un transfert, ou saisi d'après le bulletin papier (scan obligatoire). PrisEnCompte dans la moyenne annuelle selon l'école.</summary>
public sealed class BulletinRecu : AggregateRoot<BulletinRecuId>, ITenantOwned
{
    private readonly List<LigneBulletinRecu> _lignes = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private BulletinRecu()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private BulletinRecu(BulletinRecuId id, Guid tenantId, Guid eleve, EcoleOrigine origine, string periode, decimal? moyenneGenerale, string? scan, bool prisEnCompte)
        : base(id)
    {
        TenantId = tenantId;
        Eleve = eleve;
        Origine = origine;
        Periode = periode;
        MoyenneGenerale = moyenneGenerale;
        Scan = scan;
        PrisEnCompte = prisEnCompte;
    }

    public Guid TenantId { get; private set; }

    public Guid Eleve { get; private set; }

    public EcoleOrigine Origine { get; private set; }

    /// <summary>Libellé de la période d'origine (« Trimestre 1 2026-2027 »).</summary>
    public string Periode { get; private set; }

    public decimal? MoyenneGenerale { get; private set; }

    /// <summary>Clé du bulletin scanné, obligatoire hors plateforme.</summary>
    public string? Scan { get; private set; }

    public bool PrisEnCompte { get; private set; }

    /// <summary>Année scolaire d'origine (« 2025-2026 ») ; absente pour un bulletin reçu par transfert.</summary>
    public string? Annee { get; private set; }

    public string? Classe { get; private set; }

    public int? Rang { get; private set; }

    public int? Effectif { get; private set; }

    public string? Appreciation { get; private set; }

    public DateTimeOffset EnregistreLe { get; private set; }

    /// <summary>Compte qui a saisi le bulletin ; nul pour un transfert.</summary>
    public Guid? SaisiPar { get; private set; }

    /// <summary>Seuls les bulletins saisis à la main se retirent ; ceux reçus par transfert restent.</summary>
    public bool Saisi => !Origine.SurLaPlateforme;

    public IReadOnlyCollection<LigneBulletinRecu> Lignes => _lignes.AsReadOnly();

    public static Result<BulletinRecu> Enregistrer(
        EcoleId ecole,
        Guid eleve,
        EcoleOrigine origine,
        string periode,
        IReadOnlyCollection<(string Matiere, int? Coefficient, decimal Moyenne)> lignes,
        decimal? moyenneGenerale,
        string? scan,
        bool prisEnCompte,
        TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(origine);
        ArgumentNullException.ThrowIfNull(lignes);
        ArgumentNullException.ThrowIfNull(temps);
        if (string.IsNullOrWhiteSpace(periode))
        {
            return BulletinsExternesErrors.PeriodeObligatoire;
        }

        if (!origine.SurLaPlateforme && string.IsNullOrWhiteSpace(scan))
        {
            return BulletinsExternesErrors.SansSource;
        }

        if (lignes.Any(l => string.IsNullOrWhiteSpace(l.Matiere) || l.Moyenne is < 0 or > 20) || moyenneGenerale is < 0 or > 20)
        {
            return BulletinsExternesErrors.LigneInvalide;
        }

        var bulletin = new BulletinRecu(BulletinRecuId.Nouveau(), ecole.Value, eleve, origine, periode.Trim(), moyenneGenerale, scan, prisEnCompte) { EnregistreLe = temps.GetUtcNow() };
        bulletin._lignes.AddRange(lignes.Select(l => LigneBulletinRecu.Creer(l.Matiere, l.Coefficient, l.Moyenne)));
        bulletin.Raise(new BulletinRecuEnregistre(bulletin.Id, eleve, prisEnCompte, temps.GetUtcNow()));
        return bulletin;
    }

    /// <summary>Bulletin papier d'une école hors plateforme, recopié par le secrétariat.</summary>
    public static Result<BulletinRecu> Saisir(EcoleId ecole, Guid eleve, Saisie saisie, Guid? auteur, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(saisie);
        ArgumentNullException.ThrowIfNull(temps);
        if (string.IsNullOrWhiteSpace(saisie.Annee) || string.IsNullOrWhiteSpace(saisie.Classe))
        {
            return BulletinsExternesErrors.AnneeEtClasseObligatoires;
        }

        if (saisie.Rang.HasValue != saisie.Effectif.HasValue || saisie.Rang < 1 || saisie.Rang > saisie.Effectif)
        {
            return BulletinsExternesErrors.RangInvalide;
        }

        if (saisie.Moyenne is < 0 or > 20 || decimal.Round(saisie.Moyenne, 2) != saisie.Moyenne)
        {
            return BulletinsExternesErrors.LigneInvalide;
        }

        var origine = EcoleOrigine.Depuis(null, saisie.Ecole);
        if (origine.IsFailure)
        {
            return origine.Error;
        }

        var enregistre = Enregistrer(ecole, eleve, origine.Value, saisie.Periode, [], saisie.Moyenne, saisie.Scan, prisEnCompte: false, temps);
        if (enregistre.IsFailure)
        {
            return enregistre;
        }

        var bulletin = enregistre.Value;
        bulletin.Annee = saisie.Annee.Trim();
        bulletin.Classe = saisie.Classe.Trim();
        bulletin.Rang = saisie.Rang;
        bulletin.Effectif = saisie.Effectif;
        bulletin.Appreciation = string.IsNullOrWhiteSpace(saisie.Appreciation) ? null : saisie.Appreciation.Trim();
        bulletin.SaisiPar = auteur;
        return bulletin;
    }

    public Result Retirer() => Saisi ? Result.Success() : Result.Failure(BulletinsExternesErrors.RecuParTransfert);

    /// <summary>Contenu du bulletin papier.</summary>
    public sealed record Saisie(string Ecole, string Annee, string Periode, string Classe, decimal Moyenne, int? Rang, int? Effectif, string? Appreciation, string Scan);
}

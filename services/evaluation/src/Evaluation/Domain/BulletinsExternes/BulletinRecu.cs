using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.BulletinsExternes;

/// <summary>Bulletin d'une période passée dans une autre école (transfert), en lecture seule ; PrisEnCompte dans la moyenne annuelle selon l'école.</summary>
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

        var bulletin = new BulletinRecu(BulletinRecuId.Nouveau(), ecole.Value, eleve, origine, periode.Trim(), moyenneGenerale, scan, prisEnCompte);
        bulletin._lignes.AddRange(lignes.Select(l => LigneBulletinRecu.Creer(l.Matiere, l.Coefficient, l.Moyenne)));
        bulletin.Raise(new BulletinRecuEnregistre(bulletin.Id, eleve, prisEnCompte, temps.GetUtcNow()));
        return bulletin;
    }
}

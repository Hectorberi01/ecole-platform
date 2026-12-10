using BuildingBlocks.Domain;

namespace Finance.Domain.Facturation;

/// <summary>Compte financier d'un élève : reçoit les factures et les encaissements de l'école.</summary>
public sealed class CompteEleve : AggregateRoot<Guid>, ITenantOwned
{
    private CompteEleve(Guid id, Guid tenantId, Guid eleveId, string matricule, DateTimeOffset ouvertLe)
        : base(id)
    {
        TenantId = tenantId;
        EleveId = eleveId;
        Matricule = matricule;
        OuvertLe = ouvertLe;
        SoldeMontant = 0;
        SoldeDevise = Money.Xof;
    }

    public Guid TenantId { get; private set; }

    public Guid EleveId { get; private set; }

    public string Matricule { get; private set; }

    public DateTimeOffset OuvertLe { get; private set; }

    /// <summary>Prénoms et nom de l'élève (affichage des impayés).</summary>
    public string? NomComplet { get; private set; }

    public Money Solde => new(SoldeMontant, SoldeDevise);

    private long SoldeMontant { get; set; }

    private string SoldeDevise { get; set; }

    public static CompteEleve Ouvrir(Guid tenantId, Guid eleveId, string matricule, DateTimeOffset ouvertLe, string? nomComplet = null) =>
        new(Guid.CreateVersion7(), tenantId, eleveId, matricule, ouvertLe) { NomComplet = nomComplet };
}

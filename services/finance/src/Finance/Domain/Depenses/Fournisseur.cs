using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Depenses;

public sealed class Fournisseur : AggregateRoot<FournisseurId>, ITenantOwned
{
    private Fournisseur(FournisseurId id, Guid tenantId, string nom, string? telephone)
        : base(id)
    {
        TenantId = tenantId;
        Nom = nom;
        Telephone = telephone;
    }

    public Guid TenantId { get; private set; }

    public string Nom { get; private set; }

    public string? Telephone { get; private set; }

    public static Result<Fournisseur> Creer(EcoleId ecole, string nom, string? telephone) =>
        string.IsNullOrWhiteSpace(nom) || nom.Trim().Length > 150
            ? DepensesErrors.NomObligatoire
            : new Fournisseur(FournisseurId.Nouveau(), ecole.Value, nom.Trim(), string.IsNullOrWhiteSpace(telephone) ? null : telephone.Trim());
}

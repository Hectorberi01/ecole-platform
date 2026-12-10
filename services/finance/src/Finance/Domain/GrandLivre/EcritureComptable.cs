using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Finance.Domain.GrandLivre;

/// <summary>Écriture en partie double, équilibrée et immuable ; une erreur se corrige par contre-passation.</summary>
public sealed class EcritureComptable : AggregateRoot<EcritureComptableId>, ITenantOwned
{
    private readonly List<LigneEcriture> _lignes = [];

    private EcritureComptable(EcritureComptableId id, Guid tenantId, DateOnly date, string libelle, string reference)
        : base(id)
    {
        TenantId = tenantId;
        Date = date;
        Libelle = libelle;
        Reference = reference;
    }

    public Guid TenantId { get; private set; }

    public DateOnly Date { get; private set; }

    public string Libelle { get; private set; }

    /// <summary>Pièce d'origine : numéro de reçu, de dépense, de paie.</summary>
    public string Reference { get; private set; }

    public IReadOnlyCollection<LigneEcriture> Lignes => _lignes.AsReadOnly();

    public Money Total => _lignes.Where(l => l.Sens == SensEcriture.Debit).Aggregate(Money.Zero(_lignes[0].Montant.Currency), (t, l) => t + l.Montant);

    public static Result<EcritureComptable> Enregistrer(
        EcoleId ecole, DateOnly date, string libelle, string reference, IReadOnlyCollection<MouvementComptable> mouvements, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(mouvements);
        ArgumentNullException.ThrowIfNull(temps);
        if (string.IsNullOrWhiteSpace(libelle))
        {
            return GrandLivreErrors.LibelleObligatoire;
        }

        if (!mouvements.Any(m => m.Sens == SensEcriture.Debit) || !mouvements.Any(m => m.Sens == SensEcriture.Credit))
        {
            return GrandLivreErrors.LignesInsuffisantes;
        }

        var devise = mouvements.First().Montant.Currency;
        if (mouvements.Any(m => m.Montant.Amount <= 0 || m.Montant.Currency != devise))
        {
            return GrandLivreErrors.MontantInvalide;
        }

        long Somme(SensEcriture sens) => mouvements.Where(m => m.Sens == sens).Sum(m => m.Montant.Amount);
        if (Somme(SensEcriture.Debit) != Somme(SensEcriture.Credit))
        {
            return GrandLivreErrors.Desequilibree;
        }

        var ecriture = new EcritureComptable(EcritureComptableId.Nouveau(), ecole.Value, date, libelle.Trim(), (reference ?? string.Empty).Trim());
        ecriture._lignes.AddRange(mouvements.Select(m => LigneEcriture.Creer(m.Compte, m.Sens, m.Montant)));
        ecriture.Raise(new EcritureEnregistree(ecriture.Id, date, ecriture.Total, ecriture.Reference, temps.GetUtcNow()));
        return ecriture;
    }

    /// <summary>Nouvelle écriture aux sens inversés, qui annule celle-ci sans la modifier.</summary>
    public Result<EcritureComptable> ContrePasser(DateOnly date, TimeProvider temps)
    {
        var inverses = _lignes
            .Select(l => new MouvementComptable(l.Compte, l.Sens == SensEcriture.Debit ? SensEcriture.Credit : SensEcriture.Debit, l.Montant))
            .ToList();
        return Enregistrer(new EcoleId(TenantId), date, $"Contre-passation : {Libelle}", Reference, inverses, temps);
    }
}

using BuildingBlocks.Domain;
using Rh.Domain.Personnel;

namespace Rh.Domain.Paie;

/// <summary>Paie d'un employé pour le mois : base + primes − retenues − avances = net à payer.</summary>
public sealed class BulletinDePaie : Entity<BulletinDePaieId>
{
    private readonly List<Prime> _primes = [];
    private readonly List<Retenue> _retenues = [];
    private readonly List<Avance> _avances = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private BulletinDePaie()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private BulletinDePaie(BulletinDePaieId id, EmployeId employe, Money salaireBase)
        : base(id)
    {
        Employe = employe;
        SalaireBase = salaireBase;
    }

    public EmployeId Employe { get; private set; }

    public Money SalaireBase { get; private set; }

    public IReadOnlyCollection<Prime> Primes => _primes.AsReadOnly();

    public IReadOnlyCollection<Retenue> Retenues => _retenues.AsReadOnly();

    public IReadOnlyCollection<Avance> Avances => _avances.AsReadOnly();

    public Money Brut => _primes.Aggregate(SalaireBase, (total, p) => total + p.Montant);

    public Money TotalAvances => _avances.Aggregate(Money.Zero(SalaireBase.Currency), (total, a) => total + a.Montant);

    public Money Net => _retenues.Aggregate(Brut, (total, r) => total - r.Montant) - TotalAvances;

    internal static BulletinDePaie Creer(EmployeId employe, Money salaireBase) => new(BulletinDePaieId.Nouveau(), employe, salaireBase);

    internal void AjouterPrime(string libelle, Money montant) => _primes.Add(Prime.Creer(libelle, montant));

    internal void AjouterRetenue(string libelle, Money montant) => _retenues.Add(Retenue.Creer(libelle, montant));

    /// <summary>Retire la prime ou la retenue ; faux si l'identifiant n'est ni l'une ni l'autre.</summary>
    internal bool RetirerElement(Guid element) =>
        _primes.RemoveAll(p => p.Id.Value == element) + _retenues.RemoveAll(r => r.Id.Value == element) > 0;

    internal void AjouterAvance(Money montant, DateOnly versee) => _avances.Add(Avance.Creer(montant, versee));
}

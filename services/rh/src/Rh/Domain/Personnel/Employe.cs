using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Rh.Domain.Personnel;

/// <summary>Membre du personnel de l'école (RH-01), éventuellement lié à son compte utilisateur (Identite).</summary>
public sealed class Employe : AggregateRoot<EmployeId>, ITenantOwned
{
    private readonly List<Poste> _postes = [];

    private Employe(EmployeId id, Guid tenantId, string nom, string prenoms, Guid? utilisateur, DateOnly dateEmbauche)
        : base(id)
    {
        TenantId = tenantId;
        Nom = nom;
        Prenoms = prenoms;
        Utilisateur = utilisateur;
        DateEmbauche = dateEmbauche;
        Statut = StatutEmploye.Actif;
    }

    public Guid TenantId { get; private set; }

    public string Nom { get; private set; }

    public string Prenoms { get; private set; }

    /// <summary>UtilisateurId d'Identite : nécessaire pour saisir les notes ou faire l'appel.</summary>
    public Guid? Utilisateur { get; private set; }

    public DateOnly DateEmbauche { get; private set; }

    public DateOnly? DateSortie { get; private set; }

    public StatutEmploye Statut { get; private set; }

    public IReadOnlyCollection<Poste> Postes => _postes.AsReadOnly();

    public bool EstActif => Statut == StatutEmploye.Actif;

    public bool Occupe(TypePoste type) => _postes.Any(p => p.EstEnCours && p.Type == type);

    public static Result<Employe> Embaucher(EcoleId ecole, string nom, string prenoms, Guid? utilisateur, TypePoste poste, DateOnly dateEmbauche, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenoms) || nom.Trim().Length > 100 || prenoms.Trim().Length > 100)
        {
            return PersonnelErrors.IdentiteObligatoire;
        }

        var employe = new Employe(EmployeId.Nouveau(), ecole.Value, nom.Trim().ToUpperInvariant(), prenoms.Trim(), utilisateur, dateEmbauche);
        employe._postes.Add(Poste.Creer(poste, dateEmbauche));
        employe.Raise(new PersonnelEmbauche(employe.Id, utilisateur, poste, dateEmbauche, temps.GetUtcNow()));
        return employe;
    }

    public void LierAuCompte(Guid utilisateur) => Utilisateur = utilisateur;

    public Result<PosteId> AjouterPoste(TypePoste type, DateOnly debut)
    {
        if (!EstActif)
        {
            return PersonnelErrors.EmployeSorti;
        }

        if (Occupe(type))
        {
            return PersonnelErrors.PosteDejaOccupe;
        }

        if (debut < DateEmbauche)
        {
            return PersonnelErrors.DateIncoherente;
        }

        var poste = Poste.Creer(type, debut);
        _postes.Add(poste);
        return poste.Id;
    }

    public Result TerminerPoste(PosteId poste, DateOnly fin)
    {
        var enCours = _postes.SingleOrDefault(p => p.Id == poste && p.EstEnCours);
        if (enCours is null)
        {
            return Result.Failure(PersonnelErrors.PosteIntrouvable);
        }

        if (fin < enCours.Debut)
        {
            return Result.Failure(PersonnelErrors.DateIncoherente);
        }

        if (_postes.Count(p => p.EstEnCours) == 1)
        {
            return Result.Failure(PersonnelErrors.DernierPoste);
        }

        enCours.Terminer(fin);
        return Result.Success();
    }

    /// <summary>Départ de l'école : tous les postes se terminent à la date de sortie.</summary>
    public Result Sortir(DateOnly dateSortie, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (!EstActif)
        {
            return Result.Failure(PersonnelErrors.EmployeSorti);
        }

        if (dateSortie < DateEmbauche || _postes.Any(p => p.EstEnCours && dateSortie < p.Debut))
        {
            return Result.Failure(PersonnelErrors.DateIncoherente);
        }

        foreach (var poste in _postes.Where(p => p.EstEnCours))
        {
            poste.Terminer(dateSortie);
        }

        Statut = StatutEmploye.Sorti;
        DateSortie = dateSortie;
        Raise(new PersonnelSorti(Id, dateSortie, Utilisateur, temps.GetUtcNow()));
        return Result.Success();
    }
}

using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Familles;

/// <summary>Parent ou tuteur d'un ou plusieurs élèves de l'école. Le lien avec chaque élève est porté par l'élève (LienTuteur).</summary>
public sealed class Tuteur : AggregateRoot<TuteurId>, ITenantOwned
{
    public const int LongueurMaximaleIdentite = 100;

    private Tuteur(TuteurId id, Guid tenantId, string nom, string prenoms, Telephone telephone)
        : base(id)
    {
        TenantId = tenantId;
        Nom = nom;
        Prenoms = prenoms;
        Telephone = telephone;
    }

    public Guid TenantId { get; private set; }

    public string Nom { get; private set; }

    public string Prenoms { get; private set; }

    /// <summary>Numéro de connexion par OTP et de réception des alertes.</summary>
    public Telephone Telephone { get; private set; }

    public ContactUrgence? ContactUrgence { get; private set; }

    /// <summary>Compte parent (Identite) : donne accès aux fiches de ses enfants.</summary>
    public Guid? Utilisateur { get; private set; }

    public static Result<Tuteur> Creer(EcoleId ecole, string nom, string prenoms, Telephone telephone)
    {
        ArgumentNullException.ThrowIfNull(telephone);
        if (string.IsNullOrWhiteSpace(nom))
        {
            return TuteurErrors.NomObligatoire;
        }

        if (string.IsNullOrWhiteSpace(prenoms))
        {
            return TuteurErrors.PrenomsObligatoires;
        }

        if (nom.Trim().Length > LongueurMaximaleIdentite || prenoms.Trim().Length > LongueurMaximaleIdentite)
        {
            return TuteurErrors.IdentiteTropLongue;
        }

        return new Tuteur(TuteurId.Nouveau(), ecole.Value, nom.Trim().ToUpperInvariant(), prenoms.Trim(), telephone);
    }

    /// <summary>Le compte parent suit le numéro : l'ancien lien est retiré, Identite rattache le nouveau numéro.</summary>
    public Result ChangerTelephone(Telephone telephone, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(telephone);
        ArgumentNullException.ThrowIfNull(temps);
        if (ContactUrgence?.Telephone == telephone)
        {
            return Result.Failure(TuteurErrors.ContactUrgenceIdentique);
        }

        if (telephone == Telephone)
        {
            return Result.Success();
        }

        var ancienCompte = Utilisateur;
        Telephone = telephone;
        Utilisateur = null;
        Raise(new TelephoneTuteurChange(Id, ancienCompte, temps.GetUtcNow()));
        return Result.Success();
    }

    public Result DefinirContactUrgence(ContactUrgence contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        if (contact.Telephone == Telephone)
        {
            return Result.Failure(TuteurErrors.ContactUrgenceIdentique);
        }

        ContactUrgence = contact;
        return Result.Success();
    }

    public void RetirerContactUrgence() => ContactUrgence = null;

    public void LierAuCompte(Guid utilisateur) => Utilisateur = utilisateur;
}

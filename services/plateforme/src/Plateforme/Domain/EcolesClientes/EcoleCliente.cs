using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.EcolesClientes;

/// <summary>Fiche commerciale d'une école cliente de HBA (PL-01) : prospect, essai, puis abonnée. Son identifiant devient le tenant de l'école dans tous les services.</summary>
public sealed class EcoleCliente : AggregateRoot<EcoleId>
{
    private readonly List<ContactEcole> _contacts = [];

    public const int DureeEssaiMaximale = 60;

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private EcoleCliente()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private EcoleCliente(EcoleId id, string nom, Ville ville, DateTimeOffset creeeLe)
        : base(id)
    {
        Nom = nom;
        Ville = ville;
        CreeeLe = creeeLe;
        Statut = StatutEcoleCliente.Prospect;
    }

    public string Nom { get; private set; }

    public Ville Ville { get; private set; }

    public StatutEcoleCliente Statut { get; private set; }

    public DateTimeOffset CreeeLe { get; private set; }

    /// <summary>Création de l'école dans les services (début de l'essai ou de l'abonnement).</summary>
    public DateTimeOffset? ProvisionneeLe { get; private set; }

    public DateOnly? FinEssai { get; private set; }

    public string? Motif { get; private set; }

    /// <summary>Groupe scolaire (même fondateur) : transmis aux services au provisionnement.</summary>
    public Guid? GroupeScolaire { get; private set; }

    public IReadOnlyCollection<ContactEcole> Contacts => _contacts.AsReadOnly();

    /// <summary>Prospect : fiche commerciale seule, l'école n'existe pas encore dans les services.</summary>
    public static Result<EcoleCliente> Creer(string nom, Ville ville, string nomContact, string fonctionContact, string telephoneContact, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(ville);
        ArgumentNullException.ThrowIfNull(temps);
        var nomEcole = string.Join(' ', (nom ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries));
        if (nomEcole.Length is < 3 or > 150)
        {
            return EcolesClientesErrors.NomInvalide;
        }

        var contact = ContactEcole.Creer(nomContact, fonctionContact, telephoneContact);
        if (contact is null)
        {
            return EcolesClientesErrors.ContactInvalide;
        }

        var ecole = new EcoleCliente(EcoleId.Nouveau(), nomEcole, ville, temps.GetUtcNow());
        ecole._contacts.Add(contact);
        return ecole;
    }

    /// <summary>Essai gratuit d'un prospect : l'école est provisionnée dans les services.</summary>
    public Result DemarrerEssai(int jours, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutEcoleCliente.Prospect)
        {
            return Result.Failure(EcolesClientesErrors.TransitionInterdite(Statut, StatutEcoleCliente.EnEssai));
        }

        if (jours is < 1 or > DureeEssaiMaximale)
        {
            return Result.Failure(EcolesClientesErrors.DureeEssaiInvalide);
        }

        var maintenant = temps.GetUtcNow();
        Statut = StatutEcoleCliente.EnEssai;
        FinEssai = DateOnly.FromDateTime(maintenant.UtcDateTime).AddDays(jours);
        Provisionner(maintenant);
        Raise(new EssaiDemarre(Id, FinEssai.Value, maintenant));
        return Result.Success();
    }

    /// <summary>Abonnement souscrit : un prospect est provisionné à ce moment, une école en essai garde ses données.</summary>
    public Result Activer(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut is not (StatutEcoleCliente.Prospect or StatutEcoleCliente.EnEssai))
        {
            return Result.Failure(EcolesClientesErrors.TransitionInterdite(Statut, StatutEcoleCliente.Active));
        }

        var maintenant = temps.GetUtcNow();
        if (Statut == StatutEcoleCliente.Prospect)
        {
            Provisionner(maintenant);
        }

        Statut = StatutEcoleCliente.Active;
        FinEssai = null;
        return Result.Success();
    }

    public void RattacherAuGroupe(Guid groupe) => GroupeScolaire = groupe;

    public bool EssaiExpire(DateOnly aujourdhui) => Statut == StatutEcoleCliente.EnEssai && aujourdhui > FinEssai;

    public Result<ContactEcoleId> AjouterContact(string nom, string fonction, string telephone)
    {
        var contact = ContactEcole.Creer(nom, fonction, telephone);
        if (contact is null)
        {
            return EcolesClientesErrors.ContactInvalide;
        }

        _contacts.Add(contact);
        return contact.Id;
    }

    public Result RetirerContact(ContactEcoleId contact)
    {
        var existant = _contacts.SingleOrDefault(c => c.Id == contact);
        if (existant is null)
        {
            return Result.Failure(EcolesClientesErrors.ContactIntrouvable);
        }

        if (_contacts.Count == 1)
        {
            return Result.Failure(EcolesClientesErrors.DernierContact);
        }

        _contacts.Remove(existant);
        return Result.Success();
    }

    /// <summary>Facture impayée ou essai terminé sans abonnement.</summary>
    public Result Suspendre(string motif, TimeProvider temps) =>
        Statut == StatutEcoleCliente.EnEssai
            ? Passer(StatutEcoleCliente.EnEssai, StatutEcoleCliente.Suspendue, motif, temps, maintenant => new EcoleSuspendue(Id, maintenant))
            : Passer(StatutEcoleCliente.Active, StatutEcoleCliente.Suspendue, motif, temps, maintenant => new EcoleSuspendue(Id, maintenant));

    /// <summary>Réactivée après paiement ou souscription : l'école devient active.</summary>
    public Result Reactiver(TimeProvider temps) =>
        Passer(StatutEcoleCliente.Suspendue, StatutEcoleCliente.Active, null, temps, maintenant => new EcoleReactivee(Id, maintenant));

    /// <summary>Fin du contrat : définitive, les données sont archivées puis purgées selon la politique de conservation.</summary>
    public Result Resilier(string motif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut == StatutEcoleCliente.Resiliee)
        {
            return Result.Failure(EcolesClientesErrors.TransitionInterdite(Statut, StatutEcoleCliente.Resiliee));
        }

        return Passer(Statut, StatutEcoleCliente.Resiliee, motif, temps, maintenant => new EcoleResiliee(Id, maintenant));
    }

    private void Provisionner(DateTimeOffset maintenant)
    {
        ProvisionneeLe = maintenant;
        Raise(new EcoleProvisionnee(Id, Nom, Ville.Nom, Ville.Pays, maintenant, GroupeScolaire));
    }

    private Result Passer(StatutEcoleCliente attendu, StatutEcoleCliente suivant, string? motif, TimeProvider temps, Func<DateTimeOffset, IDomainEvent> evenement)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != attendu)
        {
            return Result.Failure(EcolesClientesErrors.TransitionInterdite(Statut, suivant));
        }

        if (suivant != StatutEcoleCliente.Active && string.IsNullOrWhiteSpace(motif))
        {
            return Result.Failure(EcolesClientesErrors.MotifObligatoire);
        }

        Statut = suivant;
        Motif = motif?.Trim();
        Raise(evenement(temps.GetUtcNow()));
        return Result.Success();
    }
}

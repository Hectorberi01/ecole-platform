using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Domain.Autorisations;

namespace Identite.Domain.Comptes;

/// <summary>Personne qui se connecte (niveau plateforme, PAS un tenant) : ses rôles portent l'école (ID-03).</summary>
public sealed class Utilisateur : AggregateRoot<UtilisateurId>
{
    private readonly List<AttributionDeRole> _attributions = [];
    private readonly List<EnfantSuivi> _enfants = [];
    private readonly List<EleveLie> _eleves = [];

    private Utilisateur(UtilisateurId id, NomAffiche nom, ModeConnexion modeConnexion, DateTimeOffset creeLe)
        : base(id)
    {
        Nom = nom;
        ModeConnexion = modeConnexion;
        CreeLe = creeLe;
        Statut = StatutUtilisateur.Actif;
    }

    public NomAffiche Nom { get; private set; }

    public ModeConnexion ModeConnexion { get; private set; }

    public Telephone? Telephone { get; private set; }

    public Email? Email { get; private set; }

    public MotDePasseHache? MotDePasse { get; private set; }

    public StatutUtilisateur Statut { get; private set; }

    public DateTimeOffset CreeLe { get; private set; }

    public IReadOnlyCollection<AttributionDeRole> Attributions => _attributions.AsReadOnly();

    public IReadOnlyCollection<EnfantSuivi> Enfants => _enfants.AsReadOnly();

    /// <summary>Compte élève : sa propre fiche, par école.</summary>
    public IReadOnlyCollection<EleveLie> Eleves => _eleves.AsReadOnly();

    public bool EstBloque => Statut == StatutUtilisateur.Bloque;

    public bool EstDesactive => Statut == StatutUtilisateur.Desactive;

    /// <summary>Parent ou élève : connexion par téléphone + OTP.</summary>
    public static Utilisateur CreerAvecTelephone(NomAffiche nom, Telephone telephone, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(nom);
        ArgumentNullException.ThrowIfNull(telephone);
        ArgumentNullException.ThrowIfNull(temps);
        var utilisateur = new Utilisateur(UtilisateurId.Nouveau(), nom, ModeConnexion.TelephoneOtp, temps.GetUtcNow()) { Telephone = telephone };
        utilisateur.Raise(new UtilisateurCree(utilisateur.Id, ModeConnexion.TelephoneOtp, telephone.Numero, null, utilisateur.CreeLe));
        return utilisateur;
    }

    /// <summary>Personnel : connexion par e-mail + mot de passe ; le téléphone reste utile aux alertes.</summary>
    public static Utilisateur CreerAvecEmail(NomAffiche nom, Email email, MotDePasseHache motDePasse, Telephone? telephone, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(nom);
        ArgumentNullException.ThrowIfNull(email);
        ArgumentNullException.ThrowIfNull(motDePasse);
        ArgumentNullException.ThrowIfNull(temps);
        var utilisateur = new Utilisateur(UtilisateurId.Nouveau(), nom, ModeConnexion.EmailMotDePasse, temps.GetUtcNow())
        {
            Email = email,
            MotDePasse = motDePasse,
            Telephone = telephone,
        };
        utilisateur.Raise(new UtilisateurCree(utilisateur.Id, ModeConnexion.EmailMotDePasse, telephone?.Numero, email.Valeur, utilisateur.CreeLe));
        return utilisateur;
    }

    public Result ChangerMotDePasse(MotDePasseHache motDePasse)
    {
        ArgumentNullException.ThrowIfNull(motDePasse);
        if (ModeConnexion != ModeConnexion.EmailMotDePasse)
        {
            return Result.Failure(ComptesErrors.PasDeMotDePasse);
        }

        MotDePasse = motDePasse;
        return Result.Success();
    }

    public Result Bloquer(string motif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutUtilisateur.Actif)
        {
            return Result.Failure(ComptesErrors.TransitionInterdite(Statut, StatutUtilisateur.Bloque));
        }

        if (string.IsNullOrWhiteSpace(motif))
        {
            return Result.Failure(ComptesErrors.MotifObligatoire);
        }

        Statut = StatutUtilisateur.Bloque;
        Raise(new UtilisateurBloque(Id, temps.GetUtcNow()));
        return Result.Success();
    }

    public Result Debloquer(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutUtilisateur.Bloque)
        {
            return Result.Failure(ComptesErrors.TransitionInterdite(Statut, StatutUtilisateur.Actif));
        }

        Statut = StatutUtilisateur.Actif;
        Raise(new UtilisateurDebloque(Id, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>Plus de connexion possible ; rôles et historique conservés.</summary>
    public Result Desactiver()
    {
        if (Statut == StatutUtilisateur.Desactive)
        {
            return Result.Failure(ComptesErrors.TransitionInterdite(Statut, StatutUtilisateur.Desactive));
        }

        Statut = StatutUtilisateur.Desactive;
        return Result.Success();
    }

    public Result Reactiver()
    {
        if (Statut != StatutUtilisateur.Desactive)
        {
            return Result.Failure(ComptesErrors.TransitionInterdite(Statut, StatutUtilisateur.Actif));
        }

        Statut = StatutUtilisateur.Actif;
        return Result.Success();
    }

    /// <summary>Plusieurs rôles possibles, dans une ou plusieurs écoles (ID-03), mais jamais deux fois le même sur la même portée.</summary>
    public Result<AttributionDeRoleId> AttribuerRole(Role role, Portee portee, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(portee);
        ArgumentNullException.ThrowIfNull(temps);
        if (EstBloque)
        {
            return AutorisationsErrors.UtilisateurBloque;
        }

        if ((role == Role.AdministrateurPlateforme) != portee.EstPlateforme)
        {
            return AutorisationsErrors.PorteeIncompatible;
        }

        if (portee.Classe is not null && !role.PeutEtreLimiteAUneClasse())
        {
            return AutorisationsErrors.ClasseInterdite;
        }

        if (role.EstPersonnel() && ModeConnexion != ModeConnexion.EmailMotDePasse)
        {
            return AutorisationsErrors.EmailRequis;
        }

        if (_attributions.Any(a => a.EstEnVigueur && a.Role == role && a.Portee == portee))
        {
            return AutorisationsErrors.RoleDejaAttribue;
        }

        var attribution = AttributionDeRole.Creer(role, portee, temps.GetUtcNow());
        _attributions.Add(attribution);
        Raise(new RoleAttribue(Id, attribution.Id, role, portee.Ecole, portee.Classe, attribution.AttribueLe));
        return attribution.Id;
    }

    public Result RetirerRole(AttributionDeRoleId attribution, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var existante = _attributions.SingleOrDefault(a => a.Id == attribution && a.EstEnVigueur);
        if (existante is null)
        {
            return Result.Failure(AutorisationsErrors.AttributionIntrouvable);
        }

        existante.Retirer(temps.GetUtcNow());
        Raise(new RoleRetire(Id, existante.Id, existante.Role, existante.Portee.Ecole, existante.RetireLe!.Value));
        return Result.Success();
    }

    /// <summary>Transfert de l'enfant : le parent garde l'accès à l'historique de l'ancienne école, en lecture seule.</summary>
    public Result PasserEnLectureSeule(AttributionDeRoleId attribution)
    {
        var existante = _attributions.SingleOrDefault(a => a.Id == attribution && a.Etat == EtatAttribution.Active);
        if (existante is null)
        {
            return Result.Failure(AutorisationsErrors.AttributionIntrouvable);
        }

        if (existante.Role != Role.Parent)
        {
            return Result.Failure(AutorisationsErrors.LectureSeuleReserveeAuxParents);
        }

        existante.PasserEnLectureSeule();
        return Result.Success();
    }

    /// <summary>Tuteur rattaché à un élève : rôle Parent dans l'école (réactivé s'il était en lecture seule).</summary>
    public Result RattacherEnfant(EcoleId ecole, Guid eleve, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (EstBloque)
        {
            return Result.Failure(AutorisationsErrors.UtilisateurBloque);
        }

        var enfant = new EnfantSuivi(ecole, eleve);
        if (!_enfants.Contains(enfant))
        {
            _enfants.Add(enfant);
        }

        var portee = Portee.DeLEcole(ecole);
        var parent = _attributions.SingleOrDefault(a => a.EstEnVigueur && a.Role == Role.Parent && a.Portee == portee);
        if (parent is null)
        {
            var attribution = AttribuerRole(Role.Parent, portee, temps);
            return attribution.IsSuccess ? Result.Success() : Result.Failure(attribution.Error);
        }

        parent.Reactiver();
        return Result.Success();
    }

    /// <summary>Compte élève : rôle Eleve limité à sa classe. Refusé sur un compte du personnel ou de parent (téléphone partagé).</summary>
    public Result LierEleve(EcoleId ecole, Guid eleve, Guid classe, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (EstBloque)
        {
            return Result.Failure(AutorisationsErrors.UtilisateurBloque);
        }

        if (_enfants.Count > 0 || _attributions.Any(a => a.EstEnVigueur && a.Role != Role.Eleve))
        {
            return Result.Failure(ComptesErrors.CompteNonEleve);
        }

        if (_eleves.Any(e => e.Ecole == ecole && e.Eleve != eleve))
        {
            return Result.Failure(ComptesErrors.AutreEleveDansLEcole);
        }

        if (!_eleves.Contains(new EleveLie(ecole, eleve)))
        {
            _eleves.Add(new EleveLie(ecole, eleve));
        }

        var attribution = AttribuerRole(Role.Eleve, Portee.DeLaClasse(ecole, classe), temps);
        return attribution.IsSuccess || attribution.Error == AutorisationsErrors.RoleDejaAttribue ? Result.Success() : Result.Failure(attribution.Error);
    }

    /// <summary>L'enfant a quitté l'école : sans autre enfant suivi dans cette école, le rôle Parent passe en lecture seule.</summary>
    public Result DetacherEnfant(EcoleId ecole, Guid eleve)
    {
        if (!_enfants.Remove(new EnfantSuivi(ecole, eleve)))
        {
            return Result.Failure(ComptesErrors.EnfantNonSuivi);
        }

        if (_enfants.Any(e => e.Ecole == ecole))
        {
            return Result.Success();
        }

        var parent = _attributions.SingleOrDefault(a => a.Etat == EtatAttribution.Active && a.Role == Role.Parent && a.Portee == Portee.DeLEcole(ecole));
        return parent is null ? Result.Success() : PasserEnLectureSeule(parent.Id);
    }

    /// <summary>Rôles utilisables dans une école (actifs ou en lecture seule).</summary>
    public IReadOnlyCollection<AttributionDeRole> RolesDansLEcole(EcoleId ecole) =>
        _attributions.Where(a => a.EstEnVigueur && a.Portee.Ecole == ecole).ToList();
}

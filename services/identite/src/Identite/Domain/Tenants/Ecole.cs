using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Identite.Domain.Tenants;

/// <summary>École cliente : son identifiant EST le tenant de toutes ses données. Rattachée ou non à un groupe scolaire.</summary>
public sealed class Ecole : AggregateRoot<EcoleId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Ecole()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Ecole(EcoleId id, NomEcole nom, GroupeScolaireId? groupe, ParametresEcole parametres, DateTimeOffset creeeLe)
        : base(id)
    {
        Nom = nom;
        Groupe = groupe;
        Parametres = parametres;
        CreeeLe = creeeLe;
        Statut = StatutEcole.Active;
    }

    public NomEcole Nom { get; private set; }

    public GroupeScolaireId? Groupe { get; private set; }

    public ParametresEcole Parametres { get; private set; }

    public StatutEcole Statut { get; private set; }

    public DateTimeOffset CreeeLe { get; private set; }

    public string? MotifSuspension { get; private set; }

    public const int LongueurAdresse = 200;

    /// <summary>Coordonnées imprimées sur les reçus, bulletins et documents.</summary>
    public string? Adresse { get; private set; }

    public string? Telephone { get; private set; }

    public string? Email { get; private set; }

    public bool EstActive => Statut == StatutEcole.Active;

    /// <summary>L'identifiant vient de Plateforme (EcoleProvisionnee) : la même école garde le même identifiant partout.</summary>
    public static Ecole Creer(EcoleId id, NomEcole nom, GroupeScolaireId? groupe, ParametresEcole parametres, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(nom);
        ArgumentNullException.ThrowIfNull(parametres);
        ArgumentNullException.ThrowIfNull(temps);
        var maintenant = temps.GetUtcNow();
        var ecole = new Ecole(id, nom, groupe, parametres, maintenant);
        ecole.Raise(new EcoleCreee(ecole.Id, groupe, nom.Valeur, parametres.TypePeriode, maintenant));
        return ecole;
    }

    public Result ModifierParametres(ParametresEcole parametres, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(parametres);
        ArgumentNullException.ThrowIfNull(temps);
        if (!EstActive)
        {
            return Result.Failure(TenantsErrors.EcoleSuspendue);
        }

        if (parametres == Parametres)
        {
            return Result.Success();
        }

        Parametres = parametres;
        Raise(new ParametresEcoleModifies(Id, parametres.TypePeriode, parametres.Bareme, parametres.Devise, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>Champ vide : effacé. Téléphone et e-mail validés comme ceux des comptes.</summary>
    public Result ModifierCoordonnees(string? adresse, string? telephone, string? email)
    {
        if (!EstActive)
        {
            return Result.Failure(TenantsErrors.EcoleSuspendue);
        }

        adresse = string.IsNullOrWhiteSpace(adresse) ? null : adresse.Trim();
        if (adresse?.Length > LongueurAdresse)
        {
            return Result.Failure(TenantsErrors.AdresseInvalide);
        }

        Comptes.Telephone? tel = null;
        if (!string.IsNullOrWhiteSpace(telephone))
        {
            var lu = Comptes.Telephone.Depuis(telephone);
            if (lu.IsFailure)
            {
                return Result.Failure(lu.Error);
            }

            tel = lu.Value;
        }

        Comptes.Email? courriel = null;
        if (!string.IsNullOrWhiteSpace(email))
        {
            var lu = Comptes.Email.Depuis(email);
            if (lu.IsFailure)
            {
                return Result.Failure(lu.Error);
            }

            courriel = lu.Value;
        }

        Adresse = adresse;
        Telephone = tel?.Numero;
        Email = courriel?.Valeur;
        return Result.Success();
    }

    /// <summary>Clé du logo dans le stockage de fichiers ; null : retiré.</summary>
    public Result ChangerLogo(string? cle)
    {
        if (!EstActive)
        {
            return Result.Failure(TenantsErrors.EcoleSuspendue);
        }

        var parametres = ParametresEcole.Creer(Parametres.TypePeriode, Parametres.Bareme, Parametres.Devise, cle);
        if (parametres.IsFailure)
        {
            return Result.Failure(parametres.Error);
        }

        Parametres = parametres.Value;
        return Result.Success();
    }

    public void RattacherAuGroupe(GroupeScolaireId groupe) => Groupe = groupe;

    /// <summary>Ex. abonnement impayé : les utilisateurs de l'école ne peuvent plus se connecter.</summary>
    public Result Suspendre(string motif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutEcole.Active)
        {
            return Result.Failure(TenantsErrors.TransitionInterdite(Statut, StatutEcole.Suspendue));
        }

        if (string.IsNullOrWhiteSpace(motif))
        {
            return Result.Failure(TenantsErrors.MotifObligatoire);
        }

        Statut = StatutEcole.Suspendue;
        MotifSuspension = motif.Trim();
        Raise(new EcoleSuspendue(Id, temps.GetUtcNow()));
        return Result.Success();
    }

    public Result Reactiver(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutEcole.Suspendue)
        {
            return Result.Failure(TenantsErrors.TransitionInterdite(Statut, StatutEcole.Active));
        }

        Statut = StatutEcole.Active;
        MotifSuspension = null;
        Raise(new EcoleReactivee(Id, temps.GetUtcNow()));
        return Result.Success();
    }
}

using Identite.Domain.Autorisations;
using Identite.Tests.Domain.Builders;

namespace Identite.Tests.Domain.Autorisations;

public sealed class AttributionDeRoleTests
{
    private static readonly Guid SixiemeA = Guid.CreateVersion7();

    [Fact]
    public void Attribuer_un_role_leve_RoleAttribue()
    {
        var directeur = UtilisateurBuilder.Personnel();

        var attribution = directeur.AttribuerRole(Role.Directeur, Portee.DeLEcole(Ecoles.LesEtoiles), Temps.Au(2026, 9, 1)).Value;

        directeur.Attributions.ShouldHaveSingleItem().Id.ShouldBe(attribution);
        var evenement = directeur.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<RoleAttribue>();
        evenement.Role.ShouldBe(Role.Directeur);
        evenement.EcoleId.ShouldBe(Ecoles.LesEtoiles);
    }

    [Fact]
    public void Une_personne_peut_etre_enseignante_dans_une_ecole_et_parent_dans_une_autre()
    {
        var personne = UtilisateurBuilder.Personnel();

        personne.AttribuerRole(Role.Enseignant, Portee.DeLaClasse(Ecoles.LesEtoiles, SixiemeA), Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();
        personne.AttribuerRole(Role.Parent, Portee.DeLEcole(Ecoles.Autre), Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        personne.RolesDansLEcole(Ecoles.LesEtoiles).ShouldHaveSingleItem().Role.ShouldBe(Role.Enseignant);
    }

    [Fact]
    public void Attribuer_deux_fois_le_meme_role_sur_la_meme_portee_echoue()
    {
        var parent = UtilisateurBuilder.Parent();
        parent.AttribuerRole(Role.Parent, Portee.DeLEcole(Ecoles.LesEtoiles), Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        parent.AttribuerRole(Role.Parent, Portee.DeLEcole(Ecoles.LesEtoiles), Temps.Au(2026, 9, 2)).Error.ShouldBe(AutorisationsErrors.RoleDejaAttribue);
    }

    [Fact]
    public void Un_role_du_personnel_exige_un_compte_avec_email()
    {
        UtilisateurBuilder.Parent().AttribuerRole(Role.Intendant, Portee.DeLEcole(Ecoles.LesEtoiles), Temps.Au(2026, 9, 1)).Error
            .ShouldBe(AutorisationsErrors.EmailRequis);
    }

    [Fact]
    public void L_administrateur_plateforme_n_a_pas_d_ecole()
    {
        var admin = UtilisateurBuilder.Personnel();

        admin.AttribuerRole(Role.AdministrateurPlateforme, Portee.DeLEcole(Ecoles.LesEtoiles), Temps.Au(2026, 9, 1)).Error
            .ShouldBe(AutorisationsErrors.PorteeIncompatible);
        admin.AttribuerRole(Role.AdministrateurPlateforme, Portee.Plateforme, Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void Un_directeur_sans_ecole_est_refuse()
    {
        UtilisateurBuilder.Personnel().AttribuerRole(Role.Directeur, Portee.Plateforme, Temps.Au(2026, 9, 1)).Error
            .ShouldBe(AutorisationsErrors.PorteeIncompatible);
    }

    [Fact]
    public void Un_comptable_ne_se_limite_pas_a_une_classe()
    {
        UtilisateurBuilder.Personnel().AttribuerRole(Role.Comptable, Portee.DeLaClasse(Ecoles.LesEtoiles, SixiemeA), Temps.Au(2026, 9, 1)).Error
            .ShouldBe(AutorisationsErrors.ClasseInterdite);
    }

    [Fact]
    public void Un_utilisateur_bloque_ne_recoit_pas_de_role()
    {
        var parent = UtilisateurBuilder.Parent();
        parent.Bloquer("Fraude", Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        parent.AttribuerRole(Role.Parent, Portee.DeLEcole(Ecoles.LesEtoiles), Temps.Au(2026, 9, 2)).Error.ShouldBe(AutorisationsErrors.UtilisateurBloque);
    }

    [Fact]
    public void Retirer_un_role_le_garde_dans_l_historique_et_leve_RoleRetire()
    {
        var parent = UtilisateurBuilder.Parent();
        var attribution = parent.AttribuerRole(Role.Parent, Portee.DeLEcole(Ecoles.LesEtoiles), Temps.Au(2026, 9, 1)).Value;
        parent.ClearDomainEvents();

        parent.RetirerRole(attribution, Temps.Au(2027, 7, 10)).IsSuccess.ShouldBeTrue();

        parent.Attributions.ShouldHaveSingleItem().Etat.ShouldBe(EtatAttribution.Retiree);
        parent.RolesDansLEcole(Ecoles.LesEtoiles).ShouldBeEmpty();
        parent.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<RoleRetire>();
        parent.RetirerRole(attribution, Temps.Au(2027, 7, 11)).Error.ShouldBe(AutorisationsErrors.AttributionIntrouvable);
    }

    [Fact]
    public void Reattribuer_un_role_retire_reussit()
    {
        var parent = UtilisateurBuilder.Parent();
        var attribution = parent.AttribuerRole(Role.Parent, Portee.DeLEcole(Ecoles.LesEtoiles), Temps.Au(2026, 9, 1)).Value;
        parent.RetirerRole(attribution, Temps.Au(2027, 7, 10)).IsSuccess.ShouldBeTrue();

        parent.AttribuerRole(Role.Parent, Portee.DeLEcole(Ecoles.LesEtoiles), Temps.Au(2027, 9, 1)).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void Apres_un_transfert_le_role_parent_de_l_ancienne_ecole_passe_en_lecture_seule()
    {
        var parent = UtilisateurBuilder.Parent();
        var attribution = parent.AttribuerRole(Role.Parent, Portee.DeLEcole(Ecoles.LesEtoiles), Temps.Au(2026, 9, 1)).Value;

        parent.PasserEnLectureSeule(attribution).IsSuccess.ShouldBeTrue();

        parent.RolesDansLEcole(Ecoles.LesEtoiles).ShouldHaveSingleItem().Etat.ShouldBe(EtatAttribution.LectureSeule);
    }

    [Fact]
    public void Seul_un_role_parent_passe_en_lecture_seule()
    {
        var secretaire = UtilisateurBuilder.Personnel();
        var attribution = secretaire.AttribuerRole(Role.Secretaire, Portee.DeLEcole(Ecoles.LesEtoiles), Temps.Au(2026, 9, 1)).Value;

        secretaire.PasserEnLectureSeule(attribution).Error.ShouldBe(AutorisationsErrors.LectureSeuleReserveeAuxParents);
    }

    [Theory]
    [InlineData(Role.Directeur, true)]
    [InlineData(Role.Intendant, true)]
    [InlineData(Role.Enseignant, false)]
    [InlineData(Role.Parent, false)]
    public void La_direction_et_la_caisse_exigent_la_double_authentification(Role role, bool attendu)
    {
        role.ExigeDoubleAuthentification().ShouldBe(attendu);
    }
}

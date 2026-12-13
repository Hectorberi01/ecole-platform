using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Identite.Application;
using Identite.Application.Comptes.Commands.CreerComptePersonnel;
using Identite.Application.Echanges;
using Identite.Domain.Autorisations;
using Identite.Tests.Application.Fakes;
using Identite.Tests.Domain.Builders;

namespace Identite.Tests.Application;

public sealed class CreerComptePersonnelTests : IDisposable
{
    private const string MotDePasse = "Mot-de-passe-initial";

    private readonly ApplicationDeTest _app = IdentiteDeTest.Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Le_directeur_cree_un_enseignant_de_son_ecole_une_seule_fois()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);
        var commande = new CreerComptePersonnelCommand("Brice Agbo", "brice.agbo@lauriers.bj", MotDePasse, RoleUtilisateurDto.Enseignant, "+229 01 97 11 22 33");

        var premier = await _app.Envoyer(commande);
        var second = await _app.Envoyer(commande);

        premier.IsSuccess.ShouldBeTrue();
        second.Value.ShouldBe(premier.Value);
        var compte = _app.Service<UtilisateursEnMemoire>().Tous.ShouldHaveSingleItem();
        compte.Attributions.ShouldHaveSingleItem().Role.ShouldBe(Role.Enseignant);
        compte.Attributions.Single().Portee.Ecole.ShouldBe(Ecoles.LesEtoiles);
        _app.Service<HacheurDeTest>().VerifierMotDePasse(MotDePasse, compte.MotDePasse!).ShouldBeTrue();
    }

    [Fact]
    public async Task Un_compte_existant_recoit_le_role_sans_changer_de_mot_de_passe()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Fondateur);
        await _app.Envoyer(new CreerComptePersonnelCommand("Awa Sossou", "awa@lauriers.bj", MotDePasse, RoleUtilisateurDto.Enseignant));

        var resultat = await _app.Envoyer(new CreerComptePersonnelCommand("Awa Sossou", "awa@lauriers.bj", "Autre-mot-de-passe", RoleUtilisateurDto.Censeur));

        resultat.IsSuccess.ShouldBeTrue();
        var compte = _app.Service<UtilisateursEnMemoire>().Tous.ShouldHaveSingleItem();
        compte.Attributions.Select(a => a.Role).ShouldBe([Role.Enseignant, Role.Censeur], ignoreOrder: true);
        _app.Service<HacheurDeTest>().VerifierMotDePasse(MotDePasse, compte.MotDePasse!).ShouldBeTrue();
    }

    [Fact]
    public async Task Le_directeur_ne_cree_pas_de_fondateur()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);

        var resultat = await _app.Envoyer(new CreerComptePersonnelCommand("X", "x@lauriers.bj", MotDePasse, RoleUtilisateurDto.Fondateur));

        resultat.Error.ShouldBe(IdentiteErrors.RoleReserveAuFondateur);
    }

    [Fact]
    public async Task L_administrateur_plateforme_cree_le_fondateur_de_l_ecole_designee()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.Utilisateur.Devient(null, Roles.AdminPlateforme);

        var sansEcole = await _app.Envoyer(new CreerComptePersonnelCommand("Jean Houénou", "jean@lauriers.bj", MotDePasse, RoleUtilisateurDto.Fondateur));
        var resultat = await _app.Envoyer(new CreerComptePersonnelCommand("Jean Houénou", "jean@lauriers.bj", MotDePasse, RoleUtilisateurDto.Fondateur, EcoleId: Ecoles.LesEtoiles.Value));

        sansEcole.Error.ShouldBe(IdentiteErrors.EcoleNonAutorisee);
        resultat.IsSuccess.ShouldBeTrue();
        _app.Service<UtilisateursEnMemoire>().Tous.ShouldHaveSingleItem().Attributions.ShouldHaveSingleItem().Role.ShouldBe(Role.Fondateur);
    }

    [Fact]
    public async Task Un_parent_ne_se_cree_pas_comme_compte_du_personnel()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);

        var resultat = await _app.Envoyer(new CreerComptePersonnelCommand("X", "x@lauriers.bj", MotDePasse, RoleUtilisateurDto.Parent));

        resultat.Error.ShouldBe(IdentiteErrors.RoleNonAttribuable);
    }

    [Fact]
    public async Task Un_enseignant_ne_cree_pas_de_compte()
    {
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Enseignant);

        await Should.ThrowAsync<AccesRefuseException>(() => _app.Envoyer(new CreerComptePersonnelCommand("X", "x@lauriers.bj", MotDePasse, RoleUtilisateurDto.Enseignant)));
    }
}

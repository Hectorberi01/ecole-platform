using BuildingBlocks.Application.Behaviors;
using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Identite.Application.Autorisations.Commands.AttribuerRole;
using Identite.Application.Autorisations.Commands.RetirerRole;
using Identite.Application.Autorisations.Queries.ObtenirMesContextes;
using Identite.Application.Comptes.Commands.DebloquerUtilisateur;
using Identite.Application.Comptes.Queries.ListerUtilisateursEcole;
using Identite.Application.Echanges;
using Identite.Application.Ecoles.Commands.ChangerLogoEcole;
using Identite.Application.Ecoles.Commands.CreerEcole;
using Identite.Application.Ecoles.Commands.ModifierCoordonneesEcole;
using Identite.Application.Ecoles.Commands.ModifierParametresEcole;
using Identite.Application.Ecoles.Queries.LogoEcole;
using Identite.Application.Ecoles.Queries.ParametresEcole;
using Identite.Application;
using Identite.Domain.Autorisations;
using Identite.Tests.Application.Fakes;
using Identite.Tests.Domain.Builders;
using V1 = Identite.Contracts.V1;

namespace Identite.Tests.Application;

public sealed class EcolesEtRolesTests : IDisposable
{
    private readonly ApplicationDeTest _app = IdentiteDeTest.Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task L_ecole_est_creee_une_seule_fois_avec_l_identifiant_de_plateforme()
    {
        _app.Utilisateur.DevientSysteme(null);

        (await _app.Envoyer(new CreerEcoleCommand(Ecoles.LesEtoiles.Value, "Les Étoiles"))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new CreerEcoleCommand(Ecoles.LesEtoiles.Value, "Les Étoiles"))).IsSuccess.ShouldBeTrue();

        _app.Service<EcolesEnMemoire>().Tous.ShouldHaveSingleItem().Id.ShouldBe(Ecoles.LesEtoiles);
        _app.Publicateur.De<V1.EcoleCreee>().ShouldHaveSingleItem().EcoleId.ShouldBe(Ecoles.LesEtoiles.Value);
    }

    [Fact]
    public async Task Le_directeur_modifie_les_parametres_de_son_ecole()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);

        (await _app.Envoyer(new ModifierParametresEcoleCommand(TypePeriodeDto.Semestre, 20, "XOF"))).IsSuccess.ShouldBeTrue();

        _app.Publicateur.De<V1.ParametresEcoleModifies>().ShouldHaveSingleItem().TypePeriode.ShouldBe("Semestre");
    }

    [Fact]
    public async Task Le_directeur_enregistre_les_coordonnees_et_le_logo()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);

        (await _app.Envoyer(new ModifierCoordonneesEcoleCommand(" Quartier Tankpè ", "+229 01 97 00 00 01", "contact@lesetoiles.bj"))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new ModifierCoordonneesEcoleCommand(null, "12", null))).IsFailure.ShouldBeTrue();
        using var image = new MemoryStream([0x89, 0x50, 0x4E, 0x47]);
        (await _app.Envoyer(new ChangerLogoEcoleCommand(image, "logo.png"))).IsSuccess.ShouldBeTrue();

        var lus = (await _app.Envoyer(new ParametresEcoleQuery())).Value;
        lus.Adresse.ShouldBe("Quartier Tankpè");
        lus.Email.ShouldBe("contact@lesetoiles.bj");
        lus.Logo.ShouldNotBeNull();
        var logo = (await _app.Envoyer(new LogoEcoleQuery())).Value;
        (logo.TypeContenu, logo.Contenu.Length).ShouldBe(("image/png", 4));
    }

    [Fact]
    public async Task Le_logo_est_une_image_png_ou_jpg()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Fondateur);
        using var fichier = new MemoryStream([1, 2, 3]);

        await Should.ThrowAsync<RequestValidationException>(() => _app.Envoyer(new ChangerLogoEcoleCommand(fichier, "logo.gif")));
    }

    [Fact]
    public async Task Le_fondateur_lit_les_parametres_de_son_ecole()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Fondateur);
        (await _app.Envoyer(new ModifierParametresEcoleCommand(TypePeriodeDto.Semestre, 20, "XOF"))).IsSuccess.ShouldBeTrue();

        var lus = await _app.Envoyer(new ParametresEcoleQuery());

        lus.Value.TypePeriode.ShouldBe(TypePeriodeDto.Semestre);
        lus.Value.Bareme.ShouldBe(20);
        lus.Value.Devise.ShouldBe("XOF");
    }

    [Fact]
    public async Task Un_parent_ne_modifie_pas_les_parametres()
    {
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Parent);

        await Should.ThrowAsync<AccesRefuseException>(() => _app.Envoyer(new ModifierParametresEcoleCommand(TypePeriodeDto.Semestre, 20, "XOF")));
    }

    [Fact]
    public async Task Sans_ecole_choisie_les_parametres_ne_sont_pas_modifiables()
    {
        _app.Utilisateur.Devient(null, Roles.Directeur);

        await Should.ThrowAsync<EcoleRequiseException>(() => _app.Envoyer(new ModifierParametresEcoleCommand(TypePeriodeDto.Semestre, 20, "XOF")));
    }

    [Fact]
    public async Task Le_directeur_attribue_un_role_d_enseignant_limite_a_une_classe()
    {
        var enseignant = _app.AjouterPersonnel();
        var classe = Guid.CreateVersion7();
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);

        var attribution = await _app.Envoyer(new AttribuerRoleCommand(enseignant.Id.Value, RoleUtilisateurDto.Enseignant, classe));

        var publie = _app.Publicateur.De<V1.RoleAttribue>().ShouldHaveSingleItem();
        publie.AttributionId.ShouldBe(attribution.Value);
        publie.Role.ShouldBe(Roles.Enseignant);
        publie.EcoleId.ShouldBe(Ecoles.LesEtoiles.Value);
        publie.ClasseId.ShouldBe(classe);
    }

    [Fact]
    public async Task Seul_le_fondateur_nomme_un_directeur()
    {
        var personnel = _app.AjouterPersonnel();

        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);
        (await _app.Envoyer(new AttribuerRoleCommand(personnel.Id.Value, RoleUtilisateurDto.Directeur))).Error.ShouldBe(IdentiteErrors.RoleReserveAuFondateur);

        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Fondateur);
        (await _app.Envoyer(new AttribuerRoleCommand(personnel.Id.Value, RoleUtilisateurDto.Directeur))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new AttribuerRoleCommand(personnel.Id.Value, RoleUtilisateurDto.AdministrateurPlateforme))).Error.ShouldBe(IdentiteErrors.RoleNonAttribuable);
    }

    [Fact]
    public async Task On_ne_retire_pas_un_role_d_une_autre_ecole()
    {
        var personnel = _app.AjouterPersonnel();
        var ailleurs = personnel.AttribuerRole(Role.Secretaire, Portee.DeLEcole(Ecoles.Autre), _app.Horloge).Value;
        var ici = personnel.AttribuerRole(Role.Secretaire, Portee.DeLEcole(Ecoles.LesEtoiles), _app.Horloge).Value;
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);

        (await _app.Envoyer(new RetirerRoleCommand(personnel.Id.Value, ailleurs.Value))).Error.ShouldBe(AutorisationsErrors.AttributionIntrouvable);
        (await _app.Envoyer(new RetirerRoleCommand(personnel.Id.Value, ici.Value))).IsSuccess.ShouldBeTrue();
        _app.Publicateur.De<V1.RoleRetire>().ShouldHaveSingleItem().AttributionId.ShouldBe(ici.Value);
    }

    [Fact]
    public async Task On_debloque_seulement_un_utilisateur_de_son_ecole()
    {
        var personnel = _app.AjouterPersonnel();
        personnel.Bloquer("Trop d'essais", _app.Horloge);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);

        (await _app.Envoyer(new DebloquerUtilisateurCommand(personnel.Id.Value))).Error.ShouldBe(IdentiteErrors.UtilisateurIntrouvable);
    }

    [Fact]
    public async Task L_utilisateur_connecte_voit_ses_ecoles_et_ses_roles()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.AjouterEcole(Ecoles.Autre, "Collège Le Phare");
        var personnel = _app.AjouterPersonnel();
        personnel.AttribuerRole(Role.Enseignant, Portee.DeLEcole(Ecoles.LesEtoiles), _app.Horloge);
        personnel.AttribuerRole(Role.Censeur, Portee.DeLEcole(Ecoles.Autre), _app.Horloge);
        _app.Utilisateur.Devient(null);
        _app.Utilisateur.Id = personnel.Id.Value;

        var contextes = (await _app.Envoyer(new ObtenirMesContextesQuery())).Value;

        contextes.Select(c => (c.Ecole, c.Roles.Single())).ShouldBe([("Collège Le Phare", Roles.Censeur), ("Complexe scolaire Les Étoiles", Roles.Enseignant)]);
    }

    [Fact]
    public async Task La_liste_des_utilisateurs_est_paginee_et_filtree_par_role()
    {
        for (var i = 0; i < 3; i++)
        {
            _app.AjouterPersonnel($"prof{i}@lesetoiles.bj").AttribuerRole(Role.Enseignant, Portee.DeLEcole(Ecoles.LesEtoiles), _app.Horloge);
        }

        _app.AjouterParent().RattacherEnfant(Ecoles.LesEtoiles, Guid.CreateVersion7(), _app.Horloge);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);

        var page = (await _app.Envoyer(new ListerUtilisateursEcoleQuery(new Pagination(1, 2), Role: Roles.Enseignant))).Value;

        page.Total.ShouldBe(3);
        page.Elements.Count.ShouldBe(2);
        page.NombreDePages.ShouldBe(2);
    }
}

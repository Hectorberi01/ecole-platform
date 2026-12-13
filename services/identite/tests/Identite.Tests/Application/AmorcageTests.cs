using BuildingBlocks.Application.Behaviors;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Identite.Application.Comptes.Commands.AmorcerAdministrateurPlateforme;
using Identite.Domain.Autorisations;
using Identite.Tests.Application.Fakes;

namespace Identite.Tests.Application;

public sealed class AmorcageTests : IDisposable
{
    private readonly ApplicationDeTest _app = IdentiteDeTest.Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Le_premier_administrateur_est_cree_une_seule_fois_avec_le_role_plateforme()
    {
        _app.Utilisateur.DevientSysteme(null);
        var commande = new AmorcerAdministrateurPlateformeCommand("Équipe HBA", "admin@hba.test", "Mot-de-passe-initial");

        (await _app.Envoyer(commande)).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(commande with { MotDePasse = "Autre-mot-de-passe" })).IsSuccess.ShouldBeTrue();

        var admin = _app.Service<UtilisateursEnMemoire>().Tous.ShouldHaveSingleItem();
        admin.Attributions.ShouldHaveSingleItem().Role.ShouldBe(Role.AdministrateurPlateforme);
        admin.Attributions.Single().Portee.EstPlateforme.ShouldBeTrue();
        _app.Service<HacheurDeTest>().VerifierMotDePasse("Mot-de-passe-initial", admin.MotDePasse!).ShouldBeTrue();
    }

    [Fact]
    public async Task Un_mot_de_passe_trop_court_est_refuse()
    {
        _app.Utilisateur.DevientSysteme(null);

        await Should.ThrowAsync<RequestValidationException>(() => _app.Envoyer(new AmorcerAdministrateurPlateformeCommand("Admin", "admin@hba.test", "court")));
    }

    [Fact]
    public async Task Un_directeur_ne_peut_pas_amorcer_d_administrateur()
    {
        _app.Utilisateur.Devient(Guid.CreateVersion7(), Roles.Directeur);

        await Should.ThrowAsync<AccesRefuseException>(() => _app.Envoyer(new AmorcerAdministrateurPlateformeCommand("Admin", "admin@hba.test", "Mot-de-passe-initial")));
    }
}

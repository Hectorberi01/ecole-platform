using BuildingBlocks.Testing;
using Identite.Application.Sessions.Commands.ChoisirNouveauMotDePasse;
using Identite.Application.Sessions.Commands.DemanderReinitialisation;
using Identite.Application.Sessions.Commands.SeConnecterParMotDePasse;
using Identite.Domain.Autorisations;
using Identite.Domain.Sessions;
using Identite.Tests.Application.Fakes;
using Identite.Tests.Domain.Builders;
using V1 = Identite.Contracts.V1;

namespace Identite.Tests.Application;

public sealed class MotDePasseOublieTests : IDisposable
{
    private const string Nouveau = "Nouveau-secret-2026";
    private readonly ApplicationDeTest _app = IdentiteDeTest.Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Le_code_recu_par_e_mail_permet_de_choisir_un_nouveau_mot_de_passe()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.AjouterPersonnel().AttribuerRole(Role.Secretaire, Portee.DeLEcole(Ecoles.LesEtoiles), _app.Horloge);
        _app.Utilisateur.Devient(null);
        (await _app.Envoyer(new SeConnecterParMotDePasseCommand("awa@lesetoiles.bj", "Secret-2026", "pc-1"))).IsSuccess.ShouldBeTrue();

        var demande = (await _app.Envoyer(new DemanderReinitialisationCommand("Awa@LesEtoiles.bj"))).Value;

        var envoi = _app.Publicateur.De<V1.ReinitialisationMotDePasseDemandee>().ShouldHaveSingleItem();
        (envoi.DemandeId, envoi.Email).ShouldBe((demande.DemandeId, "awa@lesetoiles.bj"));
        var faux = envoi.Code == "000000" ? "111111" : "000000";
        (await _app.Envoyer(new ChoisirNouveauMotDePasseCommand(demande.DemandeId, faux, Nouveau))).Error.ShouldBe(SessionsErrors.OtpIncorrect);
        (await _app.Envoyer(new ChoisirNouveauMotDePasseCommand(demande.DemandeId, envoi.Code, Nouveau))).IsSuccess.ShouldBeTrue();

        _app.Service<SessionsEnMemoire>().Tous.ShouldAllBe(s => s.Statut == StatutSession.Revoquee);
        (await _app.Envoyer(new SeConnecterParMotDePasseCommand("awa@lesetoiles.bj", "Secret-2026", "pc-1"))).IsFailure.ShouldBeTrue();
        (await _app.Envoyer(new SeConnecterParMotDePasseCommand("awa@lesetoiles.bj", Nouveau, "pc-1"))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new ChoisirNouveauMotDePasseCommand(demande.DemandeId, envoi.Code, "Encore-un-autre-2026"))).Error.ShouldBe(SessionsErrors.OtpDejaUtilise);
    }

    [Fact]
    public async Task Une_adresse_inconnue_recoit_la_meme_reponse_sans_e_mail()
    {
        _app.Utilisateur.Devient(null);

        var reponse = await _app.Envoyer(new DemanderReinitialisationCommand("personne@inconnu.bj"));

        reponse.IsSuccess.ShouldBeTrue();
        _app.Publicateur.De<V1.ReinitialisationMotDePasseDemandee>().ShouldBeEmpty();
        (await _app.Envoyer(new ChoisirNouveauMotDePasseCommand(reponse.Value.DemandeId, "123456", Nouveau))).Error.ShouldBe(SessionsErrors.OtpIncorrect);
    }

    [Fact]
    public async Task Au_plus_trois_codes_par_quart_d_heure()
    {
        _app.AjouterPersonnel();
        _app.Utilisateur.Devient(null);

        for (var i = 0; i < 3; i++)
        {
            (await _app.Envoyer(new DemanderReinitialisationCommand("awa@lesetoiles.bj"))).IsSuccess.ShouldBeTrue();
        }

        (await _app.Envoyer(new DemanderReinitialisationCommand("awa@lesetoiles.bj"))).Error.ShouldBe(SessionsErrors.TropDeDemandesReinitialisation);
    }
}

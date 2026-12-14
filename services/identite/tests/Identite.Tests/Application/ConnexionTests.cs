using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Identite.Application;
using Identite.Application.Sessions.Commands.DemanderCodeConfirmation;
using Identite.Application.Sessions.Commands.DemanderOtp;
using Identite.Application.Sessions.Commands.RafraichirSession;
using Identite.Application.Sessions.Commands.RevoquerSession;
using Identite.Application.Sessions.Commands.SeConnecterParMotDePasse;
using Identite.Application.Sessions.Commands.VerifierOtp;
using Identite.Domain.Autorisations;
using Identite.Domain.Sessions;
using Identite.Tests.Application.Fakes;
using Identite.Tests.Domain.Builders;
using V1 = Identite.Contracts.V1;

namespace Identite.Tests.Application;

public sealed class ConnexionTests : IDisposable
{
    private readonly ApplicationDeTest _app = IdentiteDeTest.Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Le_parent_connecte_recoit_un_code_de_confirmation_sur_son_numero()
    {
        var parent = _app.AjouterParent();
        _app.Utilisateur.Devient(null, Roles.Parent);
        _app.Utilisateur.Id = parent.Id.Value;

        (await _app.Envoyer(new DemanderCodeConfirmationCommand())).IsSuccess.ShouldBeTrue();

        _app.Publicateur.De<V1.OtpDemande>().ShouldHaveSingleItem().Telephone.ShouldBe("+2290197000001");
    }

    [Fact]
    public async Task Un_parent_connu_recoit_un_code_par_sms()
    {
        _app.AjouterParent();

        var envoi = await _app.Envoyer(new DemanderOtpCommand("01 97 00 00 01"));

        var otp = _app.Publicateur.De<V1.OtpDemande>().ShouldHaveSingleItem();
        otp.DemandeOtpId.ShouldBe(envoi.Value.DemandeId);
        otp.Telephone.ShouldBe("+2290197000001");
        otp.Code.ShouldBe(HacheurDeTest.CodeOtp);
    }

    [Fact]
    public async Task Un_numero_inconnu_recoit_la_meme_reponse_sans_sms()
    {
        var envoi = await _app.Envoyer(new DemanderOtpCommand("0197000009"));

        envoi.IsSuccess.ShouldBeTrue();
        _app.Publicateur.Publies.ShouldBeEmpty();
        _app.Service<DemandesOtpEnMemoire>().Tous.ShouldBeEmpty();
    }

    [Fact]
    public async Task Une_quatrieme_demande_en_quinze_minutes_est_refusee()
    {
        _app.AjouterParent();
        for (var i = 0; i < DemandeOtp.DemandesMaximumParFenetre; i++)
        {
            (await _app.Envoyer(new DemanderOtpCommand("0197000001"))).IsSuccess.ShouldBeTrue();
        }

        (await _app.Envoyer(new DemanderOtpCommand("0197000001"))).Error.ShouldBe(SessionsErrors.TropDeDemandes);
    }

    [Fact]
    public async Task Le_bon_code_ouvre_une_session_dans_l_unique_ecole_du_parent()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        var parent = _app.AjouterParent();
        parent.RattacherEnfant(Ecoles.LesEtoiles, Guid.CreateVersion7(), _app.Horloge);
        var envoi = await _app.Envoyer(new DemanderOtpCommand("0197000001"));

        var session = await _app.Envoyer(new VerifierOtpCommand(envoi.Value.DemandeId, HacheurDeTest.CodeOtp, "tel-1", "Tecno Spark"));

        session.Value.EcoleId.ShouldBe(Ecoles.LesEtoiles.Value);
        session.Value.Roles.ShouldBe([Roles.Parent]);
        session.Value.JetonRafraichissement.ShouldNotBeNullOrEmpty();
        _app.Service<SessionsEnMemoire>().Tous.ShouldHaveSingleItem().Utilisateur.ShouldBe(parent.Id);
    }

    [Fact]
    public async Task Les_essais_rates_sont_enregistres_et_bloquent_au_troisieme()
    {
        _app.AjouterParent();
        var envoi = await _app.Envoyer(new DemanderOtpCommand("0197000001"));

        (await _app.Envoyer(new VerifierOtpCommand(envoi.Value.DemandeId, "000000", "tel-1"))).Error.ShouldBe(SessionsErrors.OtpIncorrect);
        (await _app.Envoyer(new VerifierOtpCommand(envoi.Value.DemandeId, "000000", "tel-1"))).Error.ShouldBe(SessionsErrors.OtpIncorrect);
        (await _app.Envoyer(new VerifierOtpCommand(envoi.Value.DemandeId, "000000", "tel-1"))).Error.ShouldBe(SessionsErrors.OtpBloque);
        (await _app.Envoyer(new VerifierOtpCommand(envoi.Value.DemandeId, HacheurDeTest.CodeOtp, "tel-1"))).Error.ShouldBe(SessionsErrors.OtpBloque);

        _app.Service<UniteDeTravailEnMemoire>().Enregistrements.ShouldBe(5);
    }

    [Fact]
    public async Task Le_personnel_se_connecte_par_email_et_mot_de_passe()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        var personnel = _app.AjouterPersonnel();
        personnel.AttribuerRole(Role.Directeur, Portee.DeLEcole(Ecoles.LesEtoiles), _app.Horloge);

        var session = await _app.Envoyer(new SeConnecterParMotDePasseCommand("Awa@LesEtoiles.bj", "Secret-2026", "pc-1"));

        session.Value.Roles.ShouldBe([Roles.Directeur]);
    }

    [Theory]
    [InlineData("awa@lesetoiles.bj", "mauvais")]
    [InlineData("inconnu@lesetoiles.bj", "Secret-2026")]
    [InlineData("pas-un-email", "Secret-2026")]
    public async Task Des_identifiants_faux_donnent_toujours_la_meme_erreur(string email, string motDePasse)
    {
        _app.AjouterPersonnel();

        (await _app.Envoyer(new SeConnecterParMotDePasseCommand(email, motDePasse, "pc-1"))).Error.ShouldBe(IdentiteErrors.IdentifiantsInvalides);
    }

    [Fact]
    public async Task Un_compte_bloque_ne_se_connecte_pas()
    {
        _app.AjouterPersonnel().Bloquer("Départ", _app.Horloge);

        (await _app.Envoyer(new SeConnecterParMotDePasseCommand("awa@lesetoiles.bj", "Secret-2026", "pc-1"))).Error.ShouldBe(IdentiteErrors.CompteBloque);
    }

    [Fact]
    public async Task Un_parent_de_deux_ecoles_choisit_son_ecole_en_rafraichissant()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.AjouterEcole(Ecoles.Autre, "Collège Le Phare");
        var parent = _app.AjouterParent();
        parent.RattacherEnfant(Ecoles.LesEtoiles, Guid.CreateVersion7(), _app.Horloge);
        parent.RattacherEnfant(Ecoles.Autre, Guid.CreateVersion7(), _app.Horloge);
        var session = await Connecter();
        session.EcoleId.ShouldBeNull();
        session.Roles.ShouldBeEmpty();

        var autre = await _app.Envoyer(new RafraichirSessionCommand(session.SessionId, session.JetonRafraichissement, Ecoles.Autre.Value));

        autre.Value.EcoleId.ShouldBe(Ecoles.Autre.Value);
        autre.Value.Roles.ShouldBe([Roles.Parent]);
        autre.Value.JetonRafraichissement.ShouldNotBe(session.JetonRafraichissement);
    }

    [Fact]
    public async Task On_ne_choisit_pas_une_ecole_ou_l_on_n_a_aucun_role()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.AjouterParent().RattacherEnfant(Ecoles.LesEtoiles, Guid.CreateVersion7(), _app.Horloge);
        var session = await Connecter();

        var refus = await _app.Envoyer(new RafraichirSessionCommand(session.SessionId, session.JetonRafraichissement, Ecoles.Autre.Value));

        refus.Error.ShouldBe(IdentiteErrors.EcoleNonAutorisee);
    }

    [Fact]
    public async Task Un_jeton_de_rafraichissement_rejoue_revoque_la_session()
    {
        _app.AjouterParent();
        var session = await Connecter();
        (await _app.Envoyer(new RafraichirSessionCommand(session.SessionId, session.JetonRafraichissement))).IsSuccess.ShouldBeTrue();

        var rejeu = await _app.Envoyer(new RafraichirSessionCommand(session.SessionId, session.JetonRafraichissement));

        rejeu.Error.ShouldBe(SessionsErrors.JetonReutilise);
        _app.Service<SessionsEnMemoire>().Tous.Single().Statut.ShouldBe(StatutSession.Revoquee);
        _app.Publicateur.De<V1.SessionRevoquee>().ShouldHaveSingleItem().SessionId.ShouldBe(session.SessionId);
    }

    [Fact]
    public async Task On_ne_revoque_que_ses_propres_sessions()
    {
        var parent = _app.AjouterParent();
        var session = await Connecter();

        _app.Utilisateur.Devient(null);
        (await _app.Envoyer(new RevoquerSessionCommand(session.SessionId))).Error.ShouldBe(IdentiteErrors.SessionIntrouvable);

        _app.Utilisateur.Id = parent.Id.Value;
        (await _app.Envoyer(new RevoquerSessionCommand(session.SessionId))).IsSuccess.ShouldBeTrue();
        _app.Publicateur.De<V1.SessionRevoquee>().ShouldHaveSingleItem();
    }

    private async Task<Identite.Application.Sessions.SessionOuverte> Connecter()
    {
        var envoi = await _app.Envoyer(new DemanderOtpCommand("0197000001"));
        return (await _app.Envoyer(new VerifierOtpCommand(envoi.Value.DemandeId, HacheurDeTest.CodeOtp, "tel-1"))).Value;
    }
}

using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Testing;
using Identite.Application;
using Identite.Application.Comptes.Commands.DesactiverCompte;
using Identite.Application.Comptes.Commands.ReactiverCompte;
using Identite.Application.Comptes.Commands.ReinitialiserMotDePasse;
using Identite.Application.Sessions;
using Identite.Application.Sessions.Commands.SeConnecterParMotDePasse;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;
using Identite.Tests.Application.Fakes;
using Identite.Tests.Domain.Builders;

namespace Identite.Tests.Application;

public sealed class ComptesGeresTests : IDisposable
{
    private readonly ApplicationDeTest _app = IdentiteDeTest.Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Le_directeur_reinitialise_le_mot_de_passe_et_ferme_les_sessions()
    {
        var personnel = Personnel(Role.Secretaire);
        (await Connexion("Secret-2026")).IsSuccess.ShouldBeTrue();
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);

        var provisoire = (await _app.Envoyer(new ReinitialiserMotDePasseCommand(personnel.Id.Value))).Value;

        provisoire.Length.ShouldBe(19);
        _app.Service<SessionsEnMemoire>().Tous.ShouldAllBe(s => s.Statut == StatutSession.Revoquee);
        _app.Utilisateur.Devient(null);
        (await Connexion("Secret-2026")).Error.ShouldBe(IdentiteErrors.IdentifiantsInvalides);
        (await Connexion(provisoire)).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public async Task Un_compte_desactive_ne_se_connecte_plus_jusqu_a_sa_reactivation()
    {
        var personnel = Personnel(Role.Enseignant);
        (await Connexion("Secret-2026")).IsSuccess.ShouldBeTrue();
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);

        (await _app.Envoyer(new DesactiverCompteCommand(personnel.Id.Value))).IsSuccess.ShouldBeTrue();

        _app.Service<SessionsEnMemoire>().Tous.ShouldAllBe(s => s.Statut == StatutSession.Revoquee);
        (await Connexion("Secret-2026")).Error.ShouldBe(IdentiteErrors.CompteDesactive);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);
        (await _app.Envoyer(new ReactiverCompteCommand(personnel.Id.Value))).IsSuccess.ShouldBeTrue();
        (await Connexion("Secret-2026")).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public async Task L_ecole_ne_gere_ni_un_compte_d_une_autre_ecole_ni_la_direction_ni_le_sien()
    {
        _app.AjouterEcole(Ecoles.Autre, "Collège Le Phare");
        var partage = Personnel(Role.Enseignant);
        partage.AttribuerRole(Role.Enseignant, Portee.DeLEcole(Ecoles.Autre), _app.Horloge);
        var directeur = _app.AjouterPersonnel("dir@lesetoiles.bj");
        directeur.AttribuerRole(Role.Directeur, Portee.DeLEcole(Ecoles.LesEtoiles), _app.Horloge);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);
        _app.Utilisateur.Id = directeur.Id.Value;

        (await _app.Envoyer(new DesactiverCompteCommand(partage.Id.Value))).Error.ShouldBe(IdentiteErrors.CompteDAutreEcole);
        (await _app.Envoyer(new DesactiverCompteCommand(directeur.Id.Value))).Error.ShouldBe(IdentiteErrors.PropreCompte);
        var autreDirecteur = _app.AjouterPersonnel("dir2@lesetoiles.bj");
        autreDirecteur.AttribuerRole(Role.Directeur, Portee.DeLEcole(Ecoles.LesEtoiles), _app.Horloge);
        (await _app.Envoyer(new ReinitialiserMotDePasseCommand(autreDirecteur.Id.Value))).Error.ShouldBe(IdentiteErrors.CompteDeDirection);
    }

    private Utilisateur Personnel(Role role)
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        var personnel = _app.AjouterPersonnel();
        personnel.AttribuerRole(role, Portee.DeLEcole(Ecoles.LesEtoiles), _app.Horloge);
        return personnel;
    }

    private async Task<Result<SessionOuverte>> Connexion(string motDePasse)
    {
        _app.Utilisateur.Devient(null);
        return await _app.Envoyer(new SeConnecterParMotDePasseCommand("awa@lesetoiles.bj", motDePasse, "pc-1"));
    }
}

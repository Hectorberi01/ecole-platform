using BuildingBlocks.Application.Concurrence;
using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Domain;
using Identite.Application.Abstractions;
using Identite.Application.Comptes.Queries.ListerInterlocuteurs;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;
using Identite.Domain.Tenants;
using Identite.Infrastructure.Persistence;
using Identite.Tests.Api;
using Identite.Tests.Domain.Builders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Identite.Tests.Infrastructure;

/// <summary>Dépôts, lecteur et hacheur sur SQL Server réel (Testcontainers).</summary>
public sealed class PersistanceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static readonly Microsoft.Extensions.Time.Testing.FakeTimeProvider Horloge = Temps.Au(2026, 9, 1);

    [Fact]
    public async Task Un_utilisateur_est_relu_avec_ses_roles_et_ses_enfants()
    {
        var ecole = await CreerEcoleAsync();
        var eleve = Guid.CreateVersion7();
        var utilisateur = Utilisateur.CreerAvecTelephone(NomAffiche.Depuis("Koffi Tuteur").Value, Telephone.Depuis(NouveauTelephone()).Value, Horloge);
        utilisateur.AttribuerRole(Role.Parent, Portee.DeLEcole(ecole), Horloge).IsSuccess.ShouldBeTrue();
        utilisateur.RattacherEnfant(ecole, eleve, Horloge).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(s => s.GetRequiredService<IUtilisateurRepository>().Add(utilisateur));

        await using var scope = factory.Services.CreateAsyncScope();
        var depot = scope.ServiceProvider.GetRequiredService<IUtilisateurRepository>();
        var relu = await depot.ParTelephoneAsync(utilisateur.Telephone!, Ct);

        relu.ShouldNotBeNull();
        relu.Attributions.Single().Role.ShouldBe(Role.Parent);
        relu.Attributions.Single().Portee.ShouldBe(Portee.DeLEcole(ecole));
        relu.Enfants.Single().Eleve.ShouldBe(eleve);
        (await depot.TuteursDeAsync(ecole, eleve, Ct)).Select(u => u.Id).ShouldBe([utilisateur.Id]);
    }

    [Fact]
    public async Task Deux_comptes_ne_partagent_pas_un_telephone()
    {
        var telephone = NouveauTelephone();
        await EnregistrerAsync(s => s.GetRequiredService<IUtilisateurRepository>().Add(
            Utilisateur.CreerAvecTelephone(NomAffiche.Depuis("Premier").Value, Telephone.Depuis(telephone).Value, Horloge)));

        await Should.ThrowAsync<DbUpdateException>(() => EnregistrerAsync(s => s.GetRequiredService<IUtilisateurRepository>().Add(
            Utilisateur.CreerAvecTelephone(NomAffiche.Depuis("Second").Value, Telephone.Depuis(telephone).Value, Horloge))));
    }

    [Fact]
    public async Task Une_ecriture_concurrente_est_refusee_par_la_version_de_ligne()
    {
        var utilisateur = Utilisateur.CreerAvecTelephone(NomAffiche.Depuis("Concurrent").Value, Telephone.Depuis(NouveauTelephone()).Value, Horloge);
        await EnregistrerAsync(s => s.GetRequiredService<IUtilisateurRepository>().Add(utilisateur));

        await using var a = factory.Services.CreateAsyncScope();
        await using var b = factory.Services.CreateAsyncScope();
        var copieA = await a.ServiceProvider.GetRequiredService<IUtilisateurRepository>().GetAsync(utilisateur.Id, Ct);
        var copieB = await b.ServiceProvider.GetRequiredService<IUtilisateurRepository>().GetAsync(utilisateur.Id, Ct);
        copieA!.Bloquer("fraude", Horloge).IsSuccess.ShouldBeTrue();
        copieB!.Bloquer("doublon", Horloge).IsSuccess.ShouldBeTrue();
        await a.ServiceProvider.GetRequiredService<IdentiteDbContext>().SaveChangesAsync(Ct);

        await Should.ThrowAsync<ConflitDeVersionException>(() => b.ServiceProvider.GetRequiredService<IdentiteDbContext>().SaveChangesAsync(Ct));
    }

    [Fact]
    public async Task Les_demandes_otp_recentes_sont_comptees()
    {
        var telephone = Telephone.Depuis(NouveauTelephone()).Value;
        var code = CodeOtpHache.Depuis(new string('c', 64)).Value;
        await EnregistrerAsync(s => s.GetRequiredService<IDemandeOtpRepository>().Add(DemandeOtp.Demander(telephone, code, 0, Horloge).Value));

        await using var scope = factory.Services.CreateAsyncScope();
        var depot = scope.ServiceProvider.GetRequiredService<IDemandeOtpRepository>();

        (await depot.CompterDepuisAsync(telephone, Horloge.GetUtcNow().AddMinutes(-15), Ct)).ShouldBe(1);
        (await depot.CompterDepuisAsync(telephone, Horloge.GetUtcNow().AddMinutes(1), Ct)).ShouldBe(0);
    }

    [Fact]
    public async Task Une_session_est_relue_avec_son_appareil()
    {
        var session = Session.Ouvrir(UtilisateurId.Nouveau(), RefreshTokenHache.Depuis(Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N")).Value,
            Appareil.Depuis("iphone-15", "iPhone de Koffi").Value, Horloge);
        await EnregistrerAsync(s => s.GetRequiredService<ISessionRepository>().Add(session));

        await using var scope = factory.Services.CreateAsyncScope();
        var relue = await scope.ServiceProvider.GetRequiredService<ISessionRepository>().GetAsync(session.Id, Ct);

        relue.ShouldNotBeNull();
        relue.Appareil.ShouldBe(session.Appareil);
    }

    [Fact]
    public async Task Le_lecteur_liste_les_contextes_et_les_utilisateurs_de_l_ecole()
    {
        var ecole = await CreerEcoleAsync();
        var directrice = Utilisateur.CreerAvecEmail(NomAffiche.Depuis("Awa Directrice").Value, Email.Depuis($"{Guid.NewGuid():N}@ecole.bj").Value,
            UtilisateurBuilder.Hache, null, Horloge);
        directrice.AttribuerRole(Role.Directeur, Portee.DeLEcole(ecole), Horloge).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(s => s.GetRequiredService<IUtilisateurRepository>().Add(directrice));

        await using var scope = factory.Services.CreateAsyncScope();
        var lecteur = scope.ServiceProvider.GetRequiredService<ILecteurIdentite>();

        var contexte = (await lecteur.ContextesAsync(directrice.Id.Value, Ct)).ShouldHaveSingleItem();
        contexte.EcoleId.ShouldBe(ecole.Value);
        contexte.Roles.ShouldBe(["directeur"]);
        var page = await lecteur.UtilisateursEcoleAsync(ecole.Value, "awa", null, new Pagination(), Ct);
        page.Total.ShouldBe(1);
        page.Elements.Single().Nom.ShouldBe("Awa Directrice");
        (await lecteur.InterlocuteursAsync(ecole.Value, Ct)).ShouldHaveSingleItem().ShouldBe(new InterlocuteurDto(directrice.Id.Value, "Awa Directrice", "directeur"));
    }

    [Fact]
    public void Le_hacheur_verifie_un_mot_de_passe_et_derive_une_empreinte_stable()
    {
        var hacheur = factory.Services.GetRequiredService<IHacheurSecret>();

        var hache = hacheur.HacherMotDePasse("Ecole#2026!");

        hacheur.VerifierMotDePasse("Ecole#2026!", MotDePasseHache.Depuis(hache).Value).ShouldBeTrue();
        hacheur.VerifierMotDePasse("autre", MotDePasseHache.Depuis(hache).Value).ShouldBeFalse();
        hacheur.Empreinte("123456").ShouldBe(hacheur.Empreinte("123456"));
        hacheur.GenererCodeOtp().ShouldMatch("^[0-9]{6}$");
    }

    private async Task<EcoleId> CreerEcoleAsync()
    {
        var ecole = Ecole.Creer(new EcoleId(Guid.CreateVersion7()), NomEcole.Depuis("Les Étoiles").Value, null, ParametresEcole.ParDefaut, Horloge);
        await EnregistrerAsync(s => s.GetRequiredService<IEcoleRepository>().Add(ecole));
        return ecole.Id;
    }

    private async Task EnregistrerAsync(Action<IServiceProvider> ajouter)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        ajouter(scope.ServiceProvider);
        await scope.ServiceProvider.GetRequiredService<IdentiteDbContext>().SaveChangesAsync(Ct);
    }

    private static string NouveauTelephone() => "01" + Random.Shared.Next(90000000, 99999999).ToString(System.Globalization.CultureInfo.InvariantCulture);
}

using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Communication.Contracts.V1;
using Plateforme.Application;
using Plateforme.Application.CreditsSms.Commands.AcheterPackSms;
using Plateforme.Application.FacturationSaas.Queries.ObtenirConsommation;
using Plateforme.Application.Support.Commands.AccorderAccesAssistance;
using Plateforme.Application.Support.Commands.OuvrirTicket;
using Plateforme.Application.Support.Commands.RevoquerAcces;
using Plateforme.Domain.EcolesClientes;
using Plateforme.Tests.Application.Fakes;
using Scolarite.Contracts.V1;
using V1 = Plateforme.Contracts.V1;

namespace Plateforme.Tests.Application;

public sealed class SmsEtSupportTests : IDisposable
{
    private readonly ApplicationDeTest _app = PlateformeDeTest.Creer();
    private readonly Guid _ecole;

    public SmsEtSupportTests()
    {
        var ecole = EcoleCliente.Creer("Les Étoiles", Ville.Depuis("Cotonou", "BJ").Value, "Hector", "Fondateur", "0197000001", _app.Horloge).Value;
        _app.Service<EcolesClientesEnMemoire>().Add(ecole);
        _ecole = ecole.Id.Value;
    }

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Les_sms_envoyes_sont_debites_une_seule_fois_par_notification()
    {
        await Acheter(100);
        var notification = new NotificationEnvoyee(Guid.CreateVersion7(), "Sms", 2, PlateformeDeTest.Maintenant);

        await Recevoir(notification);
        await Recevoir(notification);
        await Recevoir(new NotificationEnvoyee(Guid.CreateVersion7(), "Push", 0, PlateformeDeTest.Maintenant));

        _app.Service<PortefeuillesEnMemoire>().Tous.Single().Solde.Valeur.ShouldBe(98);
    }

    [Fact]
    public async Task Seuls_les_segments_imputes_aux_achats_sont_debites()
    {
        await Acheter(100);

        await Recevoir(new NotificationEnvoyee(Guid.CreateVersion7(), "Sms", 3, PlateformeDeTest.Maintenant, SegmentsAchetes: 0));
        await Recevoir(new NotificationEnvoyee(Guid.CreateVersion7(), "Sms", 3, PlateformeDeTest.Maintenant, SegmentsAchetes: 2));

        _app.Service<PortefeuillesEnMemoire>().Tous.Single().Solde.Valeur.ShouldBe(98);
    }

    [Fact]
    public async Task Un_sms_sans_credit_achete_releve_du_quota_de_l_offre()
    {
        await Acheter(1);

        await Recevoir(new NotificationEnvoyee(Guid.CreateVersion7(), "Sms", 3, PlateformeDeTest.Maintenant));

        _app.Service<PortefeuillesEnMemoire>().Tous.Single().Solde.Valeur.ShouldBe(1);
    }

    [Fact]
    public async Task L_achat_d_un_pack_recharge_le_quota_de_communication()
    {
        await Acheter(500);

        _app.Publicateur.De<V1.CreditsSmsAchetes>().ShouldHaveSingleItem().Solde.ShouldBe(500);
    }

    [Fact]
    public async Task Les_eleves_inscrits_puis_transferes_forment_l_effectif_facture()
    {
        var annee = Guid.CreateVersion7();
        var parti = Guid.CreateVersion7();
        var inscrit = new EleveInscrit(parti, Guid.CreateVersion7(), Guid.CreateVersion7(), annee, false, PlateformeDeTest.Maintenant);
        await Recevoir(inscrit);
        await Recevoir(inscrit);
        await Recevoir(inscrit with { EleveId = Guid.CreateVersion7() });

        await Recevoir(new EleveTransfere(Guid.CreateVersion7(), Guid.CreateVersion7(), _ecole, parti, PlateformeDeTest.Maintenant));

        _app.Utilisateur.Devient(_ecole, Roles.Directeur);
        (await _app.Envoyer(new ObtenirConsommationQuery())).Value.ElevesFactures.ShouldBe(1);
    }

    [Fact]
    public async Task Un_eleve_reinscrit_est_facture_pour_la_nouvelle_annee()
    {
        var premiere = Guid.CreateVersion7();
        var seconde = Guid.CreateVersion7();
        var eleve = Guid.CreateVersion7();
        await Recevoir(new EleveInscrit(eleve, Guid.CreateVersion7(), Guid.CreateVersion7(), premiere, false, PlateformeDeTest.Maintenant));
        var reinscrit = new EleveReinscrit(eleve, Guid.CreateVersion7(), Guid.CreateVersion7(), seconde, PlateformeDeTest.Maintenant);
        await Recevoir(reinscrit);
        await Recevoir(reinscrit);

        var effectifs = _app.Service<EffectifsEnMemoire>();
        (await effectifs.GetAsync(new EcoleId(_ecole), seconde, CancellationToken.None))!.Eleves.ShouldBe([eleve]);
        (await effectifs.GetAsync(new EcoleId(_ecole), premiere, CancellationToken.None))!.Nombre.ShouldBe(1);
    }

    [Fact]
    public async Task L_effectif_constate_par_scolarite_corrige_l_effectif_facture()
    {
        var annee = Guid.CreateVersion7();
        var compte = Guid.CreateVersion7();
        var parti = Guid.CreateVersion7();
        var inscrit = new EleveInscrit(compte, Guid.CreateVersion7(), Guid.CreateVersion7(), annee, false, PlateformeDeTest.Maintenant);
        await Recevoir(inscrit);
        await Recevoir(inscrit with { EleveId = parti });

        // EleveInscrit d'un élève et EleveTransfere de l'autre perdus.
        var constat = new EffectifConstate(annee, [compte, Guid.CreateVersion7(), Guid.CreateVersion7()], [parti], PlateformeDeTest.Maintenant);
        await Recevoir(constat);
        await Recevoir(constat);

        _app.Utilisateur.Devient(_ecole, Roles.Directeur);
        (await _app.Envoyer(new ObtenirConsommationQuery())).Value.ElevesFactures.ShouldBe(3);
    }

    [Fact]
    public async Task L_administrateur_accorde_puis_revoque_un_acces_lie_au_ticket_de_l_ecole()
    {
        _app.Utilisateur.Devient(_ecole, Roles.Directeur);
        var ticket = (await _app.Envoyer(new OuvrirTicketCommand("Bulletins", "Les moyennes ne s'affichent pas."))).Value;

        _app.Utilisateur.Devient(null, Roles.AdminPlateforme);
        var acces = await _app.Envoyer(new AccorderAccesAssistanceCommand(_ecole, Guid.CreateVersion7(), ticket, "Vérifier le calcul des moyennes", TimeSpan.FromHours(2)));
        (await _app.Envoyer(new RevoquerAccesCommand(acces.Value))).IsSuccess.ShouldBeTrue();

        _app.Publicateur.De<V1.AccesAssistanceAccorde>().ShouldHaveSingleItem().EcoleId.ShouldBe(_ecole);
        _app.Publicateur.De<V1.AccesAssistanceRevoque>().ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Un_ticket_d_une_autre_ecole_ne_justifie_pas_un_acces()
    {
        _app.Utilisateur.Devient(_ecole, Roles.Directeur);
        var ticket = (await _app.Envoyer(new OuvrirTicketCommand("Bulletins", "Problème"))).Value;

        _app.Utilisateur.Devient(null, Roles.AdminPlateforme);
        var refus = await _app.Envoyer(new AccorderAccesAssistanceCommand(Guid.CreateVersion7(), Guid.CreateVersion7(), ticket, "Vérifier le calcul des moyennes", TimeSpan.FromHours(2)));

        refus.Error.ShouldBe(PlateformeErrors.TicketIntrouvable);
    }

    private async Task Acheter(int credits)
    {
        _app.Utilisateur.Devient(_ecole, Roles.Directeur);
        (await _app.Envoyer(new AcheterPackSmsCommand(credits, credits * 15L))).IsSuccess.ShouldBeTrue();
    }

    private async Task Recevoir<T>(T evenement)
    {
        _app.Utilisateur.DevientSysteme(_ecole);
        var contexte = new IntegrationEventContext(Guid.CreateVersion7(), typeof(T).Name, 1, DateTime.UtcNow, _ecole, "test", "correlation");
        await _app.Service<IIntegrationEventHandler<T>>().HandleAsync(evenement, contexte, CancellationToken.None);
        await _app.Service<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);
    }
}

using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Plateforme.Application.Abonnements.Commands.ActiverAbonnement;
using Plateforme.Application.Abonnements.Commands.SuspendreAbonnement;
using Plateforme.Application.Echanges;
using Plateforme.Application.EcolesClientes.Commands.CreerEcoleCliente;
using Plateforme.Application.EcolesClientes.Commands.DemarrerEssai;
using Plateforme.Application.EcolesClientes.Commands.SuspendreEssaisExpires;
using Plateforme.Application.EcolesClientes.Queries.ListerEcolesClientes;
using Plateforme.Application.FacturationSaas.Commands.CompterEleveFacture;
using Plateforme.Application.FacturationSaas.Commands.DetecterFacturesSaasEnRetard;
using Plateforme.Application.FacturationSaas.Commands.EmettreFacturesSaas;
using Plateforme.Application.FacturationSaas.Commands.EnregistrerPaiementFactureSaas;
using Plateforme.Application.FacturationSaas.Queries.TelechargerFactureSaas;
using Plateforme.Application;
using Plateforme.Tests.Application.Fakes;
using V1 = Plateforme.Contracts.V1;

namespace Plateforme.Tests.Application;

public sealed class CycleCommercialTests : IDisposable
{
    private static readonly Guid Annee = Guid.CreateVersion7();

    private readonly ApplicationDeTest _app = PlateformeDeTest.Creer();

    public CycleCommercialTests() => _app.Utilisateur.Devient(null, Roles.AdminPlateforme);

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Un_prospect_en_essai_est_provisionne_puis_garde_ses_donnees_a_l_abonnement()
    {
        var ecole = await NouvelleEcole();
        _app.Publicateur.Publies.ShouldBeEmpty();

        (await _app.Envoyer(new DemarrerEssaiCommand(ecole))).IsSuccess.ShouldBeTrue();
        _app.Publicateur.De<V1.EcoleProvisionnee>().ShouldHaveSingleItem().EcoleId.ShouldBe(ecole);

        var offre = _app.AjouterOffre();
        (await _app.Envoyer(new ActiverAbonnementCommand(ecole, offre.Id.Value, new DateOnly(2026, 9, 1)))).IsSuccess.ShouldBeTrue();

        _app.Publicateur.De<V1.EcoleProvisionnee>().ShouldHaveSingleItem();
        var active = _app.Publicateur.De<V1.AbonnementActive>().ShouldHaveSingleItem();
        active.PrixParEleve.ShouldBe(3_000);
        active.QuotaSmsMensuel.ShouldBe(500);
        _app.Service<PortefeuillesEnMemoire>().Tous.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Un_deuxieme_abonnement_en_cours_est_refuse()
    {
        var ecole = await NouvelleEcole();
        var offre = _app.AjouterOffre();
        await _app.Envoyer(new ActiverAbonnementCommand(ecole, offre.Id.Value, new DateOnly(2026, 9, 1)));

        (await _app.Envoyer(new ActiverAbonnementCommand(ecole, offre.Id.Value, new DateOnly(2026, 9, 1)))).Error.ShouldBe(PlateformeErrors.AbonnementEnCours);
    }

    [Fact]
    public async Task La_facture_annuelle_porte_sur_les_eleves_inscrits_et_n_est_emise_qu_une_fois()
    {
        var ecole = await EcoleAbonnee();
        _app.Utilisateur.DevientSysteme(null);
        for (var i = 0; i < 3; i++)
        {
            await _app.Envoyer(new CompterEleveFactureCommand(ecole, Annee, Guid.CreateVersion7()));
        }

        (await _app.Envoyer(new EmettreFacturesSaasCommand(new DateOnly(2026, 10, 31)))).Value.ShouldBe(1);
        (await _app.Envoyer(new EmettreFacturesSaasCommand(new DateOnly(2026, 11, 30)))).Value.ShouldBe(0);

        var facture = _app.Publicateur.De<V1.FactureSaasEmise>().ShouldHaveSingleItem();
        facture.Montant.ShouldBe(9_000);
        facture.Numero.ShouldBe("FAC-2026-00001");
        facture.Echeance.ShouldBe(new DateOnly(2026, 11, 30));
    }

    [Fact]
    public async Task Sans_eleve_inscrit_la_facture_attend()
    {
        await EcoleAbonnee();
        _app.Utilisateur.DevientSysteme(null);

        (await _app.Envoyer(new EmettreFacturesSaasCommand(new DateOnly(2026, 10, 31)))).Value.ShouldBe(0);
    }

    [Fact]
    public async Task Payer_la_facture_reactive_l_ecole_suspendue()
    {
        var ecole = await EcoleAbonnee();
        _app.Utilisateur.DevientSysteme(null);
        await _app.Envoyer(new CompterEleveFactureCommand(ecole, Annee, Guid.CreateVersion7()));
        await _app.Envoyer(new EmettreFacturesSaasCommand(new DateOnly(2026, 10, 31)));
        _app.Utilisateur.Devient(null, Roles.AdminPlateforme);
        (await _app.Envoyer(new SuspendreAbonnementCommand(ecole, "Facture impayée"))).IsSuccess.ShouldBeTrue();
        _app.Publicateur.De<V1.EcoleSuspendue>().ShouldHaveSingleItem();
        var facture = _app.Service<FacturesEnMemoire>().Tous.Single();

        (await _app.Envoyer(new EnregistrerPaiementFactureSaasCommand(facture.Id.Value, 1_000))).IsSuccess.ShouldBeTrue();
        _app.Publicateur.De<V1.EcoleReactivee>().ShouldBeEmpty();
        (await _app.Envoyer(new EnregistrerPaiementFactureSaasCommand(facture.Id.Value, 2_000))).IsSuccess.ShouldBeTrue();

        _app.Publicateur.De<V1.FactureSaasPayee>().ShouldHaveSingleItem();
        _app.Publicateur.De<V1.EcoleReactivee>().ShouldHaveSingleItem();
    }

    [Fact]
    public async Task La_direction_telecharge_le_pdf_de_sa_facture_seulement()
    {
        var ecole = await EcoleAbonnee();
        _app.Utilisateur.DevientSysteme(null);
        await _app.Envoyer(new CompterEleveFactureCommand(ecole, Annee, Guid.CreateVersion7()));
        await _app.Envoyer(new EmettreFacturesSaasCommand(new DateOnly(2026, 10, 31)));
        var facture = _app.Service<FacturesEnMemoire>().Tous.Single().Id.Value;

        _app.Utilisateur.Devient(ecole, Roles.Directeur);
        var fichier = await _app.Envoyer(new TelechargerFactureSaasQuery(facture));
        fichier.Value.Nom.ShouldBe("FAC-2026-00001.pdf");
        _app.Service<GenerateurPdfDeTest>().Rendus.ShouldHaveSingleItem().Gabarit.ShouldBe(TelechargerFactureSaasQuery.Gabarit);

        _app.Utilisateur.Devient(Guid.CreateVersion7(), Roles.Directeur);
        (await _app.Envoyer(new TelechargerFactureSaasQuery(facture))).Error.ShouldBe(PlateformeErrors.FactureIntrouvable);
    }

    [Fact]
    public async Task La_liste_des_ecoles_clientes_filtre_par_statut()
    {
        await NouvelleEcole();
        var enEssai = await NouvelleEcole("Collège Le Phare");
        await _app.Envoyer(new DemarrerEssaiCommand(enEssai));

        var page = (await _app.Envoyer(new ListerEcolesClientesQuery(new Pagination(), StatutEcoleClienteDto.EnEssai))).Value;

        page.Elements.ShouldHaveSingleItem().Nom.ShouldBe("Collège Le Phare");
    }

    [Fact]
    public async Task Seul_l_administrateur_plateforme_gere_les_ecoles_clientes()
    {
        _app.Utilisateur.Devient(Guid.CreateVersion7(), Roles.Fondateur);

        await Should.ThrowAsync<AccesRefuseException>(() => _app.Envoyer(new CreerEcoleClienteCommand("Les Étoiles", "Calavi", "BJ", "Hector", "Fondateur", "0197000001")));
    }

    private async Task<Guid> NouvelleEcole(string nom = "Les Étoiles") =>
        (await _app.Envoyer(new CreerEcoleClienteCommand(nom, "Abomey-Calavi", "BJ", "Hector Adjakpa", "Fondateur", "0197000001"))).Value;

    private async Task<Guid> EcoleAbonnee()
    {
        var ecole = await NouvelleEcole();
        var offre = _app.AjouterOffre();
        await _app.Envoyer(new ActiverAbonnementCommand(ecole, offre.Id.Value, new DateOnly(2026, 9, 1)));
        return ecole;
    }

    [Fact]
    public async Task Une_facture_echue_passe_en_retard_une_seule_fois()
    {
        var ecole = await EcoleAbonnee();
        _app.Utilisateur.DevientSysteme(null);
        await _app.Envoyer(new CompterEleveFactureCommand(ecole, Annee, Guid.CreateVersion7()));
        await _app.Envoyer(new EmettreFacturesSaasCommand(new DateOnly(2026, 10, 31)));

        (await _app.Envoyer(new DetecterFacturesSaasEnRetardCommand(new DateOnly(2026, 11, 30)))).Value.ShouldBe(0);
        _app.Horloge.SetUtcNow(new DateTimeOffset(2026, 12, 2, 6, 0, 0, TimeSpan.Zero));
        (await _app.Envoyer(new DetecterFacturesSaasEnRetardCommand(new DateOnly(2026, 12, 2)))).Value.ShouldBe(1);
        (await _app.Envoyer(new DetecterFacturesSaasEnRetardCommand(new DateOnly(2026, 12, 3)))).Value.ShouldBe(0);

        _app.Publicateur.De<V1.FactureSaasEnRetard>().ShouldHaveSingleItem().EcoleId.ShouldBe(ecole);
    }

    [Fact]
    public async Task Un_essai_termine_sans_abonnement_suspend_l_ecole()
    {
        var ecole = await NouvelleEcole();
        await _app.Envoyer(new DemarrerEssaiCommand(ecole, 10));
        _app.Utilisateur.DevientSysteme(null);
        var debut = DateOnly.FromDateTime(_app.Horloge.GetUtcNow().UtcDateTime);

        (await _app.Envoyer(new SuspendreEssaisExpiresCommand(debut.AddDays(10)))).Value.ShouldBe(0);
        (await _app.Envoyer(new SuspendreEssaisExpiresCommand(debut.AddDays(11)))).Value.ShouldBe(1);

        _app.Publicateur.De<V1.EcoleSuspendue>().ShouldHaveSingleItem().EcoleId.ShouldBe(ecole);
    }
}

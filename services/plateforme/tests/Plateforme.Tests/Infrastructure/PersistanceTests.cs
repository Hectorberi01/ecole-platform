using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Abonnements;
using Plateforme.Domain.CreditsSms;
using Plateforme.Domain.EcolesClientes;
using Plateforme.Domain.FacturationSaas;
using Plateforme.Domain.Support;
using Plateforme.Infrastructure.Persistence;
using Plateforme.Tests.Api;
using Plateforme.Tests.Domain.Builders;

namespace Plateforme.Tests.Infrastructure;

/// <summary>Dépôts, lecteur SQL et journal des accès sur SQL Server réel (Testcontainers).</summary>
public sealed class PersistanceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly FakeTimeProvider _horloge = Temps.Au(2026, 9, 1);

    [Fact]
    public async Task Une_ecole_cliente_est_listee_avec_son_offre_et_son_effectif()
    {
        var nom = $"Collège {Guid.NewGuid():N}";
        var ecole = EcoleCliente.Creer(nom, Ville.Depuis("Cotonou", "BJ").Value, "Awa", "Directrice", "0197000001", _horloge).Value;
        ecole.AjouterContact("Koffi", "Intendant", "0197000002").IsSuccess.ShouldBeTrue();
        var offre = Offre.Creer($"Offre {Guid.NewGuid():N}", PrixParEleve.Depuis(Money.FromXof(500)).Value, QuotaSmsInclus.Depuis(200).Value).Value;
        var abonnement = Abonnement.Souscrire(ecole.Id, offre, PeriodeAbonnement.UnAn(new DateOnly(2026, 9, 1)), _horloge).Value;
        var effectif = EffectifFacture.Ouvrir(ecole.Id, Guid.CreateVersion7(), _horloge);
        effectif.Ajouter(Guid.CreateVersion7());
        effectif.Ajouter(Guid.CreateVersion7());
        await EnregistrerAsync(s =>
        {
            s.GetRequiredService<IEcoleClienteRepository>().Add(ecole);
            s.GetRequiredService<IOffreRepository>().Add(offre);
            s.GetRequiredService<IAbonnementRepository>().Add(abonnement);
            s.GetRequiredService<IEffectifFactureRepository>().Add(effectif);
        });

        await using var scope = factory.Services.CreateAsyncScope();
        var relue = await scope.ServiceProvider.GetRequiredService<IEcoleClienteRepository>().GetAsync(ecole.Id, Ct);
        var page = await scope.ServiceProvider.GetRequiredService<ILecteurPlateforme>().EcolesClientesAsync(null, nom, new Pagination(), Ct);

        relue!.Contacts.Count.ShouldBe(2);
        relue.Ville.ShouldBe(ecole.Ville);
        var ligne = page.Elements.ShouldHaveSingleItem();
        ligne.Offre.ShouldBe(offre.Nom);
        ligne.ElevesFactures.ShouldBe(2);
        (await scope.ServiceProvider.GetRequiredService<IAbonnementRepository>().EnCoursAsync(ecole.Id, Ct))!.Id.ShouldBe(abonnement.Id);
        (await scope.ServiceProvider.GetRequiredService<IAbonnementRepository>().AFacturerAsync(new DateOnly(2026, 9, 2), Ct)).ShouldContain(a => a.Id == abonnement.Id);
    }

    [Fact]
    public async Task Le_catalogue_relit_les_offres_et_leur_prix()
    {
        var offre = Offre.Creer($"Offre {Guid.NewGuid():N}", PrixParEleve.Depuis(Money.FromXof(450)).Value, QuotaSmsInclus.Depuis(300).Value).Value;
        await EnregistrerAsync(s => s.GetRequiredService<IOffreRepository>().Add(offre));

        await using var scope = factory.Services.CreateAsyncScope();
        var catalogue = await scope.ServiceProvider.GetRequiredService<ILecteurPlateforme>().OffresAsync(Ct);
        var relue = await scope.ServiceProvider.GetRequiredService<IOffreRepository>().ParNomAsync(offre.Nom, Ct);

        catalogue.ShouldContain(o => o.Id == offre.Id.Value && o.PrixParEleve == 450 && o.Devise == "XOF" && o.QuotaSmsMensuel == 300 && o.EstProposee);
        relue!.Id.ShouldBe(offre.Id);
    }

    [Fact]
    public async Task Les_numeros_de_facture_se_suivent_par_annee()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var depot = scope.ServiceProvider.GetRequiredService<IFactureSaasRepository>();

        var premier = await depot.ProchaineSequenceAsync(2031, Ct);
        var second = await depot.ProchaineSequenceAsync(2031, Ct);

        second.ShouldBe(premier + 1);
        (await depot.ProchaineSequenceAsync(2032, Ct)).ShouldBe(1);
    }

    [Fact]
    public async Task La_consommation_cumule_reste_du_et_sms_du_mois()
    {
        var ecole = EcoleCliente.Creer($"Lycée {Guid.NewGuid():N}", Ville.Depuis("Porto-Novo", "BJ").Value, "Awa", "Directrice", "0197000001", _horloge).Value;
        var facture = FactureSaas.Creer(ecole.Id, NumeroFacture.Generer(2026, Random.Shared.Next(1000, 999999)));
        facture.AjouterLigne("Abonnement", 10, Money.FromXof(500)).IsSuccess.ShouldBeTrue();
        facture.Emettre(new DateOnly(2026, 10, 1), _horloge).IsSuccess.ShouldBeTrue();
        facture.EnregistrerPaiement(Money.FromXof(1000), _horloge).IsSuccess.ShouldBeTrue();
        facture.AccorderAvoir(Money.FromXof(500), "Geste commercial", _horloge).IsSuccess.ShouldBeTrue();
        var portefeuille = PortefeuilleSms.Ouvrir(ecole.Id, SeuilAlerte.ParDefaut);
        portefeuille.Acheter(100, Money.FromXof(2000), _horloge).IsSuccess.ShouldBeTrue();
        portefeuille.Debiter(3, Guid.CreateVersion7(), _horloge).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(s =>
        {
            s.GetRequiredService<IEcoleClienteRepository>().Add(ecole);
            s.GetRequiredService<IFactureSaasRepository>().Add(facture);
            s.GetRequiredService<IPortefeuilleSmsRepository>().Add(portefeuille);
        });

        await using var scope = factory.Services.CreateAsyncScope();
        var relue = await scope.ServiceProvider.GetRequiredService<IFactureSaasRepository>().GetAsync(facture.Id, Ct);
        var consommation = await scope.ServiceProvider.GetRequiredService<ILecteurPlateforme>().ConsommationAsync(ecole.Id.Value, new DateOnly(2026, 9, 1), Ct);

        relue!.ResteDu.ShouldBe(Money.FromXof(3500));
        consommation.ResteDu.ShouldBe(3500);
        consommation.SoldeSms.ShouldBe(97);
        consommation.SmsDuMois.ShouldBe(3);
        consommation.PrixParEleve.ShouldBeNull();
    }

    [Fact]
    public async Task Un_acces_d_assistance_se_revoque_mais_ne_se_reecrit_pas()
    {
        var acces = AccesAssistance.Accorder(new EcoleId(Guid.CreateVersion7()), Guid.CreateVersion7(), null,
            MotifAcces.Depuis("Diagnostic des bulletins").Value, FenetreAcces.Depuis(_horloge.GetUtcNow(), TimeSpan.FromHours(1)).Value, _horloge);
        await EnregistrerAsync(s => s.GetRequiredService<IAccesAssistanceRepository>().Add(acces));

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var relu = await scope.ServiceProvider.GetRequiredService<IAccesAssistanceRepository>().GetAsync(acces.Id, Ct);
            relu!.Revoquer(_horloge).IsSuccess.ShouldBeTrue();
            await scope.ServiceProvider.GetRequiredService<PlateformeDbContext>().SaveChangesAsync(Ct);
        }

        await using var autre = factory.Services.CreateAsyncScope();
        var db = autre.ServiceProvider.GetRequiredService<PlateformeDbContext>();
        (await db.Set<AccesAssistance>().AsNoTracking().SingleAsync(a => a.Id == acces.Id, Ct)).Statut.ShouldBe(StatutAcces.Revoque);
        await Should.ThrowAsync<Microsoft.Data.SqlClient.SqlException>(() =>
            db.Database.ExecuteSqlAsync($"UPDATE acces_assistance SET motif = 'réécrit' WHERE id = {acces.Id.Value}", Ct));
    }

    private async Task EnregistrerAsync(Action<IServiceProvider> ajouter)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        ajouter(scope.ServiceProvider);
        await scope.ServiceProvider.GetRequiredService<PlateformeDbContext>().SaveChangesAsync(Ct);
    }
}

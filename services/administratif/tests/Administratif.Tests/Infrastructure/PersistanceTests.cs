using Administratif.Application.Abstractions;
using Administratif.Domain.Archives;
using Administratif.Domain.Documents;
using Administratif.Domain.Examens;
using Administratif.Infrastructure.Persistence;
using Administratif.Tests.Api;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Scolarite.Contracts.V1;

namespace Administratif.Tests.Infrastructure;

/// <summary>Documents figés, vérification publique, examens, archives et données d'élève sur SQL Server réel (Testcontainers).</summary>
public sealed class PersistanceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly FakeTimeProvider _horloge = new(new DateTimeOffset(2026, 10, 15, 8, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task Un_document_delivre_garde_son_contenu_fige_et_se_verifie_sans_ecole()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        Document document;
        await using (var scope = Scope(ecole))
        {
            var depot = scope.ServiceProvider.GetRequiredService<IDocumentRepository>();
            var sequences = scope.ServiceProvider.GetRequiredService<ISequenceDocuments>();
            var sequence = await sequences.ProchaineAsync(TypeDocument.CertificatScolarite, 2026, Ct);
            sequence.ShouldBe(1);
            var contenu = ContenuFige.Depuis([new("Nom", "HOUNGBÉDJI"), new("Prenoms", "Afi"), new("Matricule", "2026-00001")]).Value;
            document = Document.Delivrer(ecole, Guid.CreateVersion7(), TypeDocument.CertificatScolarite,
                NumeroDocument.Generer(TypeDocument.CertificatScolarite, 2026, sequence), contenu, "documents/c.pdf", _horloge).Value;
            depot.Add(document);
            await scope.ServiceProvider.GetRequiredService<AdministratifDbContext>().SaveChangesAsync(Ct);
            (await sequences.ProchaineAsync(TypeDocument.CertificatScolarite, 2026, Ct)).ShouldBe(2);
        }

        await using var lecture = Scope(ecole);
        var relu = await lecture.ServiceProvider.GetRequiredService<IDocumentRepository>().ParNumeroAsync(document.Numero.Valeur, Ct);
        relu!.Contenu.Champs["Nom"].ShouldBe("HOUNGBÉDJI");
        relu.Contenu.Empreinte.ShouldBe(document.Contenu.Empreinte);

        await using var anonyme = factory.Services.CreateAsyncScope();
        var verifie = await anonyme.ServiceProvider.GetRequiredService<IDocumentRepository>().ParJetonAsync(document.Jeton.Valeur.ToLowerInvariant(), Ct);
        verifie!.Id.ShouldBe(document.Id);
    }

    [Fact]
    public async Task Une_candidature_garde_son_resultat()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var session = SessionExamen.Ouvrir(ecole, TypeExamen.Bepc, 2027, DateLimiteInscription.Le(new DateOnly(2027, 1, 31)));
        var candidature = Candidature.Deposer(session, Guid.CreateVersion7(), "Troisieme", null, _horloge).Value;
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<ISessionExamenRepository>().Add(session);
            s.GetRequiredService<ICandidatureRepository>().Add(candidature);
        });

        await using (var scope = Scope(ecole))
        {
            var candidatures = await scope.ServiceProvider.GetRequiredService<ICandidatureRepository>().DeLaSessionAsync(session.Id, Ct);
            var relue = await scope.ServiceProvider.GetRequiredService<ISessionExamenRepository>().GetAsync(session.Id, Ct);
            relue!.CloreLaListe(candidatures, _horloge).IsSuccess.ShouldBeTrue();
            candidatures.Single().EnregistrerResultat(14.25m, _horloge).IsSuccess.ShouldBeTrue();
            await scope.ServiceProvider.GetRequiredService<AdministratifDbContext>().SaveChangesAsync(Ct);
        }

        await using var lecture = Scope(ecole);
        var resultat = (await lecture.ServiceProvider.GetRequiredService<ICandidatureRepository>().GetAsync(candidature.Id, Ct))!.Resultat;
        resultat!.Moyenne.ShouldBe(14.25m);
        resultat.Mention.ShouldNotBeNull();
    }

    [Fact]
    public async Task Un_element_d_archive_n_est_enregistre_qu_une_fois_par_reference()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var eleve = Guid.CreateVersion7();
        var reference = Guid.CreateVersion7();
        var dossier = DossierArchive.Ouvrir(ecole, eleve, DureeConservation.DossierScolaire);
        dossier.Archiver(NatureElement.Bulletin, reference, "Bulletin T1", new DateOnly(2026, 12, 20), "bulletins/b.pdf", _horloge).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(ecole, s => s.GetRequiredService<IArchiveRepository>().Add(dossier));

        await using var scope = Scope(ecole);
        var relu = await scope.ServiceProvider.GetRequiredService<IArchiveRepository>().DeLEleveAsync(eleve, Ct);
        relu!.Elements.ShouldHaveSingleItem().Reference.ShouldBe(reference);
        var doublon = await Should.ThrowAsync<Microsoft.Data.SqlClient.SqlException>(() => scope.ServiceProvider.GetRequiredService<AdministratifDbContext>().Database
            .ExecuteSqlAsync($"INSERT INTO elements_archive (id, nature, reference_id, libelle, date, dossier_archive_id, tenant_id) VALUES ({Guid.CreateVersion7()}, 'Bulletin', {reference}, 'Doublon', '2026-12-21', {dossier.Id.Value}, {ecole.Value})", Ct));
        doublon.Number.ShouldBeOneOf(2601, 2627);
    }

    [Fact]
    public async Task Les_champs_de_l_eleve_viennent_des_evenements_de_scolarite()
    {
        var ecole = Guid.CreateVersion7();
        var eleve = Guid.CreateVersion7();
        var classe = Guid.CreateVersion7();
        await Projeter(ecole, new ClasseCreee(classe, Guid.CreateVersion7(), "Sixieme", null, "6e A", 40));
        await Projeter(ecole, new EleveCree(eleve, Guid.CreateVersion7(), "2026-00007", _horloge.GetUtcNow(), "Dossou", "Rémi"));
        await Projeter(ecole, new InscriptionDemandee(Guid.CreateVersion7(), eleve, classe, Guid.CreateVersion7(), "Nouvelle", _horloge.GetUtcNow()));

        await using var scope = Scope(new EcoleId(ecole));
        var champs = await scope.ServiceProvider.GetRequiredService<IDonneesEleve>().ChampsAsync(eleve, Ct);

        champs.ShouldNotBeNull();
        champs["Nom"].ShouldBe("DOSSOU");
        champs["Matricule"].ShouldBe("2026-00007");
        champs["Classe"].ShouldBe("6e A");
    }

    private async Task Projeter<T>(Guid ecole, T donnees)
        where T : notnull
    {
        await using var scope = Scope(new EcoleId(ecole));
        var contexte = new IntegrationEventContext(Guid.NewGuid(), typeof(T).Name, 1, DateTime.UtcNow, ecole, "test", "test");
        await scope.ServiceProvider.GetRequiredService<IIntegrationEventHandler<T>>().HandleAsync(donnees, contexte, Ct);
        await scope.ServiceProvider.GetRequiredService<AdministratifDbContext>().SaveChangesAsync(Ct);
    }

    private AsyncServiceScope Scope(EcoleId ecole)
    {
        var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantSetter>().SetTenant(ecole.Value);
        return scope;
    }

    private async Task EnregistrerAsync(EcoleId ecole, Action<IServiceProvider> ajouter)
    {
        await using var scope = Scope(ecole);
        ajouter(scope.ServiceProvider);
        await scope.ServiceProvider.GetRequiredService<AdministratifDbContext>().SaveChangesAsync(Ct);
    }
}

using System.Net;
using System.Net.Http.Json;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Tenancy;
using Administratif.Tests.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Administratif.Tests.Api;

public sealed class AdministratifApiTests(AdministratifApi api) : IClassFixture<AdministratifApi>
{
    private const string Base = "/api/administratif/v1";
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Un_certificat_demande_par_le_parent_est_delivre_telecharge_puis_verifie_publiquement()
    {
        var ecole = Guid.CreateVersion7();
        var enfant = Guid.CreateVersion7();
        var parent = api.Client(ecole, Guid.CreateVersion7(), [enfant], Roles.Parent);
        var demande = await parent.PostAsJsonAsync($"{Base}/demandes-documents", new { eleveId = enfant, type = "CertificatScolarite" }, Ct);
        demande.StatusCode.ShouldBe(HttpStatusCode.Created);
        var demandeId = demande.Headers.Location!.ToString().Split('/')[^1];

        var delivrance = await api.Client(ecole, Roles.Secretaire).PostAsync(new Uri($"{Base}/demandes-documents/{demandeId}/delivrance", UriKind.Relative), null, Ct);
        delivrance.StatusCode.ShouldBe(HttpStatusCode.OK);
        var (documentId, jeton) = (Guid.Empty, string.Empty);
        await api.Dans(sp =>
        {
            var document = sp.GetRequiredService<DocumentsEnMemoire>().Tous.Single(d => d.Eleve == enfant);
            (documentId, jeton) = (document.Id.Value, document.Jeton.Valeur);
            return Task.CompletedTask;
        });

        // Comme le consommateur Kafka : le PDF est rendu après le commit, sur DocumentDelivre.
        await api.Dans(async sp =>
        {
            sp.GetRequiredService<ITenantSetter>().SetTenant(ecole);
            var delivre = api.Publicateur.De<Administratif.Contracts.V1.DocumentDelivre>().Single(d => d.DocumentId == documentId);
            var contexte = new IntegrationEventContext(Guid.CreateVersion7(), "DocumentDelivre", 1, DateTime.UtcNow, ecole, "administratif", "test");
            await sp.GetRequiredService<IIntegrationEventHandler<Administratif.Contracts.V1.DocumentDelivre>>().HandleAsync(delivre, contexte, Ct);
            await sp.GetRequiredService<IUnitOfWork>().SaveChangesAsync(Ct);
        });

        var pdf = await parent.GetAsync(new Uri($"{Base}/documents/{documentId}", UriKind.Relative), Ct);
        var verification = await api.Anonyme().GetAsync(new Uri($"{Base}/documents/verification/{jeton}", UriKind.Relative), Ct);

        pdf.StatusCode.ShouldBe(HttpStatusCode.OK);
        pdf.Content.Headers.ContentType!.MediaType.ShouldBe("application/pdf");
        verification.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Un_parent_ne_demande_pas_de_document_pour_un_autre_eleve()
    {
        var parent = api.Client(Guid.CreateVersion7(), Guid.CreateVersion7(), [Guid.CreateVersion7()], Roles.Parent);

        var reponse = await parent.PostAsJsonAsync($"{Base}/demandes-documents", new { eleveId = Guid.CreateVersion7(), type = "CertificatScolarite" }, Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task La_session_d_examen_va_de_l_ouverture_aux_resultats()
    {
        var ecole = Guid.CreateVersion7();
        var eleve = Guid.CreateVersion7();
        var secretaire = api.Client(ecole, Roles.Secretaire);
        var session = await api.Client(ecole, Roles.Directeur).PostAsJsonAsync($"{Base}/sessions-examen", new { type = "Bepc", annee = 2027, dateLimiteInscription = "2027-01-31" }, Ct);
        var url = session.Headers.Location!.ToString();

        (await secretaire.PostAsJsonAsync($"{url}/candidatures", new { eleveId = eleve, niveau = "Troisieme" }, Ct)).StatusCode.ShouldBe(HttpStatusCode.Created);
        (await secretaire.PostAsync(new Uri($"{url}/cloture", UriKind.Relative), null, Ct)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await secretaire.PutAsJsonAsync($"{url}/resultats", new { resultats = new[] { new { eleveId = eleve, moyenne = 11.5m } } }, Ct)).StatusCode.ShouldBe(HttpStatusCode.OK);
        var candidats = await secretaire.GetAsync(new Uri($"{url}/candidats", UriKind.Relative), Ct);

        session.StatusCode.ShouldBe(HttpStatusCode.Created);
        candidats.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}

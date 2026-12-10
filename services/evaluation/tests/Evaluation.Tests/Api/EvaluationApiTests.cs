using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using BuildingBlocks.Web.Api;
using Evaluation.Tests.Application.Fakes;
using Microsoft.Extensions.DependencyInjection;

namespace Evaluation.Tests.Api;

public sealed class EvaluationApiTests(EvaluationApi api) : IClassFixture<EvaluationApi>
{
    private const string Base = "/api/evaluation/v1";
    private static readonly Guid Trimestre = Guid.CreateVersion7();
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task La_saisie_des_notes_exige_une_cle_d_idempotence_et_ne_s_applique_qu_une_fois()
    {
        var (ecole, classe, eleve, professeur) = await PreparerAsync();
        var censeur = api.Client(ecole, Roles.Censeur);
        var plan = await censeur.PutAsJsonAsync($"{Base}/classes/{classe}/plan-evaluation", new
        {
            matieres = new[] { new { code = "MATHS", libelle = "Mathématiques", coefficient = 3 } },
            poidsInterrogations = 20,
            poidsDevoirs = 30,
            poidsCompositions = 50,
        }, Ct);
        plan.StatusCode.ShouldBe(HttpStatusCode.OK);
        var enseignant = api.Client(ecole, professeur, Roles.Enseignant);
        var creation = await enseignant.PostAsJsonAsync($"{Base}/evaluations", new { classeId = classe, matiere = "MATHS", periodeId = Trimestre, type = "Composition", date = "2026-12-01" }, Ct);
        creation.StatusCode.ShouldBe(HttpStatusCode.Created);
        var evaluation = await creation.Content.ReadFromJsonAsync<Guid>(Ct);
        var saisie = new { saisieLe = "2026-12-02T10:00:00Z", notes = new[] { new { eleveId = eleve, valeur = 14.5m } } };

        var sansCle = await enseignant.PutAsJsonAsync($"{Base}/evaluations/{evaluation}/notes", saisie, Ct);
        var cle = Guid.CreateVersion7().ToString();
        var premiere = await Saisir(enseignant, evaluation, saisie, cle);
        var rejouee = await Saisir(enseignant, evaluation, saisie, cle);

        sansCle.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await sansCle.CodeAsync()).ShouldBe("idempotence.cle-requise");
        premiere.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        rejouee.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Un_parent_ne_lit_que_les_notes_de_ses_enfants()
    {
        var ecole = Guid.CreateVersion7();
        var enfant = Guid.CreateVersion7();
        var parent = api.Client(ecole, Guid.CreateVersion7(), [enfant], Roles.Parent);

        var autre = await parent.GetAsync(new Uri($"{Base}/eleves/{Guid.CreateVersion7()}/notes", UriKind.Relative), Ct);

        autre.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Le_bulletin_absent_donne_404_en_json_comme_en_pdf()
    {
        var personnel = api.Client(Guid.CreateVersion7(), Roles.Directeur);
        var url = new Uri($"{Base}/eleves/{Guid.CreateVersion7()}/bulletins/{Trimestre}", UriKind.Relative);
        using var pdf = new HttpRequestMessage(HttpMethod.Get, url);
        pdf.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/pdf"));

        var json = await personnel.GetAsync(url, Ct);
        var fichier = await personnel.SendAsync(pdf, Ct);

        json.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        fichier.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await fichier.CodeAsync()).ShouldBe("bulletin.introuvable");
    }

    [Fact]
    public async Task Le_directeur_ne_genere_pas_les_bulletins()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.Directeur).PostAsync(new Uri($"{Base}/classes/{Guid.CreateVersion7()}/periodes/{Trimestre}/bulletins", UriKind.Relative), null, Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    private static Task<HttpResponseMessage> Saisir(HttpClient enseignant, Guid evaluation, object saisie, string cle)
    {
        var requete = new HttpRequestMessage(HttpMethod.Put, $"{Base}/evaluations/{evaluation}/notes") { Content = JsonContent.Create(saisie) };
        requete.Headers.Add(CleIdempotence.EnTete, cle);
        return enseignant.SendAsync(requete, Ct);
    }

    private async Task<(Guid Ecole, Guid Classe, Guid Eleve, Guid Professeur)> PreparerAsync()
    {
        var (ecole, classe, eleve, professeur) = (Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7());
        await api.Dans(async sp =>
        {
            var referentiel = sp.GetRequiredService<ReferentielEnMemoire>();
            await referentiel.EnregistrerClasseAsync(classe, Guid.CreateVersion7(), "Sixieme", null, Ct);
            await referentiel.InscrireAsync(classe, eleve, Ct);
            await referentiel.AffecterAsync(Guid.CreateVersion7(), professeur, classe, "MATHS", Ct);
        });
        return (ecole, classe, eleve, professeur);
    }
}

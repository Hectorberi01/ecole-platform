using System.Net;
using System.Net.Http.Json;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Web.Api;
using Microsoft.Extensions.DependencyInjection;
using VieScolaire.Domain.EmploiDuTemps;
using VieScolaire.Domain.Presences;
using VieScolaire.Tests.Application.Fakes;

namespace VieScolaire.Tests.Api;

public sealed class VieScolaireApiTests(VieScolaireApi api) : IClassFixture<VieScolaireApi>
{
    private const string Base = "/api/vie-scolaire/v1";
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task L_appel_rejoue_ne_s_applique_qu_une_fois_puis_le_retard_retire_l_absence()
    {
        var (ecole, seance, absent, present, professeur) = await SeanceAsync();
        var enseignant = api.Client(ecole, professeur, Roles.Enseignant);
        var appel = new { saisieLe = "2026-10-05T08:05:00Z", presences = new object[] { new { eleveId = absent, etat = "Absent" }, new { eleveId = present, etat = "Present" } } };
        var cle = Guid.CreateVersion7().ToString();

        (await Appel(enseignant, seance, appel, cle)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await Appel(enseignant, seance, appel, cle)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        var retard = await api.Client(ecole, Roles.Surveillant).PostAsJsonAsync($"{Base}/retards", new { seanceId = seance, eleveId = absent, minutesRetard = 20 }, Ct);

        retard.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        await api.Dans(sp =>
        {
            sp.GetRequiredService<AbsencesEnMemoire>().Tous.Where(a => a.Seance.Value == seance).ShouldHaveSingleItem().Statut.ShouldBe(StatutAbsence.ConvertieEnRetard);
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task Le_parent_justifie_l_absence_de_son_enfant_avec_une_piece_jointe()
    {
        var (ecole, seance, absent, present, professeur) = await SeanceAsync();
        var cle = Guid.CreateVersion7().ToString();
        var appel = new { saisieLe = "2026-10-05T08:05:00Z", presences = new object[] { new { eleveId = absent, etat = "Absent" }, new { eleveId = present, etat = "Present" } } };
        await Appel(api.Client(ecole, professeur, Roles.Enseignant), seance, appel, cle);
        var absence = Guid.Empty;
        await api.Dans(sp =>
        {
            absence = sp.GetRequiredService<AbsencesEnMemoire>().Tous.Single(a => a.Seance.Value == seance).Id.Value;
            return Task.CompletedTask;
        });

        var autreParent = await Justifier(api.Client(ecole, Guid.CreateVersion7(), [present], Roles.Parent), absence);
        var parent = await Justifier(api.Client(ecole, Guid.CreateVersion7(), [absent], Roles.Parent), absence);

        autreParent.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        parent.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Le_surveillant_ne_propose_pas_de_sanction()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.Surveillant)
            .PostAsJsonAsync($"{Base}/sanctions", new { eleveId = Guid.CreateVersion7(), type = "Retenue", debut = "2026-10-07" }, Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Les_absents_du_jour_se_lisent()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.Surveillant).GetAsync(new Uri($"{Base}/absences/aujourd-hui", UriKind.Relative), Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    private static Task<HttpResponseMessage> Appel(HttpClient client, Guid seance, object appel, string cle)
    {
        var requete = new HttpRequestMessage(HttpMethod.Post, $"{Base}/seances/{seance}/appel") { Content = JsonContent.Create(appel) };
        requete.Headers.Add(CleIdempotence.EnTete, cle);
        return client.SendAsync(requete, Ct);
    }

    private static Task<HttpResponseMessage> Justifier(HttpClient parent, Guid absence)
    {
        var formulaire = new MultipartFormDataContent
        {
            { new StringContent("Consultation médicale"), "motif" },
            { new ByteArrayContent([1, 2, 3]), "piece", "certificat.pdf" },
        };
        return parent.PostAsync(new Uri($"{Base}/absences/{absence}/justificatifs", UriKind.Relative), formulaire, Ct);
    }

    private async Task<(Guid Ecole, Guid Seance, Guid Absent, Guid Present, Guid Professeur)> SeanceAsync()
    {
        var (ecole, absent, present, professeur) = (Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7());
        var id = Guid.Empty;
        await api.Dans(sp =>
        {
            var seance = Seance.Planifier(new EcoleId(ecole), Guid.CreateVersion7(), new DateOnly(2026, 10, 5), CreneauHoraire.Depuis(new TimeOnly(8, 0), new TimeOnly(10, 0)).Value, "MATHS", professeur);
            sp.GetRequiredService<SeancesEnMemoire>().Add(seance);
            id = seance.Id.Value;
            return Task.CompletedTask;
        });
        return (ecole, id, absent, present, professeur);
    }
}

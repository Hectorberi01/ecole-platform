using System.Net;
using System.Net.Http.Json;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;

namespace Communication.Tests.Api;

public sealed class CommunicationApiTests(CommunicationApi api) : IClassFixture<CommunicationApi>
{
    private const string Base = "/api/communication/v1";
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Un_parent_ouvre_une_conversation_puis_y_repond()
    {
        var ecole = Guid.CreateVersion7();
        var parent = api.Client(ecole, Roles.Parent);

        var ouverture = await parent.PostAsJsonAsync($"{Base}/conversations", new { sujet = "Devoirs", destinataires = new[] { Guid.CreateVersion7() }, texte = "Bonjour" }, Ct);
        var reponse = await parent.PostAsJsonAsync(ouverture.Headers.Location + "/messages", new { texte = "Merci" }, Ct);

        ouverture.StatusCode.ShouldBe(HttpStatusCode.Created);
        reponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Un_curseur_illisible_est_refuse()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.Parent).GetAsync(new Uri($"{Base}/moi/notifications?depuis=hier", UriKind.Relative), Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await reponse.CodeAsync()).ShouldBe("curseur.invalide");
    }

    [Fact]
    public async Task Un_modele_inconnu_renvoie_404()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.Directeur).PutAsJsonAsync($"{Base}/modeles/Inconnu", new { langue = "Francais", contenu = "Bonjour {Nom}" }, Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await reponse.CodeAsync()).ShouldBe("modele.introuvable");
    }

    [Fact]
    public async Task Seul_un_parent_demande_un_rendez_vous()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.Enseignant)
            .PostAsJsonAsync($"{Base}/rendez-vous", new { interlocuteur = Guid.CreateVersion7(), objet = "Bulletin", debut = "2026-10-20T15:00:00Z", duree = "00:30:00" }, Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }
}

using System.Net;
using System.Net.Http.Json;
using Communication.Application.Queries.Ping;

namespace Communication.Tests.Api;

public sealed class ApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    public async Task Les_health_checks_sont_verts(string path)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Le_ping_renvoie_le_service_et_le_tenant_de_l_en_tete()
    {
        var tenant = Guid.CreateVersion7();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/communication/v1/ping");
        request.Headers.Add("X-Tenant-Id", tenant.ToString());

        var response = await factory.CreateClient().SendAsync(request, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadFromJsonAsync<PingResponse>(TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        body.ShouldBe(new PingResponse("communication", tenant));
    }

    [Fact]
    public async Task Le_ping_sans_ecole_renvoie_un_tenant_vide()
    {
        var body = await factory.CreateClient().GetFromJsonAsync<PingResponse>("/api/communication/v1/ping", TestContext.Current.CancellationToken);

        body.ShouldBe(new PingResponse("communication", null));
    }
}

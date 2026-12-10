using System.Security.Claims;
using BuildingBlocks.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.UnitTests;

public sealed class TenantResolutionTests
{
    private static readonly Guid TenantA = Guid.CreateVersion7();
    private static readonly Guid TenantB = Guid.CreateVersion7();

    [Fact]
    public async Task Le_claim_jwt_fixe_le_tenant()
    {
        var (status, tenant) = await RunAsync(claim: TenantA, header: null, acceptHeader: false);

        status.ShouldBe(StatusCodes.Status200OK);
        tenant.ShouldBe(TenantA);
    }

    [Fact]
    public async Task L_en_tete_est_ignore_s_il_n_est_pas_autorise()
    {
        var (_, tenant) = await RunAsync(claim: null, header: TenantA.ToString(), acceptHeader: false);

        tenant.ShouldBeNull();
    }

    [Fact]
    public async Task L_en_tete_est_accepte_en_developpement()
    {
        var (_, tenant) = await RunAsync(claim: null, header: TenantB.ToString(), acceptHeader: true);

        tenant.ShouldBe(TenantB);
    }

    [Fact]
    public async Task Un_en_tete_contredisant_le_jeton_est_refuse()
    {
        var (status, tenant) = await RunAsync(claim: TenantA, header: TenantB.ToString(), acceptHeader: true);

        status.ShouldBe(StatusCodes.Status403Forbidden);
        tenant.ShouldBeNull();
    }

    [Fact]
    public async Task Un_identifiant_invalide_est_refuse()
    {
        var (status, _) = await RunAsync(claim: null, header: "pas-un-guid", acceptHeader: true);

        status.ShouldBe(StatusCodes.Status400BadRequest);
    }

    private static async Task<(int Status, Guid? Tenant)> RunAsync(Guid? claim, string? header, bool acceptHeader)
    {
        var services = new ServiceCollection().AddLogging().AddProblemDetails();
        services.AddTenancy(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal) { ["Tenancy:AcceptHeader"] = acceptHeader.ToString() })
            .Build());
        var provider = services.BuildServiceProvider();
        var scope = provider.CreateScope();

        Guid? seen = null;
        var app = new ApplicationBuilder(provider);
        app.UseTenantResolution();
        app.Run(ctx =>
        {
            seen = ctx.RequestServices.GetRequiredService<ITenantContext>().TenantId;
            return Task.CompletedTask;
        });

        var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
        context.Response.Body = new MemoryStream();
        if (claim is not null)
        {
            context.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(TenancyOptions.TenantClaim, claim.Value.ToString())], "test"));
        }

        if (header is not null)
        {
            context.Request.Headers[TenancyOptions.TenantHeader] = header;
        }

        await app.Build()(context);
        return (context.Response.StatusCode, seen);
    }
}

using System.Threading.RateLimiting;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Auth;
using Ecole.Gateway;
using Ecole.Gateway.Tenancy;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddProblemDetails();
builder.Services.AddEcoleAuthentication(builder.Configuration);
builder.Services.AddEtatEcoles(builder.Configuration);
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(ProxyConfiguration.AuthenticatedPolicy, p => p.RequireAuthenticatedUser());

var gatewaySection = builder.Configuration.GetSection(GatewayOptions.SectionName);
builder.Services.Configure<GatewayOptions>(gatewaySection);
var gateway = gatewaySection.Get<GatewayOptions>() ?? new GatewayOptions();

builder.Services.AddRateLimiter(limiter =>
{
    limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    limiter.AddPolicy(ProxyConfiguration.RateLimitPolicy, context =>
    {
        // Une fenêtre par école ; à défaut, par adresse IP.
        var partition = GatewayTenantMiddleware.GetTenant(context)?.ToString() ?? context.Connection.RemoteIpAddress?.ToString() ?? "inconnu";
        return RateLimitPartition.GetFixedWindowLimiter(partition, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = gateway.RateLimit.PermitLimit,
            Window = gateway.RateLimit.Window,
            QueueLimit = 0,
        });
    });
    limiter.AddPolicy(ProxyConfiguration.PublicRateLimitPolicy, context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "inconnu",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = gateway.RateLimit.PublicPermitLimit, Window = gateway.RateLimit.Window, QueueLimit = 0 }));
});

if (gateway.OriginesAutorisees.Count > 0)
{
    builder.Services.AddCors(cors => cors.AddDefaultPolicy(p => p
        .WithOrigins([.. gateway.OriginesAutorisees])
        .WithHeaders("Authorization", "Content-Type", "Accept", "Idempotency-Key", "If-Match")
        .WithMethods("GET", "POST", "PUT", "DELETE")
        .WithExposedHeaders("X-Total-Count", "ETag", "Retry-After")));
}

var (routes, clusters) = ProxyConfiguration.Build(gateway);
builder.Services.AddReverseProxy()
    .LoadFromMemory(routes, clusters)
    .AddTransforms(ProxyConfiguration.AddTenantTransform)
    .AddServiceDiscoveryDestinationResolver();

var app = builder.Build();

app.UseExceptionHandler();
if (gateway.OriginesAutorisees.Count > 0)
{
    app.UseCors();
}

app.UseAuthentication();
app.UseMiddleware<GatewayTenantMiddleware>();
app.UseRateLimiter();
app.UseAuthorization();

app.MapEcoleHealthChecks();
app.MapReverseProxy();

await app.RunAsync();

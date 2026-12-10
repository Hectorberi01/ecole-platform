using BuildingBlocks.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Ports;
using Identite.Api.Endpoints;
using Identite.Application;
using Identite.Infrastructure;
using Identite.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddEcoleWeb();
builder.Services.AddIdentiteApplication(builder.Configuration);
builder.Services.AddIdentiteInfrastructure(builder.Configuration);

builder.Services.AjouterPortsNonImplementes(typeof(Identite.AssemblyMarker).Assembly);

var app = builder.Build();

app.UseEcoleWeb();
app.MapEcoleHealthChecks();
app.MapIdentiteEndpoints();

if (await app.MigrerSiDemandeAsync<IdentiteDbContext>(args))
{
    return;
}

await app.RunAsync();

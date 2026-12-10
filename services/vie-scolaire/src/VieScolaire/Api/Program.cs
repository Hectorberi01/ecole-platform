using BuildingBlocks.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Ports;
using VieScolaire.Api.Endpoints;
using VieScolaire.Application;
using VieScolaire.Infrastructure;
using VieScolaire.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddEcoleWeb();
builder.Services.AddVieScolaireApplication();
builder.Services.AddVieScolaireInfrastructure(builder.Configuration);

builder.Services.AjouterPortsNonImplementes(typeof(VieScolaire.AssemblyMarker).Assembly);

var app = builder.Build();

app.UseEcoleWeb();
app.MapEcoleHealthChecks();
app.MapVieScolaireEndpoints();

if (await app.MigrerSiDemandeAsync<VieScolaireDbContext>(args))
{
    return;
}

await app.RunAsync();

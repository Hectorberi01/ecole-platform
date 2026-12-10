using BuildingBlocks.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Ports;
using Plateforme.Api.Endpoints;
using Plateforme.Application;
using Plateforme.Infrastructure;
using Plateforme.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddEcoleWeb();
builder.Services.AddPlateformeApplication();
builder.Services.AddPlateformeInfrastructure(builder.Configuration);

builder.Services.AjouterPortsNonImplementes(typeof(Plateforme.AssemblyMarker).Assembly);

var app = builder.Build();

app.UseEcoleWeb();
app.MapEcoleHealthChecks();
app.MapPlateformeEndpoints();

if (await app.MigrerSiDemandeAsync<PlateformeDbContext>(args))
{
    return;
}

await app.RunAsync();

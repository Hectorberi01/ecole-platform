using BuildingBlocks.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Ports;
using Administratif.Api.Endpoints;
using Administratif.Application;
using Administratif.Infrastructure;
using Administratif.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddEcoleWeb();
builder.Services.AddAdministratifApplication();
builder.Services.AddAdministratifInfrastructure(builder.Configuration);

builder.Services.AjouterPortsNonImplementes(typeof(Administratif.AssemblyMarker).Assembly);

var app = builder.Build();

app.UseEcoleWeb();
app.MapEcoleHealthChecks();
app.MapAdministratifEndpoints();

if (await app.MigrerSiDemandeAsync<AdministratifDbContext>(args))
{
    return;
}

await app.RunAsync();

using BuildingBlocks.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Ports;
using Scolarite.Api.Endpoints;
using Scolarite.Application;
using Scolarite.Infrastructure;
using Scolarite.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddEcoleWeb();
builder.Services.AddScolariteApplication();
builder.Services.AddScolariteInfrastructure(builder.Configuration);

builder.Services.AjouterPortsNonImplementes(typeof(Scolarite.AssemblyMarker).Assembly);

var app = builder.Build();

app.UseEcoleWeb();
app.MapEcoleHealthChecks();
app.MapScolariteEndpoints();

if (await app.MigrerSiDemandeAsync<ScolariteDbContext>(args))
{
    return;
}

await app.RunAsync();

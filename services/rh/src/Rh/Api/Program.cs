using BuildingBlocks.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Ports;
using Rh.Api.Endpoints;
using Rh.Application;
using Rh.Infrastructure;
using Rh.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddEcoleWeb();
builder.Services.AddRhApplication();
builder.Services.AddRhInfrastructure(builder.Configuration);

builder.Services.AjouterPortsNonImplementes(typeof(Rh.AssemblyMarker).Assembly);

var app = builder.Build();

app.UseEcoleWeb();
app.MapEcoleHealthChecks();
app.MapRhEndpoints();

if (await app.MigrerSiDemandeAsync<RhDbContext>(args))
{
    return;
}

await app.RunAsync();

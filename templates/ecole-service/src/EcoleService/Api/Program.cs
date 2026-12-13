using BuildingBlocks.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Ports;
using EcoleService.Api.Endpoints;
using EcoleService.Application;
using EcoleService.Infrastructure;
using EcoleService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddEcoleWeb();
builder.Services.AddEcoleServiceApplication();
builder.Services.AddEcoleServiceInfrastructure(builder.Configuration);

builder.Services.AjouterPortsNonImplementes(typeof(EcoleService.AssemblyMarker).Assembly);

var app = builder.Build();

app.UseEcoleWeb();
app.MapEcoleHealthChecks();
app.MapEcoleServiceEndpoints();

if (await app.MigrerSiDemandeAsync<EcoleServiceDbContext>(args))
{
    return;
}

await app.RunAsync();

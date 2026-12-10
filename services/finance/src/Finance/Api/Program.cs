using BuildingBlocks.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Ports;
using BuildingBlocks.Web.Webhooks;
using Finance.Api.Endpoints;
using Finance.Application;
using Finance.Infrastructure;
using Finance.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddEcoleWeb();
builder.Services.AddFinanceApplication();
builder.Services.AddFinanceInfrastructure(builder.Configuration);
builder.Services.AddTraitementsDifferes();

builder.Services.AjouterPortsNonImplementes(typeof(Finance.AssemblyMarker).Assembly);

var app = builder.Build();

app.UseEcoleWeb();
app.MapEcoleHealthChecks();
app.MapFinanceEndpoints();

if (await app.MigrerSiDemandeAsync<FinanceDbContext>(args))
{
    return;
}

await app.RunAsync();

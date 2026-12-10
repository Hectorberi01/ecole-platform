using BuildingBlocks.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Ports;
using Communication.Api.Endpoints;
using Communication.Application;
using Communication.Infrastructure;
using Communication.Infrastructure.Persistence;
using Communication.Infrastructure.TempsReel;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddEcoleWeb();
builder.Services.AddCommunicationApplication();
builder.Services.AddCommunicationInfrastructure(builder.Configuration);

builder.Services.AjouterPortsNonImplementes(typeof(Communication.AssemblyMarker).Assembly);

var app = builder.Build();

app.UseEcoleWeb();
app.MapEcoleHealthChecks();
app.MapCommunicationEndpoints();
app.MapHub<HubNotifications>(HubNotifications.Chemin);

if (await app.MigrerSiDemandeAsync<CommunicationDbContext>(args))
{
    return;
}

await app.RunAsync();

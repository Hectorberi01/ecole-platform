using BuildingBlocks.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Ports;
using Reporting.Api.Endpoints;
using Reporting.Application;
using Reporting.Infrastructure;
using Reporting.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddEcoleWeb();
builder.Services.AddReportingApplication();
builder.Services.AddReportingInfrastructure(builder.Configuration);

builder.Services.AjouterPortsNonImplementes(typeof(Reporting.AssemblyMarker).Assembly);

var app = builder.Build();

app.UseEcoleWeb();
app.MapEcoleHealthChecks();
app.MapReportingEndpoints();

if (await app.MigrerSiDemandeAsync<ReportingDbContext>(args))
{
    return;
}

await app.RunAsync();

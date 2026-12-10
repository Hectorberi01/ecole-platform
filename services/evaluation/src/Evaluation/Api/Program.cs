using BuildingBlocks.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Ports;
using Evaluation.Api.Endpoints;
using Evaluation.Application;
using Evaluation.Infrastructure;
using Evaluation.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddEcoleWeb();
builder.Services.AddEvaluationApplication();
builder.Services.AddEvaluationInfrastructure(builder.Configuration);

builder.Services.AjouterPortsNonImplementes(typeof(Evaluation.AssemblyMarker).Assembly);

var app = builder.Build();

app.UseEcoleWeb();
app.MapEcoleHealthChecks();
app.MapEvaluationEndpoints();

if (await app.MigrerSiDemandeAsync<EvaluationDbContext>(args))
{
    return;
}

await app.RunAsync();

using BuildingBlocks.Persistence;
using BuildingBlocks.Web;
using EcoleService.Api.Endpoints;
using EcoleService.Application;
using EcoleService.Infrastructure;
using EcoleService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddEcoleWeb();
builder.Services.AddEcoleServiceApplication();
builder.Services.AddEcoleServiceInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseEcoleWeb();
app.MapEcoleHealthChecks();
app.MapEcoleServiceEndpoints();

await app.MigrateDatabaseAsync<EcoleServiceDbContext>();
await app.RunAsync();

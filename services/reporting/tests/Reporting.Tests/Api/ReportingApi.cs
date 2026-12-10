using BuildingBlocks.Application.Documents;
using BuildingBlocks.Testing;
using Microsoft.Extensions.DependencyInjection;
using Reporting.Application.Abstractions;
using Reporting.Tests.Application;

namespace Reporting.Tests.Api;

public sealed class ReportingApi() : ApiDeTest<AssemblyMarker>(Ports, new DateTimeOffset(2026, 10, 15, 8, 0, 0, TimeSpan.Zero))
{
    public static readonly GroupeEnMemoire Groupe = new();

    private static void Ports(IServiceCollection s)
    {
        s.AddSingleton<IProjectionStore, ProjectionsEnMemoire>();
        s.AddSingleton<IGenerateurExcel, ExcelDeTest>();
        s.AddSingleton<IGenerateurPdf, GenerateurPdfDeTest>();
        s.AddSingleton<IStockageFichiers, StockageEnMemoire>();
        s.AddSingleton<IAnnuaireGroupes>(Groupe);
    }
}

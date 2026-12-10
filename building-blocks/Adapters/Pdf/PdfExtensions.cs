using BuildingBlocks.Application.Documents;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuestPDF.Infrastructure;

namespace BuildingBlocks.Adapters.Pdf;

public static class PdfExtensions
{
    /// <summary>
    /// Générateur QuestPDF et gabarits du service. Licence : QuestPdf:Licence (Community par défaut, valable sous le seuil
    /// de chiffre d'affaires fixé par QuestPDF ; Professional ou Enterprise au-delà).
    /// </summary>
    public static IServiceCollection AddGenerateurPdf(this IServiceCollection services, IConfiguration configuration, params IGabaritPdf[] gabarits)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        QuestPDF.Settings.License = Enum.Parse<LicenseType>(configuration["QuestPdf:Licence"] ?? nameof(LicenseType.Community));
        foreach (var gabarit in gabarits)
        {
            services.AddSingleton(gabarit);
        }

        services.AddSingleton<IGenerateurPdf, GenerateurPdfQuestPdf>();
        return services;
    }
}

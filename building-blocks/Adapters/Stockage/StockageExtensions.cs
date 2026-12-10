using BuildingBlocks.Application.Documents;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Minio;

namespace BuildingBlocks.Adapters.Stockage;

public static class StockageExtensions
{
    /// <summary>IStockageFichiers sur MinIO ; le bucket par défaut est celui du service.</summary>
    public static IServiceCollection AddStockageObjets(this IServiceCollection services, IConfiguration configuration, string bucketParDefaut, int verrouillageAnnees = 0)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var options = new OptionsStockage { Bucket = bucketParDefaut, VerrouillageAnnees = verrouillageAnnees };
        configuration.GetSection(OptionsStockage.Section).Bind(options);
        services.AddSingleton(options);
        services.AddSingleton<IMinioClient>(_ =>
        {
            var url = new Uri(string.IsNullOrWhiteSpace(options.Url) ? throw new InvalidOperationException("Stockage:Url est obligatoire.") : options.Url);
            return new MinioClient()
                .WithEndpoint(url.Host, url.Port)
                .WithCredentials(options.CleAcces, options.CleSecrete)
                .WithSSL(url.Scheme == Uri.UriSchemeHttps)
                .Build();
        });
        services.AddScoped<IStockageFichiers, StockageMinio>();
        return services;
    }
}

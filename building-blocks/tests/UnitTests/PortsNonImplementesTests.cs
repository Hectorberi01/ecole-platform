using BuildingBlocks.Application.Documents;
using BuildingBlocks.Web.Ports;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace BuildingBlocks.UnitTests;

public sealed class PortsNonImplementesTests
{
    [Fact]
    public async Task Un_port_absent_est_remplace_par_un_proxy_qui_echoue_a_l_appel()
    {
        using var provider = Conteneur(Environments.Development);

        var consommateur = provider.GetRequiredService<Consommateur>();
        consommateur.Present.Valeur.ShouldBe(42);
        var erreur = await Should.ThrowAsync<NotImplementedException>(() => consommateur.Absent.LireAsync(CancellationToken.None));
        erreur.Message.ShouldContain(nameof(IPortAbsent));
        provider.GetRequiredService<PortsManquants>().Types.ShouldBe([typeof(IPortAbsent), typeof(IStockageFichiers)], ignoreOrder: true);
    }

    [Fact]
    public async Task En_developpement_un_port_manquant_ne_bloque_pas_le_demarrage()
    {
        using var provider = Conteneur(Environments.Development);

        await DemarrerAsync(provider);
    }

    [Fact]
    public async Task Hors_developpement_un_port_manquant_bloque_le_demarrage()
    {
        using var provider = Conteneur(Environments.Production);

        var erreur = await Should.ThrowAsync<InvalidOperationException>(() => DemarrerAsync(provider));
        erreur.Message.ShouldContain(nameof(IPortAbsent));
    }

    [Fact]
    public async Task La_tolerance_explicite_laisse_demarrer_hors_developpement()
    {
        using var provider = Conteneur(Environments.Staging, new Dictionary<string, string?> { ["Ports:ToleresManquants"] = "true" });

        await DemarrerAsync(provider);
    }

    private static ServiceProvider Conteneur(string environnement, Dictionary<string, string?>? configuration = null)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IHostEnvironment>(new EnvironnementDeTest(environnement));
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().AddInMemoryCollection(configuration ?? []).Build());
        services.AddSingleton<IPortPresent, PortPresent>();
        services.AddTransient<Consommateur>();

        services.AjouterPortsNonImplementes(typeof(PortsNonImplementesTests).Assembly);
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
    }

    private static async Task DemarrerAsync(ServiceProvider provider)
    {
        foreach (var service in provider.GetServices<IHostedService>())
        {
            await service.StartAsync(CancellationToken.None);
        }
    }

    private sealed class EnvironnementDeTest(string nom) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = nom;

        public string ApplicationName { get; set; } = "tests";

        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;

        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}

using System.Net.Http.Headers;
using System.Security.Cryptography;
using BuildingBlocks.Adapters.Redis;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.HorsLigne;
using BuildingBlocks.Web.Auth;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace BuildingBlocks.Testing;

/// <summary>
/// Api réelle d'un service sans Docker : pipeline HTTP et Application complets, ports en mémoire, Kafka coupé.
/// Les jetons sont signés avec une clé de test générée à chaque exécution.
/// </summary>
public class ApiDeTest<TMarqueur>(Action<IServiceCollection> ports, DateTimeOffset maintenant) : WebApplicationFactory<TMarqueur>
    where TMarqueur : class
{
    private readonly string _cle = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));

    public PublicateurEnMemoire Publicateur { get; } = new();

    public FakeTimeProvider Horloge { get; } = new(maintenant);

    public MagasinEnMemoire Magasin { get; } = new();

    /// <summary>Client authentifié dans une école avec ces rôles (utilisateur nouveau).</summary>
    public HttpClient Client(Guid ecole, params string[] roles) => Client(ecole, Guid.CreateVersion7(), roles);

    public HttpClient Client(Guid ecole, Guid utilisateur, params string[] roles) => Client(ecole, utilisateur, [], roles);

    /// <summary>Client dont le jeton porte des élèves accessibles (parent : ses enfants).</summary>
    public HttpClient Client(Guid ecole, Guid utilisateur, IReadOnlyCollection<Guid> eleves, params string[] roles)
    {
        var client = CreateClient();
        // Horloge réelle : la validation du jeton ne suit pas l'horloge de test.
        var emetteur = new DevTokenIssuer(Services.GetRequiredService<IOptions<AuthOptions>>(), TimeProvider.System);
        var jeton = emetteur.Issue(utilisateur.ToString(), "Test", ecole, roles, eleves: eleves);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jeton);
        return client;
    }

    public HttpClient Anonyme() => CreateClient();

    /// <summary>Exécute du code dans une portée de l'hôte (préparer ou relire des données).</summary>
    public async Task Dans(Func<IServiceProvider, Task> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        await using var scope = Services.CreateAsyncScope();
        await action(scope.ServiceProvider);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.UseEnvironment("Testing");
        builder.UseSetting("Auth:DevSigningKey", _cle);
        builder.UseSetting("ConnectionStrings:kafka", "localhost:9092");
        builder.UseSetting("Messaging:EnableRelay", "false");
        builder.UseSetting("Messaging:EnableConsumer", "false");
        builder.UseSetting("Api:Public:RequetesParMinute", "1000");
        builder.UseSetting("Taches:Actives", "false");
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton(Magasin);
            services.AddSingleton(Publicateur);
            services.AddSingleton<IIntegrationEventPublisher>(Publicateur);
            services.AddSingleton<IJournalCommandesHorsLigne, JournalHorsLigneEnMemoire>();
            services.AddSingleton<TimeProvider>(Horloge);
            services.AddSingleton<ILimiteurDebit, LimiteurDebitEnMemoire>();
            services.AddScoped<UniteDeTravailEnMemoire>();
            services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<UniteDeTravailEnMemoire>());

            // Pas de base : pas de transaction autour des commandes.
            services.RemoveAll<ITransactionCommande>();
            ports(services);
        });
    }
}

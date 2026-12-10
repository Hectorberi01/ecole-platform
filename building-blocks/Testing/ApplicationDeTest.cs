using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.HorsLigne;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Tenancy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace BuildingBlocks.Testing;

/// <summary>Couche Application d'un service, avec son pipeline complet et des doublures pour l'infrastructure.</summary>
public sealed class ApplicationDeTest : IDisposable
{
    private readonly ServiceProvider _racine;
    private readonly IServiceScope _portee;

    /// <param name="application">Enregistrement de l'Application du service (AddXApplication).</param>
    /// <param name="ports">Doublures des ports du service.</param>
    /// <param name="maintenant">Instant figé de l'horloge de test.</param>
    public ApplicationDeTest(Action<IServiceCollection> application, Action<IServiceCollection> ports, DateTimeOffset maintenant)
    {
        ArgumentNullException.ThrowIfNull(application);
        ArgumentNullException.ThrowIfNull(ports);
        var services = new ServiceCollection().AddLogging();
        services.AddSingleton(Utilisateur);
        services.AddSingleton<IUtilisateurCourant>(Utilisateur);
        services.AddSingleton<ITenantContext>(Utilisateur);
        services.AddSingleton(Publicateur);
        services.AddSingleton<IIntegrationEventPublisher>(Publicateur);
        services.AddSingleton<IJournalCommandesHorsLigne, JournalHorsLigneEnMemoire>();
        Horloge = new FakeTimeProvider(maintenant);
        services.AddSingleton<TimeProvider>(Horloge);
        services.AddScoped<UniteDeTravailEnMemoire>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<UniteDeTravailEnMemoire>());
        application(services);
        ports(services);
        _racine = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        _portee = _racine.CreateScope();
    }

    public UtilisateurDeTest Utilisateur { get; } = new();

    public PublicateurEnMemoire Publicateur { get; } = new();

    public FakeTimeProvider Horloge { get; }

    public IServiceProvider Services => _portee.ServiceProvider;

    public T Service<T>()
        where T : notnull => Services.GetRequiredService<T>();

    public Task<TResponse> Envoyer<TResponse>(IRequest<TResponse> requete) =>
        Services.GetRequiredService<ISender>().Send(requete, CancellationToken.None);

    public void Dispose()
    {
        _portee.Dispose();
        _racine.Dispose();
    }
}

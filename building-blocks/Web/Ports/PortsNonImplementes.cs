using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace BuildingBlocks.Web.Ports;

/// <summary>
/// Enregistre un proxy pour chaque port attendu par un service mais absent du conteneur.
/// En développement, le service démarre et l'appel du port lève NotImplementedException ; ailleurs, le démarrage est refusé.
/// A appeler APRES l'infrastructure.
/// </summary>
public static class PortsNonImplementes
{
    private const string EspaceDocuments = "BuildingBlocks.Application.Documents";

    public static IServiceCollection AjouterPortsNonImplementes(this IServiceCollection services, Assembly assemblyService)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assemblyService);

        var manquants = services
            .Select(d => d.ImplementationType)
            .OfType<Type>()
            .Where(t => !t.IsGenericTypeDefinition)
            .SelectMany(t => t.GetConstructors().OrderByDescending(c => c.GetParameters().Length).Take(1))
            .SelectMany(c => c.GetParameters())
            .Select(p => p.ParameterType)
            .Where(t => t.IsInterface && (t.Assembly == assemblyService || t.Namespace == EspaceDocuments))
            .Distinct()
            .Where(t => !EstEnregistre(services, t))
            .OrderBy(t => t.FullName, StringComparer.Ordinal)
            .ToList();

        foreach (var port in manquants)
        {
            services.AddSingleton(port, _ => ProxyPort.Creer(port));
        }

        services.AddSingleton(new PortsManquants(manquants));
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IHostedService, SignalementPortsManquants>());
        return services;
    }

    private static bool EstEnregistre(IServiceCollection services, Type type) =>
        services.Any(d => d.ServiceType == type || (type.IsGenericType && d.ServiceType == type.GetGenericTypeDefinition()));
}

using System.Reflection;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Behaviors;
using BuildingBlocks.Application.Events;
using BuildingBlocks.Application.Messaging;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BuildingBlocks.Application;

public static class DependencyInjection
{
    private static readonly Type[] HandlerInterfaces =
    [
        typeof(IRequestHandler<,>),
        typeof(IDomainEventHandler<>),
        typeof(IIntegrationEventHandler<>),
    ];

    /// <summary>Enregistre le médiateur, les behaviors et les handlers des assemblies.</summary>
    public static IServiceCollection AddMediator(this IServiceCollection services, params Assembly[] assemblies)
    {
        services.TryAddScoped<ISender, Sender>();
        services.TryAddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.TryAddScoped<RequestContext>();
        services.TryAddScoped<Concurrence.VersionAttendue>();
        services.TryAddScoped<IRequestContext>(sp => sp.GetRequiredService<RequestContext>());

        // Ordre : logs, validation, autorisation, portée parent/élève, contexte d'école, transaction (commandes), idempotence hors ligne, handler.
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(AutorisationBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(PorteeBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(EcoleBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(IdempotenceBehavior<,>));

        foreach (var assembly in assemblies)
        {
            RegisterHandlers(services, assembly);
        }

        services.AddValidatorsFromAssemblies(assemblies, ServiceLifetime.Scoped, includeInternalTypes: true);
        return services;
    }

    private static void RegisterHandlers(IServiceCollection services, Assembly assembly)
    {
        var types = assembly.GetTypes().Where(t => t is { IsAbstract: false, IsInterface: false, IsGenericTypeDefinition: false });
        foreach (var type in types)
        {
            foreach (var contract in type.GetInterfaces())
            {
                if (contract.IsGenericType && HandlerInterfaces.Contains(contract.GetGenericTypeDefinition()))
                {
                    services.AddScoped(contract, type);
                }
            }
        }
    }
}

using BuildingBlocks.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Messaging.Inbox;

public sealed class SubscriptionRegistry
{
    private readonly List<Subscription> _subscriptions = [];
    private readonly List<IntegrationEventDescriptor> _published = [];
    private readonly Dictionary<string, TimeSpan> _retentions = new(StringComparer.Ordinal);

    public IReadOnlyList<Subscription> Subscriptions => _subscriptions;

    public IReadOnlyList<IntegrationEventDescriptor> Published => _published;

    /// <summary>Rétentions propres à certains topics (et à leurs .retry et .dlq), à la place de MessagingOptions.</summary>
    public IReadOnlyDictionary<string, TimeSpan> Retentions => _retentions;

    public IEnumerable<string> SubscribedTopics => _subscriptions.Select(s => s.Descriptor.Topic).Distinct(StringComparer.Ordinal);

    /// <summary>Déclare un événement publié par ce service (création du topic au démarrage).</summary>
    public SubscriptionRegistry Publishes(IntegrationEventDescriptor descriptor)
    {
        _published.Add(descriptor);
        return this;
    }

    public SubscriptionRegistry Subscribe<TData>(IntegrationEventDescriptor descriptor)
        where TData : notnull
    {
        _subscriptions.Add(new Subscription(
            descriptor,
            typeof(TData),
            static (sp, data, context, ct) => sp.GetRequiredService<IIntegrationEventHandler<TData>>().HandleAsync((TData)data, context, ct)));
        return this;
    }

    /// <summary>
    /// Rétention propre au topic (données sensibles, par exemple). À déclarer par TOUS les services qui le publient
    /// ou le lisent : chacun aligne la rétention au démarrage.
    /// </summary>
    public SubscriptionRegistry AvecRetention(string topic, TimeSpan retention)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(topic);
        _retentions[topic] = retention;
        return this;
    }

    /// <summary>Publie tous ces événements.</summary>
    public SubscriptionRegistry PublishesAll(IEnumerable<IntegrationEventDescriptor> descriptors)
    {
        ArgumentNullException.ThrowIfNull(descriptors);
        foreach (var descriptor in descriptors)
        {
            Publishes(descriptor);
        }

        return this;
    }

    /// <summary>
    /// S'abonne à chaque descripteur public statique de la classe d'abonnements : le type de données est celui du
    /// handler d'intégration (IIntegrationEventHandler&lt;T&gt;) dont le nom de T est le nom du champ. Un champ sans handler fait échouer le démarrage.
    /// </summary>
    public SubscriptionRegistry SubscribeAll(Type abonnements, System.Reflection.Assembly handlers)
    {
        ArgumentNullException.ThrowIfNull(abonnements);
        ArgumentNullException.ThrowIfNull(handlers);
        var types = handlers.GetTypes()
            .SelectMany(t => t.GetInterfaces())
            .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(BuildingBlocks.Application.Abstractions.IIntegrationEventHandler<>))
            .Select(i => i.GetGenericArguments()[0])
            .Distinct()
            .ToList();
        var subscribe = typeof(SubscriptionRegistry).GetMethod(nameof(Subscribe))!;
        foreach (var champ in abonnements.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static).Where(f => f.FieldType == typeof(BuildingBlocks.Application.Abstractions.IntegrationEventDescriptor)))
        {
            var donnees = types.SingleOrDefault(t => t.Name == champ.Name)
                ?? throw new InvalidOperationException($"Abonnement {abonnements.Name}.{champ.Name} sans handler d'intégration pour un type {champ.Name}.");
            subscribe.MakeGenericMethod(donnees).Invoke(this, [champ.GetValue(null)]);
        }

        return this;
    }

    public Subscription? Find(string topic, string eventType, int eventVersion) =>
        _subscriptions.FirstOrDefault(s =>
            string.Equals(s.Descriptor.Topic, topic, StringComparison.Ordinal)
            && string.Equals(s.Descriptor.EventType, eventType, StringComparison.Ordinal)
            && s.Descriptor.EventVersion == eventVersion);
}

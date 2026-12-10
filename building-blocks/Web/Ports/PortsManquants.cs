namespace BuildingBlocks.Web.Ports;

/// <summary>Ports remplacés par un proxy (vide quand l'infrastructure est complète).</summary>
public sealed record PortsManquants(IReadOnlyList<Type> Types);

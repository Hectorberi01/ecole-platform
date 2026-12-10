namespace BuildingBlocks.Messaging.Kafka;

/// <summary>Bilan d'une relecture. Complete est faux si la lecture s'est arrêtée avant la fin d'une partition.</summary>
public sealed record BilanRelecture(int Lus, int Traites, int Echecs, bool Complete);

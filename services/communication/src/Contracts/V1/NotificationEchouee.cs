namespace Communication.Contracts.V1;

/// <summary>Topic notification.</summary>
public sealed record NotificationEchouee(Guid NotificationId, string Raison, DateTimeOffset EchoueeLe);

namespace Identite.Application.Sessions.Commands.DemanderReinitialisation;

public sealed record ReinitialisationDemandee(Guid DemandeId, DateTimeOffset ExpireLe);

namespace Communication.Infrastructure.Envois;

/// <summary>Ligne de la file d'envoi (table technique hors RLS, comme l'outbox) : une par notification à remettre.</summary>
internal sealed class EnvoiPlanifie
{
    public Guid NotificationId { get; init; }

    public Guid TenantId { get; init; }

    /// <summary>0 : code OTP ; 1 : le reste.</summary>
    public int Priorite { get; init; }

    public DateTimeOffset DisponibleLe { get; set; }

    public DateTimeOffset? VerrouJusquA { get; set; }

    public int Tentatives { get; set; }
}

namespace Communication.Domain.Quotas;

/// <summary>Segments d'un envoi pris sur le quota inclus et sur les crédits achetés.</summary>
public sealed record ImputationSms(int Inclus, int Achetes)
{
    public static ImputationSms Aucune { get; } = new(0, 0);
}

using Communication.Application.Abstractions;
using Communication.Domain.Modeles;
using Communication.Domain.Notifications;
using Communication.Infrastructure.Persistence;

namespace Communication.Infrastructure.Envois;

/// <summary>Planifie dans la même transaction que la notification : rien ne part si la commande est annulée.</summary>
internal sealed class FileEnvois(CommunicationDbContext db, TimeProvider temps) : IFileEnvois
{
    public const int PrioriteOtp = 0;
    public const int PrioriteNormale = 1;

    public void Planifier(Notification notification)
    {
        ArgumentNullException.ThrowIfNull(notification);
        db.Set<EnvoiPlanifie>().Add(new EnvoiPlanifie
        {
            NotificationId = notification.Id.Value,
            TenantId = notification.TenantId,
            Priorite = notification.Evenement == EvenementDeclencheur.CodeOtp ? PrioriteOtp : PrioriteNormale,
            DisponibleLe = temps.GetUtcNow(),
        });
    }
}

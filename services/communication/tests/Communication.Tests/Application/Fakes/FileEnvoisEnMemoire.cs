using Communication.Application.Abstractions;
using Communication.Domain.Notifications;

namespace Communication.Tests.Application.Fakes;

/// <summary>File d'envoi : garde les notifications planifiées ; RemettreLesEnvois joue le travailleur.</summary>
public sealed class FileEnvoisEnMemoire : IFileEnvois
{
    public List<(Guid Notification, Guid Ecole)> Planifiees { get; } = [];

    public void Planifier(Notification notification)
    {
        ArgumentNullException.ThrowIfNull(notification);
        Planifiees.Add((notification.Id.Value, notification.TenantId));
    }
}

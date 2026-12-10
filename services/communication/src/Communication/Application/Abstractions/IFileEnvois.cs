using Communication.Domain.Notifications;

namespace Communication.Application.Abstractions;

/// <summary>File d'envoi : la notification enregistrée sera remise après le commit, hors de toute transaction.</summary>
public interface IFileEnvois
{
    /// <summary>Dans la même unité de travail que la notification ; les codes OTP passent en priorité.</summary>
    void Planifier(Notification notification);
}

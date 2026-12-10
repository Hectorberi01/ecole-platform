using Communication.Application.Abstractions;
using Communication.Domain.Notifications;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;

namespace Communication.Infrastructure.Adapters.Fcm;

/// <summary>
/// Firebase Cloud Messaging : envoi au sujet "utilisateur-{id}", auquel l'application s'abonne à la connexion
/// (pas de jetons d'appareil stockés ici). Compte de service : Communication:Push:CredentialsJson (secret).
/// </summary>
internal sealed class FournisseurPushFcm(IConfiguration configuration) : IFournisseurCanal
{
    private readonly Lazy<FirebaseMessaging?> _messagerie = new(() => Creer(configuration));

    public Canal Canal => Canal.Push;

    public static string Sujet(Guid utilisateur) => $"utilisateur-{utilisateur:N}";

    public async Task<EnvoiFournisseur> EnvoyerAsync(Destinataire destinataire, string contenu, string cleIdempotence, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(destinataire);
        if (_messagerie.Value is not { } messagerie)
        {
            return new EnvoiFournisseur(false, "FCM non configuré.");
        }

        try
        {
            await messagerie.SendAsync(
                new Message
                {
                    Topic = Sujet(destinataire.Utilisateur),
                    Notification = new FirebaseAdmin.Messaging.Notification { Title = configuration["Communication:Push:Titre"] ?? "École", Body = contenu },
                },
                cancellationToken);
            return EnvoiFournisseur.Ok;
        }
        catch (FirebaseMessagingException ex)
        {
            return new EnvoiFournisseur(false, $"FCM {ex.MessagingErrorCode} : {ex.Message}");
        }
    }

    private static FirebaseMessaging? Creer(IConfiguration configuration)
    {
        if (configuration["Communication:Push:CredentialsJson"] is not { Length: > 0 } json)
        {
            return null;
        }

        var application = FirebaseApp.GetInstance("communication")
            ?? FirebaseApp.Create(new AppOptions { Credential = CredentialFactory.FromJson<ServiceAccountCredential>(json).ToGoogleCredential() }, "communication");
        return FirebaseMessaging.GetMessaging(application);
    }
}

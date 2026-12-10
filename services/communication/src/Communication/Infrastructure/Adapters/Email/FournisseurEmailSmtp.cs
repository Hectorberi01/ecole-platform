using Communication.Application.Abstractions;
using Communication.Domain.Notifications;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Communication.Infrastructure.Adapters.Email;

/// <summary>E-mail par SMTP (MailKit). Section Communication:Email (Hote, Port, Utilisateur, MotDePasse en secret, Expediteur).</summary>
internal sealed class FournisseurEmailSmtp(IConfiguration configuration) : IFournisseurCanal
{
    public Canal Canal => Canal.Email;

    public async Task<EnvoiFournisseur> EnvoyerAsync(Destinataire destinataire, string contenu, string cleIdempotence, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(destinataire);
        var section = configuration.GetSection("Communication:Email");
        if (section["Hote"] is not { Length: > 0 } hote || destinataire.Email is null)
        {
            return new EnvoiFournisseur(false, "E-mail non configuré ou adresse absente.");
        }

        using var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(section["Expediteur"] ?? "ne-pas-repondre@ecole.local"));
        message.To.Add(MailboxAddress.Parse(destinataire.Email));
        message.Subject = section["Objet"] ?? "Message de l'école";
        message.Body = new TextPart("plain") { Text = contenu };
        try
        {
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(hote, section.GetValue("Port", 587), SecureSocketOptions.StartTlsWhenAvailable, cancellationToken);
            if (section["Utilisateur"] is { Length: > 0 } utilisateur)
            {
                await smtp.AuthenticateAsync(utilisateur, section["MotDePasse"] ?? "", cancellationToken);
            }

            await smtp.SendAsync(message, cancellationToken);
            await smtp.DisconnectAsync(true, cancellationToken);
            return EnvoiFournisseur.Ok;
        }
        catch (Exception ex) when (ex is SmtpCommandException or SmtpProtocolException or ServiceNotConnectedException or AuthenticationException or IOException or ParseException)
        {
            return new EnvoiFournisseur(false, ex.Message);
        }
    }
}

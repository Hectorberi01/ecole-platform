using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Notifications;

/// <summary>Utilisateur à prévenir et ses moyens de contact connus au moment de l'envoi.</summary>
public sealed class Destinataire : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Destinataire()
    {
    }
#pragma warning restore CS8618

    private Destinataire(Guid utilisateur, bool aLApplication, string? telephone, string? email)
    {
        Utilisateur = utilisateur;
        ALApplication = aLApplication;
        Telephone = telephone;
        Email = email;
    }

    /// <summary>Identifiant de l'utilisateur (service Identite).</summary>
    public Guid Utilisateur { get; }

    /// <summary>Un jeton push est enregistré pour au moins un appareil.</summary>
    public bool ALApplication { get; }

    /// <summary>Numéro E.164, pour le SMS.</summary>
    public string? Telephone { get; }

    public string? Email { get; }

    public static Result<Destinataire> Depuis(Guid utilisateur, bool aLApplication, string? telephone, string? email)
    {
        if (utilisateur == Guid.Empty)
        {
            throw new ArgumentException("L'utilisateur est obligatoire.", nameof(utilisateur));
        }

        var numero = string.IsNullOrWhiteSpace(telephone) ? null : telephone.Trim();
        var adresse = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        if (!aLApplication && numero is null && adresse is null)
        {
            return NotificationsErrors.DestinataireInjoignable;
        }

        return new Destinataire(utilisateur, aLApplication, numero, adresse);
    }

    public bool PeutRecevoir(Canal canal) => canal switch
    {
        Canal.Push => ALApplication,
        Canal.Sms or Canal.WhatsApp => Telephone is not null,
        Canal.Email => Email is not null,
        _ => false,
    };

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Utilisateur;
        yield return ALApplication;
        yield return Telephone;
        yield return Email;
    }
}

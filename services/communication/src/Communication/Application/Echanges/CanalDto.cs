namespace Communication.Application.Echanges;

/// <summary>Valeurs de Canal acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum CanalDto
{
    Push,
    Sms,
    Email,
    WhatsApp,
}

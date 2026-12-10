using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Messagerie;

public static class MessagerieErrors
{
    public static readonly Error SujetObligatoire = Error.Validation("conversation.sujet-obligatoire", "Le sujet est obligatoire (150 caractères au plus).");

    public static readonly Error TexteInvalide =
        Error.Validation("conversation.texte-invalide", $"Un message fait de 1 à {Message.LongueurMaximale} caractères.");

    public static readonly Error ParticipantsInsuffisants = Error.Validation("conversation.participants-insuffisants", "Une conversation réunit au moins deux personnes.");

    public static readonly Error PasParticipant = Error.Forbidden("conversation.pas-participant", "Seuls les participants écrivent et lisent la conversation.");

    public static readonly Error DejaParticipant = Error.Conflict("conversation.deja-participant", "Cette personne participe déjà.");
}

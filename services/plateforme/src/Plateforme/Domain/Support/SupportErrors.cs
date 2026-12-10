using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.Support;

public static class SupportErrors
{
    public static readonly Error SujetObligatoire = Error.Validation("ticket.sujet-obligatoire", "Le sujet du ticket est obligatoire (150 caractères au plus).");

    public static readonly Error MessageVide = Error.Validation("ticket.message-vide", "Le message est vide.");

    public static readonly Error TicketFerme = Error.Conflict("ticket.ferme", "Le ticket est fermé.");

    public static readonly Error MotifInvalide = Error.Validation("acces-assistance.motif-invalide", $"Le motif d'accès fait de 10 à {MotifAcces.LongueurMaximale} caractères.");

    public static readonly Error FenetreInvalide =
        Error.Validation("acces-assistance.fenetre-invalide", $"Un accès d'assistance dure de quelques minutes à {FenetreAcces.DureeMaximale.TotalHours} heures.");

    public static readonly Error AccesDejaRevoque = Error.Conflict("acces-assistance.deja-revoque", "L'accès est déjà révoqué.");

    public static Error TransitionInterdite(StatutTicket depuis, StatutTicket vers) =>
        Error.Conflict("ticket.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}

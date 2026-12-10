using BuildingBlocks.Domain.Results;

namespace Plateforme.Application;

public static class PlateformeErrors
{
    public static readonly Error EcoleIntrouvable = Error.NotFound("ecole-cliente.introuvable", "École cliente introuvable.");
    public static readonly Error OffreIntrouvable = Error.NotFound("offre.introuvable", "Offre introuvable.");
    public static readonly Error AbonnementIntrouvable = Error.NotFound("abonnement.introuvable", "Abonnement introuvable.");
    public static readonly Error AbonnementEnCours = Error.Conflict("abonnement.en-cours", "L'école a déjà un abonnement en cours.");
    public static readonly Error FactureIntrouvable = Error.NotFound("facture-saas.introuvable", "Facture introuvable.");
    public static readonly Error TicketIntrouvable = Error.NotFound("ticket.introuvable", "Ticket introuvable.");
    public static readonly Error AccesIntrouvable = Error.NotFound("acces-assistance.introuvable", "Accès d'assistance introuvable.");
}

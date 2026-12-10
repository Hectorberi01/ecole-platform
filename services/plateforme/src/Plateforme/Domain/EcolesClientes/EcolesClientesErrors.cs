using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.EcolesClientes;

public static class EcolesClientesErrors
{
    public static readonly Error NomInvalide = Error.Validation("ecole-cliente.nom-invalide", "Le nom de l'école fait de 3 à 150 caractères.");

    public static readonly Error VilleInvalide = Error.Validation("ecole-cliente.ville-invalide", "La ville est obligatoire (100 caractères au plus).");

    public static readonly Error PaysHorsUemoa = Error.Validation("ecole-cliente.pays-hors-uemoa", "Le pays doit être un pays de l'UEMOA (BJ, BF, CI, GW, ML, NE, SN, TG).");

    public static readonly Error ContactInvalide = Error.Validation("ecole-cliente.contact-invalide", "Un contact a un nom, une fonction et un téléphone.");

    public static readonly Error DernierContact = Error.Conflict("ecole-cliente.dernier-contact", "Une école garde au moins un contact.");

    public static readonly Error ContactIntrouvable = Error.NotFound("ecole-cliente.contact-introuvable", "Ce contact n'existe pas.");

    public static readonly Error DureeEssaiInvalide = Error.Validation("ecole-cliente.duree-essai-invalide", "L'essai dure de 1 à 60 jours.");

    public static readonly Error MotifObligatoire = Error.Validation("ecole-cliente.motif-obligatoire", "Le motif est obligatoire.");

    public static Error TransitionInterdite(StatutEcoleCliente depuis, StatutEcoleCliente vers) =>
        Error.Conflict("ecole-cliente.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}

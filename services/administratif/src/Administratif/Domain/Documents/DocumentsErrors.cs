using BuildingBlocks.Domain.Results;

namespace Administratif.Domain.Documents;

public static class DocumentsErrors
{
    public static readonly Error ContenuVide = Error.Validation("document.contenu-vide", "Le contenu figé du document a au moins un champ, sans valeur vide.");

    public static readonly Error PdfInvalide = Error.Validation("document.pdf-invalide", "La référence du PDF est invalide.");

    public static readonly Error MotifObligatoire = Error.Validation("document.motif-obligatoire", "Le motif est obligatoire.");

    public static readonly Error DejaAnnule = Error.Conflict("document.deja-annule", "Le document est déjà annulé.");

    public static readonly Error AutreDemande = Error.Validation("document.autre-demande", "Le document ne correspond pas à la demande (élève ou type).");

    public static Error TransitionInterdite(StatutDemande depuis, StatutDemande vers) =>
        Error.Conflict("demande-document.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}

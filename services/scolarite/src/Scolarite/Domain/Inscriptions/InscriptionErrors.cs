using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Inscriptions;

public static class InscriptionErrors
{
    public static readonly Error AnneeCloturee = Error.Conflict("inscription.annee-cloturee", "L'année scolaire est clôturée.");

    public static readonly Error ClasseHorsAnnee = Error.Validation("inscription.classe-hors-annee", "La classe n'appartient pas à cette année scolaire.");

    public static readonly Error ClasseFermee = Error.Conflict("inscription.classe-fermee", "La classe est fermée.");

    public static readonly Error ClassePleine = Error.Conflict("inscription.classe-pleine", "La classe est pleine.");

    public static readonly Error DejaInscritCetteAnnee =
        Error.Conflict("inscription.deja-inscrit-cette-annee", "L'élève a déjà une inscription en cours ou validée pour cette année scolaire.");

    public static readonly Error TransfertDUnEleveDeLEcole =
        Error.Conflict("inscription.transfert-d-un-eleve-de-l-ecole", "Un élève déjà scolarisé dans l'école ne peut pas y arriver par transfert.");

    public static readonly Error MotifObligatoire =
        Error.Validation("inscription.motif-obligatoire", $"Le motif d'annulation est obligatoire ({Inscription.LongueurMaximaleMotif} caractères au plus).");

    public static readonly Error MemeClasse = Error.Validation("inscription.meme-classe", "L'élève est déjà dans cette classe.");

    public static Error TransitionInterdite(StatutInscription depuis, StatutInscription vers) =>
        Error.Conflict("inscription.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");

    public static Error ChangementDeClasseInterdit(StatutInscription statut) =>
        Error.Conflict("inscription.changement-de-classe-interdit", $"Seule une inscription validée peut changer de classe (état actuel : {statut}).");
}

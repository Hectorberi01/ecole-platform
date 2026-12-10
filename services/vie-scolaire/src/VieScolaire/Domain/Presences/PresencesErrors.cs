using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.Presences;

public static class PresencesErrors
{
    public static readonly Error RetardInvalide = Error.Validation("appel.retard-invalide", "Un retard compte de 1 à 240 minutes.");

    public static readonly Error AppelVide = Error.Validation("appel.vide", "L'appel contient au moins un élève.");

    public static readonly Error EleveEnDouble = Error.Validation("appel.eleve-en-double", "Un élève apparaît deux fois dans l'appel.");

    public static readonly Error RetardSansMinutes = Error.Validation("appel.retard-sans-minutes", "Un retard indique ses minutes ; un présent ou un absent n'en a pas.");

    public static readonly Error AppelValide = Error.Conflict("appel.deja-valide", "L'appel est validé : il ne change plus.");

    public static readonly Error EleveHorsAppel = Error.NotFound("appel.eleve-absent-de-l-appel", "Cet élève ne figure pas dans l'appel de la séance.");

    public static readonly Error RetardSurPresent = Error.Conflict("appel.retard-sur-present", "L'élève était présent : pas de retard à signaler.");

    public static readonly Error PasDAppel = Error.Conflict("appel.absent", "Aucun appel n'a été fait pour cette séance.");

    public static readonly Error SeanceAnnulee = Error.Conflict("appel.seance-annulee", "On ne fait pas l'appel d'une séance annulée.");

    public static readonly Error JustificatifInvalide = Error.Validation("absence.justificatif-invalide", "Le motif du justificatif fait de 3 à 300 caractères.");

    public static readonly Error DejaJustifiee = Error.Conflict("absence.deja-justifiee", "L'absence est déjà justifiée.");

    public static readonly Error JustificatifNonAttendu = Error.Conflict("absence.justificatif-non-attendu", "Un justificatif est déjà en attente ou l'absence est justifiée.");

    public static readonly Error AucunJustificatifDepose = Error.Conflict("absence.aucun-justificatif", "Aucun justificatif en attente de décision.");

    public static readonly Error MotifRefusObligatoire = Error.Validation("absence.motif-refus-obligatoire", "Le motif du refus est obligatoire.");
}

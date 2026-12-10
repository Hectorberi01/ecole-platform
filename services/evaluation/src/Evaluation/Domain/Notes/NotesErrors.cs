using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.Notes;

public static class NotesErrors
{
    public static readonly Error BaremeInvalide = Error.Validation("note.bareme-invalide", "Le barème est un entier de 5 à 100.");

    public static readonly Error NoteHorsBareme = Error.Validation("note.hors-bareme", "La note est comprise entre 0 et le barème, au quart de point près.");

    public static readonly Error EnseignantNonAffecte =
        Error.Forbidden("evaluation.enseignant-non-affecte", "Seul l'enseignant affecté à la classe et à la matière saisit les notes (EV-02).");

    public static readonly Error PasLAuteur = Error.Forbidden("evaluation.pas-l-auteur", "Seul l'enseignant de l'évaluation saisit ses notes.");

    public static readonly Error NotesVerrouillees =
        Error.Conflict("evaluation.notes-verrouillees", "Le bulletin est validé : une modification passe par une demande au censeur.");

    public static readonly Error SaisieVide = Error.Validation("evaluation.saisie-vide", "Aucune note à enregistrer.");

    public static readonly Error EleveEnDouble = Error.Validation("evaluation.eleve-en-double", "Un élève apparaît deux fois dans la saisie.");

    public static readonly Error DejaPubliee = Error.Conflict("evaluation.deja-publiee", "Les notes sont déjà publiées.");

    public static readonly Error AucuneNote = Error.Conflict("evaluation.aucune-note", "Une évaluation sans note ne se publie pas.");

    public static readonly Error PasVerrouillee = Error.Conflict("evaluation.pas-verrouillee", "Sans bulletin validé, l'enseignant modifie la note lui-même.");

    public static readonly Error EleveSansNote = Error.NotFound("evaluation.eleve-sans-note", "Cet élève n'a pas de note dans l'évaluation.");

    public static readonly Error MotifInvalide = Error.Validation("modification-note.motif-invalide", "Le motif fait de 10 à 300 caractères.");

    public static readonly Error AutoApprobation = Error.Forbidden("modification-note.auto-approbation", "Le demandeur n'approuve pas sa propre demande.");

    public static readonly Error AutreEvaluation = Error.Validation("modification-note.autre-evaluation", "La demande ne concerne pas cette évaluation.");

    public static Error TransitionInterdite(StatutDemandeModification depuis, StatutDemandeModification vers) =>
        Error.Conflict("modification-note.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}

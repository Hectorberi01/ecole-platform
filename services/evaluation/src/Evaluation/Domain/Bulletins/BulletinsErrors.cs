using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.Bulletins;

public static class BulletinsErrors
{
    public static readonly Error AppreciationInvalide = Error.Validation("bulletin.appreciation-invalide", "Une appréciation fait de 1 à 300 caractères.");

    public static readonly Error SansLigne = Error.Validation("bulletin.sans-ligne", "Un bulletin a au moins une matière.");

    public static readonly Error MatiereEnDouble = Error.Validation("bulletin.matiere-en-double", "Une matière apparaît deux fois sur le bulletin.");

    public static readonly Error MatiereIntrouvable = Error.NotFound("bulletin.matiere-introuvable", "Cette matière n'est pas sur le bulletin.");

    public static readonly Error Verrouille = Error.Conflict("bulletin.verrouille", "Un bulletin validé est verrouillé (EV-04).");

    public static readonly Error PdfInvalide = Error.Validation("bulletin.pdf-invalide", "La référence du PDF est invalide.");

    public static Error TransitionInterdite(StatutBulletin depuis, StatutBulletin vers) =>
        Error.Conflict("bulletin.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}

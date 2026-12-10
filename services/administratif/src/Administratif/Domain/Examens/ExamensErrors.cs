using BuildingBlocks.Domain.Results;

namespace Administratif.Domain.Examens;

public static class ExamensErrors
{
    public static readonly Error InscriptionsCloses = Error.Conflict("examen.inscriptions-closes", "La date limite d'inscription est dépassée ou la liste est close.");

    public static readonly Error NiveauIncompatible = Error.Validation("examen.niveau-incompatible", "CEP en CM2, BEPC en 3e, BAC en Terminale.");

    public static readonly Error SerieRequise = Error.Validation("examen.serie-requise", "Une candidature au BAC indique la série ; CEP et BEPC n'en ont pas.");

    public static readonly Error AutreSession = Error.Validation("examen.autre-session", "La candidature n'appartient pas à cette session.");

    public static readonly Error ListeVide = Error.Conflict("examen.liste-vide", "La liste des candidats est vide.");

    public static readonly Error MoyenneInvalide = Error.Validation("examen.moyenne-invalide", "La moyenne d'examen va de 0 à 20.");

    public static Error TransitionInterdite(StatutCandidature depuis, StatutCandidature vers) =>
        Error.Conflict("candidature.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}

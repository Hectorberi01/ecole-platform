using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Referentiel;

public static class ClasseErrors
{
    public static readonly Error NomObligatoire = Error.Validation("classe.nom-obligatoire", "Le nom de la classe est obligatoire.");

    public static readonly Error NomTropLong = Error.Validation("classe.nom-trop-long", $"Le nom de la classe dépasse {NomClasse.LongueurMaximale} caractères.");

    public static readonly Error CapaciteInvalide =
        Error.Validation("classe.capacite-invalide", $"La capacité d'une classe est comprise entre 1 et {Capacite.Maximum} élèves.");

    public static readonly Error SerieObligatoire = Error.Validation("classe.serie-obligatoire", "Une classe du second cycle doit avoir une série.");

    public static readonly Error SerieInterdite = Error.Validation("classe.serie-interdite", "Seules les classes du second cycle ont une série.");

    public static readonly Error CapaciteInferieureAEffectif =
        Error.Conflict("classe.capacite-inferieure-a-effectif", "La capacité ne peut pas être inférieure au nombre d'élèves inscrits.");

    public static readonly Error ClasseNonVide = Error.Conflict("classe.non-vide", "Une classe qui compte des élèves inscrits ne peut pas être fermée.");

    public static readonly Error ClasseFermee = Error.Conflict("classe.fermee", "La classe est fermée.");
}

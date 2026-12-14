using BuildingBlocks.Domain.Results;

namespace Identite.Domain.Tenants;

public static class TenantsErrors
{
    public static readonly Error NomInvalide =
        Error.Validation("ecole.nom-invalide", $"Le nom fait de {NomEcole.LongueurMinimale} à {NomEcole.LongueurMaximale} caractères.");

    public static readonly Error BaremeInvalide =
        Error.Validation("ecole.bareme-invalide", "Le barème des notes est 10, 20 ou 100.");

    public static readonly Error DeviseInvalide = Error.Validation("ecole.devise-invalide", "La devise est un code ISO à 3 lettres (XOF dans l'UEMOA).");

    public static readonly Error AdresseInvalide = Error.Validation("ecole.adresse-invalide", $"L'adresse fait au plus {Ecole.LongueurAdresse} caractères.");

    public static readonly Error LogoInvalide = Error.Validation("ecole.logo-invalide", "La référence du logo est invalide.");

    public static readonly Error MotifObligatoire = Error.Validation("ecole.motif-obligatoire", "Le motif de suspension est obligatoire.");

    public static readonly Error EcoleSuspendue = Error.Conflict("ecole.suspendue", "L'école est suspendue.");

    public static Error TransitionInterdite(StatutEcole depuis, StatutEcole vers) =>
        Error.Conflict("ecole.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}

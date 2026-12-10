using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Mobilite;

public static class TransfertErrors
{
    public static readonly Error MemeEcole = Error.Validation("transfert.meme-ecole", "L'école d'origine et la nouvelle école doivent être différentes.");

    public static readonly Error PasDePlace = Error.Conflict("transfert.pas-de-place", "La classe d'accueil n'a plus de place disponible.");

    public static readonly Error MotifReportInvalide =
        Error.Validation("transfert.motif-report-invalide", $"Le motif de report contient 5 à {MotifReport.LongueurMaximale} caractères.");

    public static readonly Error MotifReportAvecMontant =
        Error.Validation("transfert.motif-report-avec-montant", "Le motif de report ne doit contenir aucun chiffre ni montant.");

    public static readonly Error DossierSansEtatCivil = Error.Validation("transfert.dossier-sans-etat-civil", "Le dossier transféré contient toujours l'état civil.");

    public static readonly Error MotifAnnulationObligatoire = Error.Validation("transfert.motif-annulation-obligatoire", "Le motif d'annulation est obligatoire.");

    public static Error TransitionInterdite(StatutTransfert depuis, StatutTransfert vers) =>
        Error.Conflict("transfert.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}

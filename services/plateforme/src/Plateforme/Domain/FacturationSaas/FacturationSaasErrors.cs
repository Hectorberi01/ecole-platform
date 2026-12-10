using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.FacturationSaas;

public static class FacturationSaasErrors
{
    public static readonly Error LigneInvalide =
        Error.Validation("facture-saas.ligne-invalide", "Une ligne a un libellé, une quantité positive et un prix unitaire positif en XOF.");

    public static readonly Error FactureFigee = Error.Conflict("facture-saas.figee", "Une facture émise ne change plus : passez par un avoir.");

    public static readonly Error FactureVide = Error.Conflict("facture-saas.vide", "Une facture sans ligne ne s'émet pas.");

    public static readonly Error EcheanceInvalide = Error.Validation("facture-saas.echeance-invalide", "L'échéance ne précède pas la date d'émission.");

    public static readonly Error MontantInvalide = Error.Validation("facture-saas.montant-invalide", "Le montant est positif, en XOF, et ne dépasse pas le reste dû.");

    public static readonly Error MotifObligatoire = Error.Validation("facture-saas.motif-obligatoire", "Le motif de l'avoir est obligatoire.");

    public static readonly Error PasEncoreEchue = Error.Conflict("facture-saas.pas-encore-echue", "L'échéance n'est pas dépassée.");

    public static Error TransitionInterdite(StatutFactureSaas depuis, StatutFactureSaas vers) =>
        Error.Conflict("facture-saas.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}

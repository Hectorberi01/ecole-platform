using BuildingBlocks.Application.Abstractions;
using Evaluation.Contracts.V1;
using Finance.Contracts.V1;
using Identite.Contracts.V1;
using Rh.Contracts.V1;
using Scolarite.Contracts.V1;
using VieScolaire.Contracts.V1;

namespace Reporting.Application.IntegrationEvents;

/// <summary>Événements suivis par Reporting (projections). Reporting ne publie rien.</summary>
public static class ReportingAbonnements
{
    public static IReadOnlyList<(IntegrationEventDescriptor Descripteur, Type Donnees)> Tous { get; } =
    [
        (new(FinanceTopics.Paiement, FinanceTypesEvenements.PaiementRecu, FinanceTypesEvenements.Version), typeof(PaiementRecu)),
        (new(FinanceTopics.Paiement, FinanceTypesEvenements.RecuAnnule, FinanceTypesEvenements.Version), typeof(RecuAnnule)),
        (new(FinanceTopics.Echeancier, FinanceTypesEvenements.EcheancierCree, FinanceTypesEvenements.Version), typeof(EcheancierCree)),
        (new(FinanceTopics.Echeancier, FinanceTypesEvenements.EcheancesAnnulees, FinanceTypesEvenements.Version), typeof(EcheancesAnnulees)),
        (new(FinanceTopics.Echeancier, FinanceTypesEvenements.FraisAjoutes, FinanceTypesEvenements.Version), typeof(FraisAjoutes)),
        (new(FinanceTopics.Echeancier, FinanceTypesEvenements.EcheanceEnRetard, FinanceTypesEvenements.Version), typeof(EcheanceEnRetard)),
        (new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveInscrit, ScolariteTypesEvenements.Version), typeof(EleveInscrit)),
        (new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveReinscrit, ScolariteTypesEvenements.Version), typeof(EleveReinscrit)),
        (new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveChangeDeClasse, ScolariteTypesEvenements.Version), typeof(EleveChangeDeClasse)),
        (new(ScolariteTopics.Transfert, ScolariteTypesEvenements.EleveTransfere, ScolariteTypesEvenements.Version), typeof(EleveTransfere)),
        (new(ScolariteTopics.Transfert, ScolariteTypesEvenements.EleveAccueilliParTransfert, ScolariteTypesEvenements.Version), typeof(EleveAccueilliParTransfert)),
        (new(RhTopics.Paie, RhTypesEvenements.PaieValidee, RhTypesEvenements.Version), typeof(PaieValidee)),
        (new(VieScolaireTopics.Seance, VieScolaireTypesEvenements.AppelValide, VieScolaireTypesEvenements.Version), typeof(AppelValide)),
        (new(VieScolaireTopics.Absence, VieScolaireTypesEvenements.AbsenceJustifiee, VieScolaireTypesEvenements.Version), typeof(AbsenceJustifiee)),
        (new(EvaluationTopics.Bulletin, EvaluationTypesEvenements.BulletinPublie, EvaluationTypesEvenements.Version), typeof(BulletinPublie)),

        // Annuaire des groupes scolaires (vue consolidée du fondateur).
        (new(IdentiteTopics.Ecole, IdentiteTypesEvenements.EcoleCreee, IdentiteTypesEvenements.Version), typeof(EcoleCreee)),
    ];
}

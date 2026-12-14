using BuildingBlocks.Application.Abstractions;
using Evaluation.Contracts.V1;
using Finance.Contracts.V1;
using Identite.Contracts.V1;
using Plateforme.Contracts.V1;
using Scolarite.Contracts.V1;
using VieScolaire.Contracts.V1;

namespace Communication.Application.IntegrationEvents;

/// <summary>Événements d'autres services consommés par Communication.</summary>
public static class CommunicationAbonnements
{
    public static readonly IntegrationEventDescriptor OtpDemande = new(IdentiteTopics.Otp, IdentiteTypesEvenements.OtpDemande, IdentiteTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor ReinitialisationMotDePasseDemandee = new(IdentiteTopics.Otp, IdentiteTypesEvenements.ReinitialisationMotDePasseDemandee, IdentiteTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor AbsenceSignalee = new(VieScolaireTopics.Absence, VieScolaireTypesEvenements.AbsenceSignalee, VieScolaireTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor RetardSignale = new(VieScolaireTopics.Seance, VieScolaireTypesEvenements.RetardSignale, VieScolaireTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor PaiementEchoue = new(FinanceTopics.Paiement, FinanceTypesEvenements.PaiementEchoue, FinanceTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor SanctionPrononcee = new(VieScolaireTopics.Sanction, VieScolaireTypesEvenements.SanctionPrononcee, VieScolaireTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor NotesPubliees = new(EvaluationTopics.Evaluation, EvaluationTypesEvenements.NotesPubliees, EvaluationTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor BulletinPublie = new(EvaluationTopics.Bulletin, EvaluationTypesEvenements.BulletinPublie, EvaluationTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor EcheanceEnRetard = new(FinanceTopics.Echeancier, FinanceTypesEvenements.EcheanceEnRetard, FinanceTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor RelanceImpayeEnvoyee = new(FinanceTopics.Echeancier, FinanceTypesEvenements.RelanceImpayeEnvoyee, FinanceTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor PaiementRecu = new(FinanceTopics.Paiement, FinanceTypesEvenements.PaiementRecu, FinanceTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor EleveTransfere = new(ScolariteTopics.Transfert, ScolariteTypesEvenements.EleveTransfere, ScolariteTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor CreditsSmsAchetes = new(PlateformeTopics.CreditsSms, PlateformeTypesEvenements.CreditsSmsAchetes, PlateformeTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor AbonnementActive = new(PlateformeTopics.Abonnement, PlateformeTypesEvenements.AbonnementActive, PlateformeTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor AbonnementRenouvele = new(PlateformeTopics.Abonnement, PlateformeTypesEvenements.AbonnementRenouvele, PlateformeTypesEvenements.Version);

    // Alertes de la direction.
    public static readonly IntegrationEventDescriptor SeuilCreditsSmsAtteint = new(PlateformeTopics.CreditsSms, PlateformeTypesEvenements.SeuilCreditsSmsAtteint, PlateformeTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor FactureSaasEmise = new(PlateformeTopics.FactureSaas, PlateformeTypesEvenements.FactureSaasEmise, PlateformeTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor FactureSaasEnRetard = new(PlateformeTopics.FactureSaas, PlateformeTypesEvenements.FactureSaasEnRetard, PlateformeTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor BudgetDepasse = new(FinanceTopics.Budget, FinanceTypesEvenements.BudgetDepasse, FinanceTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor AccesAssistanceAccorde = new(PlateformeTopics.AccesAssistance, PlateformeTypesEvenements.AccesAssistanceAccorde, PlateformeTypesEvenements.Version);

    // Annuaire des contacts (projection de l'infrastructure).
    public static readonly IntegrationEventDescriptor RoleAttribue = new(IdentiteTopics.Utilisateur, IdentiteTypesEvenements.RoleAttribue, IdentiteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor RoleRetire = new(IdentiteTopics.Utilisateur, IdentiteTypesEvenements.RoleRetire, IdentiteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor UtilisateurCree = new(IdentiteTopics.Utilisateur, IdentiteTypesEvenements.UtilisateurCree, IdentiteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor CompteTuteurLie = new(IdentiteTopics.Utilisateur, IdentiteTypesEvenements.CompteTuteurLie, IdentiteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EleveCree = new(ScolariteTopics.Eleve, ScolariteTypesEvenements.EleveCree, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EtatCivilCorrige = new(ScolariteTopics.Eleve, ScolariteTypesEvenements.EtatCivilCorrige, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor TuteurRattache = new(ScolariteTopics.Eleve, ScolariteTypesEvenements.TuteurRattache, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor TuteurDetache = new(ScolariteTopics.Eleve, ScolariteTypesEvenements.TuteurDetache, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EleveInscrit = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveInscrit, ScolariteTypesEvenements.Version);

    /// <summary>Réinscription validée : même effet qu'une inscription (classe de la nouvelle année).</summary>
    public static readonly IntegrationEventDescriptor EleveReinscrit = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveReinscrit, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EleveChangeDeClasse = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveChangeDeClasse, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor InscriptionAnnulee = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.InscriptionAnnulee, ScolariteTypesEvenements.Version);
}

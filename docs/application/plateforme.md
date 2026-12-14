# Plateforme — couche Application

## Commandes

| Cas d'usage | Qui | Notes |
|---|---|---|
| CreerEcoleCliente | admin plateforme | Statut prospect. |
| DemarrerEssai | admin plateforme | 30 jours par défaut ; publie `EcoleProvisionnee`. |
| ActiverAbonnement | admin plateforme | Un an à partir de `Debut`. Prospect provisionné, essai conservé, école suspendue réactivée. Un seul abonnement en cours. Ouvre le portefeuille SMS. |
| SuspendreAbonnement | admin plateforme | Suspend aussi l'école (connexions bloquées). |
| EmettreFacturesSaas | admin, tâche planifiée | Une facture par abonnement non facturé : effectif de l'année la plus récente × prix par élève ; échéance à 30 jours. Effectif nul : la facture attend. |
| EnregistrerPaiementFactureSaas | admin plateforme | Facture soldée : abonnement suspendu et école réactivés. |
| AcheterPackSms | admin plateforme | Pack payé ; publie `CreditsSmsAchetes` (Communication recharge le quota). |
| OuvrirTicket | personnel de direction et d'administration | École courante. |
| AccorderAccesAssistance / RevoquerAcces | fondateur, directeur | Fenêtre de 15 min à 24 h ; ticket de la même école. |
| CompterEleveFacture (interne) | EleveInscrit, EleveReinscrit | Idempotente ; un élève réinscrit compte dans l'effectif de la nouvelle année. |
| RetirerEleveFacture (interne) | EleveTransfere | École d'origine. |
| DebiterSms (interne) | NotificationEnvoyee (canal Sms) | Idempotente par notification. |

## Requêtes

| Requête | Qui |
|---|---|
| ListerEcolesClientes | admin plateforme (paginée, statut, recherche) |
| ObtenirConsommation | fondateur, directeur, intendant |
| TelechargerFactureSaas | fondateur, directeur, intendant (PDF, école courante) |

## Ports

`IEcoleClienteRepository`, `IOffreRepository`, `IAbonnementRepository`, `IFactureSaasRepository` (séquence sans trou), `IEffectifFactureRepository`, `IPortefeuilleSmsRepository`, `ITicketSupportRepository`, `IAccesAssistanceRepository`, `ILecteurPlateforme`, `IGenerateurPdf` (commun).

## Hypothèses et questions ouvertes

- La facture annuelle porte sur l'effectif inscrit au jour de la tâche planifiée (fin octobre conseillée).
- Un élève transféré est facturé à l'école qui l'accueille.
- Un SMS sans crédit acheté relève du quota mensuel de l'offre, géré par Communication : il n'est pas débité. Ordre de consommation (quota puis packs) à confirmer.
- La fin d'un essai sans abonnement n'est pas automatique : l'admin suspend l'école.

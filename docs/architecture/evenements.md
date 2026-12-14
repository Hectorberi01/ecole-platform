# Catalogue des événements d'intégration

Chaque contrat publié sur Kafka est une promesse de compatibilité. Ce catalogue dit, pour chacun, pourquoi il existe.
Il est généré à partir du code (descripteurs `*Evenements` et `*Abonnements`) puis annoté ; à tenir à jour avec chaque nouvel événement.

| Statut | Sens |
|---|---|
| Consommé | Au moins un autre service s'y abonne. |
| Interne | Lu par le service lui-même (action après le commit) ou sans usage hors du service. |
| Audit | Trace métier ou de sécurité gardée 400 jours : relecture, futures projections, enquêtes. Pas de consommateur attendu. |
| Doublon | Répète un événement d'un autre service : retrait proposé. |
| Piste | Consommateur utile identifié, pas encore branché. |

Rétention : 400 jours par défaut (relecture de l'année en cours et de la précédente), 7 jours pour les `.retry`, 1 heure pour `identite.otp.v1`.



## Administratif

| Événement | Statut | Consommateurs ou raison |
|---|---|---|
| DocumentDelivre | Interne | auto-abonnement : génération du PDF après le commit |
| DocumentAnnule | Audit |  |
| CarteEleveEmise | Audit |  |
| CandidatsInscrits | Audit |  |
| ResultatExamenEnregistre | Audit |  |
| DossierArchiveMisAJour | Audit |  |

## Communication

| Événement | Statut | Consommateurs ou raison |
|---|---|---|
| NotificationEnvoyee | Consommé | Plateforme |
| NotificationEchouee | Audit |  |
| ModeleMessageModifie | Interne | configuration locale ; retrait proposé |
| PreferencesModifiees | Interne | configuration locale ; retrait proposé |
| MessageEnvoye | Audit |  |
| AnnoncePubliee | Audit |  |
| RendezVousConfirme | Audit |  |
| QuotaSmsEpuise | Piste | Plateforme : proposer un pack ; direction prévenue |

## Évaluation

| Événement | Statut | Consommateurs ou raison |
|---|---|---|
| PlanEvaluationModifie | Audit |  |
| NotesSaisies | Audit |  |
| NotesPubliees | Consommé | Communication |
| ModificationNoteDemandee | Audit |  |
| ModificationNoteApprouvee | Audit |  |
| BulletinValide | Audit |  |
| BulletinPublie | Consommé | Administratif, Communication, Reporting |
| ConseilDeClasseCloture | Audit |  |
| DecisionConseilPrise | Consommé | Administratif, Scolarité |
| BulletinRecuEnregistre | Audit |  |

## Finance

| Événement | Statut | Consommateurs ou raison |
|---|---|---|
| GrilleTarifairePubliee | Audit |  |
| EcheancierCree | Consommé | Reporting |
| EcheanceEnRetard | Consommé | Communication, Reporting |
| EcheancesAnnulees | Consommé | Reporting |
| RelanceImpayeEnvoyee | Consommé | Communication (SMS de relance d'un impayé) |
| FraisInscriptionPayes | Consommé | Scolarité |
| PaiementRecu | Consommé | Communication, Reporting |
| PaiementEchoue | Consommé | Communication |
| RecuAnnule | Consommé | Reporting |
| CaisseOuverte | Audit |  |
| CaisseCloturee | Audit |  |
| DepenseEnregistree | Audit |  |
| BudgetDepasse | Consommé | Communication |
| EcritureEnregistree | Audit |  |

## Identité

| Événement | Statut | Consommateurs ou raison |
|---|---|---|
| EcoleCreee | Consommé | Reporting, Scolarité |
| ParametresEcoleModifies | Audit |  |
| EcoleSuspendue | Doublon | application de Plateforme.EcoleSuspendue ; retrait proposé |
| EcoleReactivee | Doublon | application de Plateforme.EcoleReactivee ; retrait proposé |
| UtilisateurCree | Consommé | Communication |
| UtilisateurBloque | Audit |  |
| UtilisateurDebloque | Audit |  |
| RoleAttribue | Consommé | Communication |
| RoleRetire | Consommé | Communication |
| SessionRevoquee | Audit |  |
| OtpDemande | Consommé | Communication |
| ReinitialisationMotDePasseDemandee | Consommé | Communication (code de mot de passe par e-mail ; topic otp, rétention 1 heure) |
| CompteTuteurLie | Consommé | Communication, Scolarité |

## Plateforme

| Événement | Statut | Consommateurs ou raison |
|---|---|---|
| EcoleProvisionnee | Consommé | Identité |
| EcoleSuspendue | Consommé | Identité |
| EcoleReactivee | Consommé | Identité |
| EcoleResiliee | Consommé | Identité |
| AbonnementActive | Consommé | Communication |
| AbonnementSuspendu | Audit |  |
| AbonnementRenouvele | Consommé | Communication |
| FactureSaasEmise | Consommé | Communication |
| FactureSaasPayee | Audit |  |
| FactureSaasEnRetard | Consommé | Communication |
| CreditsSmsAchetes | Consommé | Communication |
| SeuilCreditsSmsAtteint | Consommé | Communication |
| AccesAssistanceAccorde | Consommé | Communication |
| AccesAssistanceRevoque | Audit |  |

## RH

| Événement | Statut | Consommateurs ou raison |
|---|---|---|
| PersonnelEmbauche | Consommé | Identité |
| PersonnelSorti | Consommé | Identité |
| ContratSigne | Audit |  |
| ContratTermine | Audit |  |
| EnseignantAffecte | Consommé | Évaluation, Vie scolaire |
| AffectationRetiree | Consommé | Évaluation, Vie scolaire |
| FeuilleDHeuresValidee | Audit |  |
| CongeAccorde | Audit |  |
| PaieValidee | Consommé | Reporting |
| PaiePayee | Audit |  |

## Scolarité

| Événement | Statut | Consommateurs ou raison |
|---|---|---|
| EleveCree | Consommé | Administratif, Communication |
| EtatCivilCorrige | Consommé | Administratif, Communication |
| TuteurRattache | Consommé | Communication, Identité |
| TuteurDetache | Consommé | Communication |
| InscriptionDemandee | Consommé | Administratif |
| EleveInscrit | Consommé | Administratif, Communication, Évaluation, Finance, Plateforme, Reporting, Vie scolaire |
| EleveReinscrit | Consommé | Administratif, Communication, Évaluation, Finance, Plateforme, Reporting, Vie scolaire (même effet qu'EleveInscrit) |
| InscriptionAnnulee | Consommé | Communication |
| InscriptionTransferee | Audit |  |
| EleveChangeDeClasse | Consommé | Administratif, Communication, Reporting |
| ClasseCreee | Consommé | Administratif, Évaluation |
| ClasseFermee | Piste | Évaluation, Vie scolaire : fermer les ressources de la classe |
| AnneeScolaireOuverte | Audit |  |
| AnneeScolaireCloturee | Piste | Évaluation, Finance : clôturer l'année |
| TransfertDemande | Audit |  |
| TransfertConsenti | Audit |  |
| TransfertAccepte | Audit |  |
| TransfertDiffere | Audit |  |
| EleveLibere | Interne | auto-abonnement : clôture du transfert dans l'école d'origine |
| DossierTransfere | Interne | auto-abonnement : accueil de l'élève dans l'école d'accueil |
| EleveTransfere | Consommé | Administratif, Communication, Évaluation, Identité, Plateforme, Reporting, Vie scolaire |
| EleveAccueilliParTransfert | Consommé | Évaluation, Reporting |
| EffectifConstate | Consommé | Plateforme |
| TransfertAnnule | Audit |  |

## Vie scolaire

| Événement | Statut | Consommateurs ou raison |
|---|---|---|
| EmploiDuTempsPublie | Audit |  |
| SeanceEffectuee | Consommé | RH |
| SeanceAnnulee | Piste | Communication : prévenir les parents |
| AppelValide | Consommé | Reporting |
| AbsenceSignalee | Consommé | Communication |
| RetardSignale | Consommé | Communication |
| AbsenceJustifiee | Consommé | Reporting |
| IncidentSignale | Audit |  |
| SanctionPrononcee | Consommé | Communication |
| DevoirDonne | Piste | Communication : prévenir élèves et parents |

## Bilan

53 consommé, 42 audit, 5 interne, 5 piste, 2 doublon (107 événements).

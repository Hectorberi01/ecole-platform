# Domaine Reporting

Code : `services/reporting/src/Reporting/Domain/`. Tests : `services/reporting/tests/Reporting.Tests/Domain/`.

Exigences couvertes : RE-01 (encaissé vs attendu, impayés par classe, effectifs, masse salariale), RE-02 (consolidation d'un groupe). RE-03 (statistiques ministère, exports planifiés) est au lot suivant.

Comme le prévoit le cahier, Reporting n'a AUCUN agrégat : des projections en lecture seule, alimentées par les événements des autres services, et deux services de domaine. Il ne publie aucun événement. Chaque projection appartient à une école (`ITenantOwned`). Le domaine ne référence pas les contrats des autres services : l'Application traduit chaque événement reçu en appel de méthode.

## Projections

| Projection | Alimentée par | Sert à |
|---|---|---|
| `EncaissementsParJour` (école, jour) | `PaiementRecu`, `RecuAnnule` | encaissé net du jour |
| `SituationFinanciereEleve` (élève) | `EcheancierCree`, `PaiementRecu`, `RecuAnnule`, `EcheanceEnRetard`, `EcheancesAnnulees`, `EleveInscrit` (classe) | attendu, reste dû, impayés par classe et par famille |
| `EffectifClasse` (classe) | `EleveInscrit`, `EleveReinscrit`, `InscriptionTransferee`, `InscriptionAnnulee`, `EleveChangeDeClasse` | effectifs, nouveaux, réinscrits, mouvements |
| `MasseSalarialeMois` (école, mois) | `PaieValidee` | ratio masse salariale / recettes |
| `PresencesClasseMois` (classe, mois) | `AppelValide` | taux d'absentéisme |
| `ResultatsClassePeriode` (classe, période) | `BulletinPublie`, `DecisionConseilPrise` | moyenne de classe, taux de réussite, passages et redoublements |
| `MouvementsTransfertMois` (école, mois) | `EleveAccueilliParTransfert`, `EleveTransfere` | entrées et sorties par transfert |

Règles :
- un reçu annulé diminue l'encaissé du jour de l'annulation (contre-écriture) ;
- un élève est en impayé quand il a au moins une échéance en retard et un reste dû ; les échéances annulées à son départ ne sont plus dues ;
- un bulletin sans moyenne n'entre pas dans les taux ; réussite = moyenne ≥ 10 ;
- taux d'absentéisme = absents / élèves appelés.

## Services de domaine

**CalculateurIndicateurs** : tableau de bord d'une école (`IndicateursEcole`) : encaissé, attendu, taux de recouvrement, impayés (total et par classe), effectif, masse salariale et ratio sur les recettes, absentéisme, réussite. Refuse des projections d'une autre école.

**ConsolidateurGroupe** : additionne montants et effectifs des écoles d'un groupe ; les taux sont recalculés sur les totaux (jamais une moyenne de taux) ; une école n'est comptée qu'une fois.

Taux en pourcentage à une décimale, arrondi au plus proche.

## Hypothèses

- L'idempotence (un événement traité une fois) est garantie par l'inbox, pas par les projections.
- La période des indicateurs (jour, mois, année scolaire) est choisie par l'Application en sélectionnant les projections.
- Le fondateur d'un groupe reçoit les indicateurs de toutes ses écoles ; l'appartenance au groupe vient d'Identite (`EcoleCreee`).

## Questions ouvertes

- RE-03 : liste exacte des statistiques ministère (effectifs par sexe et âge, taux de passage...) : les contrats actuels ne portent ni sexe ni âge.
- Un reçu annulé doit-il corriger le jour du paiement d'origine plutôt que le jour de l'annulation ?

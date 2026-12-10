# Domaine RH et paie

Code : `services/rh/src/Rh/Domain/`. Tests : `services/rh/tests/Rh.Tests/Domain/`. Événements publiés : `services/rh/src/Contracts/V1/`.

Exigences couvertes : RH-01 (personnel, affectations enseignant × classe × matière), RH-02 (contrats titulaires et vacataires, taux horaire), RH-03 (heures des vacataires), RH-04 (bulletins de paie avec primes, retenues, avances ; paie validée figée).

Tous les agrégats appartiennent à une école (`ITenantOwned`). Salaires et taux sont des données sensibles : jamais dans un événement d'intégration, chiffrés par l'infrastructure.

## Glossaire

| Terme | Définition |
|---|---|
| Employé | Membre du personnel, lié ou non à son compte utilisateur (Identite). |
| Poste | Fonction occupée (enseignant, surveillance, intendance...) ; plusieurs possibles en même temps. |
| Contrat | Titulaire (salaire mensuel), CDD (salaire, date de fin) ou vacataire (taux horaire). |
| Affectation | Enseignant × classe × matière pour une année : donne le droit de saisir les notes. |
| Code matière | Identifiant partagé avec Evaluation : MATHS, FRANCAIS, SVT... |
| Feuille d'heures | Séances effectuées par un vacataire dans le mois. |
| Période de paie | Paie d'un mois pour toute l'école ; un bulletin par employé. |
| Avance | Somme versée avant la paie, déduite du net. |

## Agrégats et invariants

### Personnel

**Employe** (`EmployeId`), entité **Poste**
- Nom et prénoms obligatoires ; un poste du même type à la fois ; un employé actif garde au moins un poste.
- La sortie termine tous les postes ; un employé sorti ne reçoit plus de poste ni de contrat.

### Contrats

**Contrat** (`ContratId`), VO `SalaireMensuel`, `TauxHoraire`, `PeriodeContrat`
- Titulaire et CDD : salaire mensuel, pas de taux ; vacataire : taux, pas de salaire ; un CDD a une fin.
- Un seul contrat en cours par employé ; terminé, il ne bouge plus.

### Affectations

**Affectation** (`AffectationId`)
- Seul un employé actif qui occupe le poste d'enseignant est affecté.
- Une matière d'une classe n'a qu'un enseignant à la fois (pour une année) ; code matière de 2 à 20 caractères.

### Temps

**FeuilleDHeures** (`FeuilleDHeuresId`), entité **LigneHeures**, VO `HeuresEffectuees`
- Une séance (SeanceId de Vie scolaire) n'est comptée qu'une fois et appartient au mois de la feuille.
- Brouillon → soumise → validée ; un rejet (avec motif) la renvoie en brouillon.

**Conge** (`CongeId`)
- Fin après début ; deux congés accordés au même employé ne se chevauchent pas ; annulation avant le premier jour.

### Paie

**PeriodeDePaie** (`PeriodeDePaieId`), entités **BulletinDePaie**, **Prime**, **Retenue**, **Avance**, VO `MoisPaie`, `PlafondAvance`
- Un bulletin par employé ; net = base + primes − retenues − avances, jamais négatif à la validation.
- Avances du mois plafonnées (par défaut la moitié du salaire de base).
- Validée, la paie est figée (RH-04) ; payée seulement après validation.

Service **CalculateurPaie** : salaire mensuel au prorata des jours sous contrat ; vacataire = minutes d'une feuille VALIDÉE × taux / 60 (arrondi au franc inférieur).

## Machines à états

```mermaid
stateDiagram-v2
    direction LR
    state "FeuilleDHeures" as F {
        [*] --> Brouillon : Ouvrir
        Brouillon --> Soumise : Soumettre (au moins une séance)
        Soumise --> Brouillon : Rejeter(motif)
        Soumise --> Validee : Valider
    }
    state "PeriodeDePaie" as P {
        [*] --> Brouillon : Ouvrir
        Brouillon --> Validee : Valider (nets positifs)
        Validee --> Payee : MarquerPayee
    }
    state "Conge" as C {
        [*] --> Demande : Demander
        Demande --> Accorde : Accorder (sans chevauchement)
        Demande --> Refuse : Refuser
        Demande --> Annule : Annuler (avant le début)
        Accorde --> Annule : Annuler (avant le début)
    }
```

## Événements

| Agrégat | Événements (domaine et contrat V1) | Topic |
|---|---|---|
| Employe | `PersonnelEmbauche`, `PersonnelSorti` | `rh.employe.v1` |
| Contrat | `ContratSigne`, `ContratTermine` (sans montant) | `rh.contrat.v1` |
| Affectation | `EnseignantAffecte`, `AffectationRetiree` | `rh.affectation.v1` |
| FeuilleDHeures | `FeuilleDHeuresValidee` | `rh.feuille-heures.v1` |
| Conge | `CongeAccorde` | `rh.conge.v1` |
| PeriodeDePaie | `PaieValidee` (masse salariale de l'école), `PaiePayee` | `rh.paie.v1` |

## Hypothèses

- Les matières sont identifiées par un code texte partagé avec Evaluation (pas d'identifiant technique commun).
- Prorata calendaire (jours du mois), pas en jours ouvrés.
- Les cotisations sociales (CNSS) et l'impôt sur le salaire sont saisis comme retenues, faute de règles de calcul fournies.

## Questions ouvertes

- Barèmes CNSS et ITS du Bénin à intégrer au calculateur ?
- Plafond d'avance : 50 % par défaut, paramétrable par école ?
- Un vacataire est-il payé sur les séances effectuées (Vie scolaire) ou sur les heures déclarées puis validées ? Le modèle prend les séances effectuées, validées par le censeur.

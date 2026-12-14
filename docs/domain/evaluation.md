# Domaine Evaluation

Code : `services/evaluation/src/Evaluation/Domain/`. Tests : `services/evaluation/tests/Evaluation.Tests/Domain/`. Événements publiés : `services/evaluation/src/Contracts/V1/`.

Exigences couvertes : EV-01 (matières et coefficients), EV-02 (saisie par l'enseignant affecté, y compris hors ligne), EV-03 (moyennes et rangs selon l'arrondi de l'école), EV-04 (bulletins validés puis publiés, verrouillés), EV-05 (traçabilité des notes), EV-06 (conseil de classe). Transfert : bulletins reçus en lecture seule, pris en compte ou non dans la moyenne annuelle.

Tous les agrégats appartiennent à une école (`ITenantOwned`).

## Glossaire

| Terme | Définition |
|---|---|
| Plan d'évaluation | Matières, coefficients et poids des types d'évaluation d'un niveau (et d'une série) pour une année. |
| Code matière | MATHS, FRANCAIS... partagé avec RH (affectations). |
| Évaluation | Interrogation, devoir ou composition d'une classe dans une matière, pour une période. |
| Barème | Note maximale d'une évaluation (une interrogation peut être sur 10). |
| Verrouillage | Après validation du bulletin : la note ne change plus sans l'accord du censeur. |
| Demande de modification | Correction d'une note verrouillée, approuvée ou rejetée par le censeur. |
| Moyenne | Sur 20, arrondie selon la règle de l'école. |
| Rang | Place dans la classe ; les ex æquo partagent la place, la suivante est sautée. |
| Bulletin reçu | Bulletin d'une période passée dans une autre école. |

## Agrégats et invariants

### Programme

**PlanEvaluation** (`PlanEvaluationId`), entité **MatiereCoefficient**, VO `CodeMatiere`, `Coefficient`, `PoidsTypesEvaluation`
- Une matière par code ; coefficient entier de 1 à 10 ; poids des trois types positifs, total 100 (par défaut 25/25/50).

### Notes

**Evaluation** (`EvaluationId`), entité **NoteEleve**, VO `Note`, `Bareme`, `TraceModification`
- Planifiée seulement par un enseignant affecté à la classe et à la matière ; seul lui saisit.
- Note entre 0 et le barème, au quart de point ; nulle = absent ; un élève une fois par saisie.
- Toute correction est tracée (auteur, date, ancienne et nouvelle valeur).
- Publication unique ; verrouillée, plus de saisie directe.

**DemandeModificationNote** (`DemandeModificationNoteId`), VO `MotifModification`
- Seulement sur une évaluation verrouillée ; motif de 10 à 300 caractères ; le demandeur n'approuve pas sa propre demande.
- Une fois approuvée, l'évaluation applique la nouvelle note (tracée).

### Calcul

VO `Moyenne`, `Rang`, `RegleArrondi` (0 à 2 décimales ; au plus proche, inférieur ou supérieur).

Service **CalculateurMoyennes** :
- moyenne matière = moyenne par type (sur 20), pondérée par les poids ; un type sans note ne compte pas ; absences ignorées ;
- moyenne générale = moyennes pondérées par les coefficients ; une matière sans moyenne ne compte pas ;
- rangs par moyenne décroissante, ex æquo gérés ;
- moyenne annuelle = moyenne des périodes, y compris les bulletins reçus pris en compte.

### Bulletins

**Bulletin** (`BulletinId`), entité **LigneBulletin**, VO `Appreciation`
- Au moins une matière, pas de doublon ; appréciations en brouillon seulement.
- Validé (censeur ou directeur) : verrouillé ; publié seulement après validation, avec son PDF.

### ConseilDeClasse

**ConseilDeClasse** (`ConseilDeClasseId`), entité **DecisionEleve**
- Par élève, au plus une distinction, une sanction et une orientation ; une nouvelle décision remplace celle de sa catégorie ; l'orientation (passage, redoublement, exclusion) au conseil de fin d'année.
- Les décisions sont publiées à la clôture ; clôturé, le conseil est figé.

### BulletinsExternes

**BulletinRecu** (`BulletinRecuId`), entité **LigneBulletinRecu**, VO `EcoleOrigine`
- Période obligatoire ; moyennes de 0 à 20 ; hors plateforme, le scan est obligatoire.
- Saisi d'après le papier : année, classe, rang et effectif ensemble (rang ≤ effectif), appréciation ; seul un bulletin saisi se retire.

## Machines à états

```mermaid
stateDiagram-v2
    direction LR
    state "NoteEleve" as N {
        [*] --> Saisie : SaisirNotes
        Saisie --> Publiee : Publier
        Saisie --> Verrouillee : Verrouiller (bulletin validé)
        Publiee --> Verrouillee : Verrouiller (bulletin validé)
    }
    state "DemandeModificationNote" as D {
        [*] --> EnAttente : Demander
        EnAttente --> Approuvee : Approuver (censeur)
        EnAttente --> Rejetee : Rejeter (censeur)
    }
    state "Bulletin" as B {
        [*] --> Brouillon : Generer
        Brouillon --> Valide : Valider
        Valide --> Publie : Publier(pdf)
    }
```

## Événements

| Agrégat | Événements (domaine et contrat V1) | Topic |
|---|---|---|
| PlanEvaluation | `PlanEvaluationModifie` | `evaluation.plan-evaluation.v1` |
| Evaluation | `NotesSaisies`, `NotesPubliees` | `evaluation.evaluation.v1` |
| DemandeModificationNote | `ModificationNoteDemandee`, `ModificationNoteApprouvee` | `evaluation.modification-note.v1` |
| Bulletin | `BulletinValide`, `BulletinPublie` (moyenne en centièmes) | `evaluation.bulletin.v1` |
| ConseilDeClasse | `ConseilDeClasseCloture`, `DecisionConseilPrise` | `evaluation.conseil-de-classe.v1` |
| BulletinRecu | `BulletinRecuEnregistre` | `evaluation.bulletin-recu.v1` |

Les notes elles-mêmes ne quittent pas le service ; la moyenne publiée voyage en entier (centièmes) car les contrats n'ont pas de décimal.

## Hypothèses

- Pondération par type d'évaluation plutôt qu'une formule béninoise fixe : les règles exactes sont à recueillir auprès des écoles pilotes (point ouvert du cahier).
- Notes au quart de point ; moyenne bornée à 20 ; rang calculé sur les élèves qui ont une moyenne.
- Le verrouillage de toutes les évaluations de la période suit l'événement `BulletinValide` (orchestration Application).

## Questions ouvertes

- Formule officielle des moyennes (MI + DS + Compo) et règles d'arrondi des écoles pilotes.
- Moyenne annuelle : pondération des trimestres (souvent égale, parfois T3 double) ?
- Qui peut valider un bulletin : censeur seul, ou aussi le directeur ?

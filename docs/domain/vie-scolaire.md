# Domaine Vie scolaire

Code : `services/vie-scolaire/src/VieScolaire/Domain/`. Tests : `services/vie-scolaire/tests/VieScolaire.Tests/Domain/`. Événements publiés : `services/vie-scolaire/src/Contracts/V1/`.

Exigences couvertes : VS-01 (appel par séance, hors ligne), VS-02 (absences, retards, justificatifs), VS-03 (alerte du parent le jour même, via `AbsenceSignalee`), VS-04 (emploi du temps sans double réservation), VS-05 (incidents, sanctions, cahier de textes).

Tous les agrégats appartiennent à une école (`ITenantOwned`).

## Glossaire

| Terme | Définition |
|---|---|
| Emploi du temps | Semaine type d'une classe : créneaux jour × horaire × matière × enseignant × salle. |
| Séance | Cours daté ; porte l'appel ; prévue, effectuée ou annulée. |
| Appel | Présent, absent ou en retard pour chaque élève ; refait librement, puis validé et figé. |
| Absence | Absence d'un élève à une séance ; justifiée ou non. |
| Justificatif | Motif du parent et, éventuellement, document (certificat). |
| Incident | Fait signalé, d'une gravité de 1 à 4, impliquant des élèves. |
| Sanction | Avertissement, retenue (heures), travail d'intérêt général, exclusion temporaire (jours) ou définitive. |
| Cahier de textes | Contenu d'une séance et devoirs donnés. |

## Agrégats et invariants

### EmploiDuTemps

**EmploiDuTemps** (`EmploiDuTempsId`), entité **Creneau**, VO `CreneauHoraire`, `Salle`
- Créneau de 15 minutes à 4 heures, entre 6 h et 20 h (fin exclue) ; deux cours d'une classe ne se chevauchent pas.
- Publié seulement sans conflit avec les autres classes de la même année ; toute modification le repasse en brouillon.

Service **DetecteurConflits** : un enseignant ou une salle (casse ignorée) réservés deux fois au même moment.

**Seance** (`SeanceId`), entité **Appel** et ses **PresenceEleve**
- Appel non vide, un élève une fois ; un retard a ses minutes (1 à 240), les autres non.
- Appel refait tant qu'il n'est pas validé (synchronisation hors ligne : la dernière version l'emporte) ; validé, il est figé.
- Effectuée seulement après un appel validé ; une séance annulée (motif) n'a pas d'appel.

### Presences

**Absence** (`AbsenceId`), VO `Justificatif`, `MinutesRetard`
- Créée pour chaque absent d'un appel validé ; justifiée une seule fois.

### Discipline

**Incident** (`IncidentId`), VO `Gravite` : description de 5 à 2000 caractères, au moins un élève, jamais daté dans le futur.

**Sanction** (`SanctionId`), VO `DureeSanction`
- Retenue et exclusion temporaire ont une durée (1 à 15), les autres non.
- Une exclusion exige un incident de gravité 3 ou 4 qui implique l'élève.
- Prononcée → exécutée ou annulée (motif).

### CahierDeTextes

**EntreeCahierDeTextes** (`EntreeCahierDeTextesId`), entité **Devoir**, VO `DateRemise`
- Contenu de 3 à 4000 caractères ; seul l'enseignant auteur corrige ou donne un devoir ; un devoir se rend après la séance.

## Machines à états

```mermaid
stateDiagram-v2
    direction LR
    state "Seance" as S {
        [*] --> Prevue : Planifier
        Prevue --> Prevue : FaireAppel / ValiderAppel
        Prevue --> Effectuee : Effectuer (appel validé)
        Prevue --> Annulee : Annuler(motif)
    }
    state "Absence" as A {
        [*] --> NonJustifiee : DepuisAppel
        NonJustifiee --> Justifiee : Justifier
    }
    state "Sanction" as X {
        [*] --> Prononcee : Prononcer
        Prononcee --> Executee : Executer
        Prononcee --> Annulee : Annuler(motif)
    }
```

## Événements

| Agrégat | Événements (domaine et contrat V1) | Topic |
|---|---|---|
| EmploiDuTemps | `EmploiDuTempsPublie` | `vie-scolaire.emploi-du-temps.v1` |
| Seance | `AppelValide`, `RetardSignale`, `SeanceEffectuee` (durée, pour la paie des vacataires), `SeanceAnnulee` | `vie-scolaire.seance.v1` |
| Absence | `AbsenceSignalee`, `AbsenceJustifiee` | `vie-scolaire.absence.v1` |
| Incident / Sanction | `IncidentSignale` / `SanctionPrononcee` | `vie-scolaire.incident.v1` / `vie-scolaire.sanction.v1` |
| EntreeCahierDeTextes | `DevoirDonne` | `vie-scolaire.cahier-de-textes.v1` |

Ni motif médical, ni description d'incident dans les contrats ; les sanctions ne sont jamais transmises lors d'un transfert.

## Hypothèses

- L'appel hors ligne arrive en entier : la dernière version remplace la précédente tant qu'il n'est pas validé.
- Une absence par séance manquée (pas d'absence à la demi-journée).
- Les séances sont générées depuis l'emploi du temps publié par l'Application (une par créneau et par jour de cours).

## Questions ouvertes

- Délai de justification d'une absence (48 h ? 7 jours ?) et justification par le parent depuis l'app.
- Seuil de retard qui compte comme absence ?
- Qui prononce une exclusion : directeur seul, ou conseil de discipline ?

## Ajouts (couche Application)

- Absence : le parent dépose un justificatif (`DeposerJustificatif`), la vie scolaire l'accepte (`Justifiee`, `AbsenceJustifiee`) ou le refuse avec un motif (`JustificatifRefuse`) ; un nouveau dépôt reste possible après un refus. `Justifier` reste pour une justification directe par le personnel.
- Sanction : proposée (`Proposer`, statut `Proposee`, aucun événement) puis validée par la direction (`Valider`, `SanctionPrononcee`) ou annulée avec motif. `Prononcer` reste pour la direction.

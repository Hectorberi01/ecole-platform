# Vie scolaire — couche Application

| Cas d'usage | Qui | Notes |
|---|---|---|
| DefinirEmploiDuTemps / PublierEmploiDuTemps | direction, censeur | Publication refusée en cas de conflit d'enseignant ou de salle. |
| GenererSeances | censeur, tâche hebdomadaire | Semaine du lundi donné ; idempotente. |
| ValiderAppel | enseignant, surveillant | Hors ligne. Absences signalées, retards comptés, séance effectuée (heures de l'employé). |
| JustifierAbsence | parent | Dépôt du justificatif. |
| DeciderJustificatif | surveillant, censeur, directeur | Accepte, ou refuse avec motif. |
| SignalerIncident | surveillant, enseignant, direction | |
| ProposerSanction / ValiderSanction | surveillant, enseignant, censeur / direction | Parents prévenus seulement à la validation. |
| RemplirCahierDeTextes | enseignant | Devoir éventuel. |

Requêtes : ObtenirEmploiDuTemps, AbsentsDuJour, DevoirsAFaire.

Hypothèses : un retard se saisit dans l'appel (état Retard et minutes), pas de commande séparée ; les enseignants des créneaux sont désignés par leur compte ; le contrôle parent-enfant du justificatif est à brancher.

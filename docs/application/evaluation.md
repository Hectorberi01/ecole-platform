# Évaluation — couche Application

| Cas d'usage | Qui | Notes |
|---|---|---|
| DefinirPlanEvaluation | direction, censeur | Matières, coefficients, poids des types (en %, total 100). |
| CreerEvaluation | enseignant affecté | |
| SaisirNotes | enseignant | Lot, hors ligne ; valeur nulle = absent. |
| PublierNotes | enseignant, censeur | Parents prévenus. |
| DemanderModificationNote / ApprouverModificationNote | enseignant / censeur, directeur | Après publication. |
| GenererBulletinsClasse | direction, censeur | Moyennes par matière (notes publiées), générale, rangs ; arrondi 2 décimales au plus proche. Idempotente. |
| ValiderBulletins / PublierBulletins | direction (/ censeur) | PDF généré et stocké, puis publié. |
| EnregistrerDecisionsConseil / CloturerConseilDeClasse | direction, censeur | `DecisionConseilPrise` propose la réinscription (Scolarité). |
| ImporterBulletinsRecus (interne) | EleveAccueilliParTransfert | Bulletins publiés à l'origine enregistrés comme reçus. |

Requêtes : ObtenirNotesEleve, SuiviSaisieNotes, ObtenirBulletin (PDF stocké).

Copies locales (`IReferentielLocal`) : classes (ClasseCreee), élèves (EleveInscrit, EleveReinscrit), affectations (EnseignantAffecte, AffectationRetiree), départs (EleveTransfere). Écrites directement par les handlers (données de référence, sans agrégat).

Questions ouvertes : règle d'arrondi par école ; contrôle parent-enfant des notes à brancher (comme Scolarité).

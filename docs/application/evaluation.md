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
| EnregistrerDecisionsConseil / RetirerDecisionConseil | direction, censeur | Une décision par catégorie (distinction, sanction, orientation) : une nouvelle remplace la précédente jusqu'à la clôture. Orientation : conseil de fin d'année seulement. |
| CloturerConseilDeClasse | direction | Publie une `DecisionConseilPrise` par décision (Scolarité propose la réinscription, Administratif archive), puis `ConseilDeClasseCloture`. |
| ImporterBulletinsRecus (interne) | EleveAccueilliParTransfert | Bulletins publiés à l'origine enregistrés comme reçus. |
| EnregistrerBulletinExterne | fondateur, directeur, censeur, secrétaire | Bulletin papier d'une école hors plateforme : école, année, période, classe, moyenne, rang/effectif facultatifs, appréciation ; scan obligatoire (PDF, JPG, PNG, 5 Mo). Une période par année et par élève. |
| RetirerBulletinExterne | fondateur, directeur, censeur, secrétaire | Bulletins saisis seulement ; ceux reçus par transfert restent. |

Requêtes : ObtenirNotesEleve, SuiviSaisieNotes, ObtenirBulletin (PDF stocké), BulletinsExternes et ScanBulletinExterne (personnel, parent et élève concernés).

Copies locales (`IReferentielLocal`) : classes (ClasseCreee), élèves (EleveInscrit, EleveReinscrit), affectations (EnseignantAffecte, AffectationRetiree), départs (EleveTransfere). Écrites directement par les handlers (données de référence, sans agrégat).

Questions ouvertes : règle d'arrondi par école ; contrôle parent-enfant des notes à brancher (comme Scolarité).

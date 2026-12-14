# Scolarité — couche Application

## Commandes

| Cas d'usage | Qui | Notes |
|---|---|---|
| OuvrirAnneeScolaire | fondateur, directeur | Création, découpage en périodes, ouverture (une seule année ouverte). |
| CloturerAnneeScolaire | fondateur, directeur | |
| CreerClasse | fondateur, directeur, censeur | |
| CreerEleve | fondateur, directeur, secrétaire | Identité plateforme, matricule. Avec le téléphone d'un tuteur : doublons possibles signalés (non bloquant). |
| ImporterEleves | fondateur, directeur, secrétaire | Fichier Excel déjà stocké. Lignes valides créées ; rapport des lignes en erreur (numéro, message). |
| RattacherTuteur | fondateur, directeur, secrétaire | Tuteur retrouvé par téléphone dans l'école (fratrie) ou créé. |
| CorrigerEtatCivil | fondateur, directeur, secrétaire | Âge contrôlé ; `EtatCivilCorrige` (nom, prénoms) suivi par Administratif et Communication. |
| DesignerContactPrincipal | fondateur, directeur, secrétaire | Un seul contact principal par élève. |
| DemanderInscription | fondateur, directeur, secrétaire | Type déduit (nouvelle, réinscription). |
| ValiderInscription | fondateur, directeur, système (FraisInscriptionPayes) | Idempotente. |
| AnnulerInscription | fondateur, directeur, secrétaire | Motif obligatoire. |
| DemanderTransfert | parent (ses enfants), secrétariat, direction | École d'origine. Même groupe : consentement automatique. |
| ConsentirTransfert | parent tuteur de l'élève | Session ouverte par OTP. |
| AccepterTransfert | direction, secrétaire de l'école d'accueil | Selon les places de la classe. |
| LibererEleve / DiffererLiberation | fondateur, directeur de l'origine | Motif visible du parent. |
| FinaliserTransfert (interne) | EleveLibere | Dossier, clôture à l'origine (inscription transférée, départ), puis accueil : nouvel élève (même identité), inscription par transfert. Idempotente. |
| LierCompteTuteur (interne) | CompteTuteurLie (Identite) | Le parent voit ses enfants. |
| ProposerReinscription (interne) | DecisionConseilPrise (Passage, Redoublement) | |

## Requêtes

| Requête | Qui |
|---|---|
| RechercherEleves | personnel (paginée : nom, prénoms, matricule ; classe ; année) |
| ObtenirFicheEleve | personnel ; parent pour ses enfants |
| ListerClasses | personnel (effectif compris) |

## Ports

`IEleveRepository`, `IIdentiteEleveRepository`, `ITuteurRepository`, `IInscriptionRepository`, `IAnneeScolaireRepository`, `IClasseRepository`, `IDemandeTransfertRepository`, `IMatriculeGenerator` (par école), `IAnnuaireEcoles`, `ILecteurExcel`, `IStockageFichiers` (commun), `ILecteurScolarite`.

## Hypothèses et questions ouvertes

- Le consentement au transfert s'appuie sur la session OTP du parent, sans second code.
- `FinaliserTransfert` écrit dans les deux écoles : l'infrastructure doit lever le filtre d'école pour cette commande système.
- `IAnnuaireEcoles` : copie locale des écoles et groupes (événements `identite.ecole`), à alimenter dans l'infrastructure.
- Identite publie `CompteTuteurLie` (nouveau contrat) pour relier tuteur et compte parent.

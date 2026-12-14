# ecole-desktop

Client de bureau de la plateforme Ecole (Electron + React + TypeScript) : un tableau de bord par rôle.

## Lancer

```bash
npm install
npm run dev          # Vite + fenêtre Electron
npm run dev:web      # renderer seul dans le navigateur (http://localhost:5173)
npm run build        # typecheck + build renderer (dist/) + main/preload (dist-electron/)
npm test             # tests unitaires (Vitest)
npm run test:rendu   # rendu de tous les écrans en mode http (Vitest + jsdom)
npm run test:e2e     # parcours dans Chromium (Playwright) ; la 1re fois : npx playwright install chromium
npm run package:win  # installateur Windows (release/Ecole-Setup-x.y.z.exe), sans publication
npm run package:mac  # sur un Mac : dmg et zip, Apple Silicon et Intel (release/Ecole-x.y.z-arm64.dmg…)
```

## Tests

- `tests/unit` : montants en lettres, accès par rôle, échéancier et encaissements, moyennes et décisions du conseil, conflits d’emploi du temps, appel, consolidation des tableaux de bord.
- `tests/rendu` : chaque écran de chaque rôle est rendu en mode http, onglets compris, sans réseau.
  - `ecrans-http` : stores vides (aucun écran ne plante sans données).
  - `donnees-reelles` et `famille-reelles` : réponses de la prod locale rejouées (personnel de Calavi, un parent de trois enfants, un élève), plus quelques contrôles de chargement et d'écriture.
  - Jeu de données : `tests/rendu/donnees`, ANONYMISÉ (noms, prénoms, téléphones, e-mails). Pour le refaire depuis de nouvelles captures : `node tests/rendu/anonymiser.mjs <dossier des captures>`. Ne jamais y déposer de captures brutes.
- `tests/e2e` : tableau de bord de chaque rôle, encaissement et reçu, validation d’inscription, appel, saisie de notes au clavier, connexion (code valide et blocage), paiement Mobile Money, accès refusé, publication bloquée par un conflit.

## Installateurs et mises à jour

- L'app packagée est servie sur `ecole://app` (protocole propre à l'app) : c'est l'origine à autoriser dans le CORS de la gateway (`Gateway__OriginesAutorisees`), déjà prévue par `deploy/docker-compose.https.yml`.
- macOS : `npm run package:mac` sur un Mac. Sans certificat Developer ID, l'app n'est pas signée : au premier lancement, clic droit > Ouvrir (Gatekeeper). Signature et notarisation : `CSC_LINK`, `CSC_KEY_PASSWORD`, `APPLE_ID`, `APPLE_APP_SPECIFIC_PASSWORD`, `APPLE_TEAM_ID`, et `-c.mac.notarize=true`. Les mises à jour automatiques sur macOS exigent une app signée.
- `npm run package:win` produit un installateur NSIS (choix du dossier, raccourcis « École », désinstallation). À lancer sous Windows ; sous macOS ou Linux il faut Wine.
- Signature : définir `CSC_LINK` (certificat .pfx, chemin ou base64) et `CSC_KEY_PASSWORD` avant la commande. Sans certificat, Windows SmartScreen affiche un avertissement au premier lancement.
- Mises à jour automatiques (electron-updater, serveur « generic ») : l’app installée vérifie au démarrage puis toutes les 4 h l’URL `publish.url` de `package.json` (par défaut `https://ecole.hbatechettrade.com/desktop/`), télécharge en arrière-plan et propose « Redémarrer pour mettre à jour ». Il suffit de déposer `latest.yml`, l’`.exe` et le `.blockmap` d’une nouvelle version à cette URL.
- CI : `ci/ecole-desktop.yml` est à placer dans `.github/workflows/`. Il lance les tests à chaque push, et sur un tag `desktop-vX.Y.Z` construit l’installateur sur `windows-latest`, l’attache à une release GitHub et peut le copier sur le serveur de mises à jour (secrets `WIN_CSC_LINK`, `WIN_CSC_KEY_PASSWORD`, `UPDATE_SSH_*`, variables `ECOLE_DESKTOP_UPDATE_URL`, `DESKTOP_DEPLOY_ENABLED`).

Copier `.env.example` en `.env` :

- `VITE_API_MODE=demo` : données fictives embarquées (groupe « Les Lauriers », 3 écoles).
- `VITE_API_MODE=http` : la passerelle de la plateforme. En développement, `VITE_API_BASE_URL` reste vide et Vite relaie `/api` vers `VITE_PROXY_PASSERELLE` (par défaut la prod locale, `deploy/docker-compose.prod.yml`, remplie par `tools/Ecole.Amorcage`). Application packagée : `VITE_API_BASE_URL` = adresse publique de la passerelle, dont `Gateway:OriginesAutorisees` doit contenir l'origine du client.

### Mode http

- Connexion réelle : e-mail et mot de passe (personnel) ou téléphone et code SMS (familles ; en local, le code est dans les logs de Communication, tableau de bord http://localhost:18888). Comptes de l'amorçage : `fondateur@leslauriers.bj`, `directeur@…`, `censeur@…`, `secretariat@…`, `caisse@…`, `comptabilite@…`, mot de passe `COMPTES_MOT_DE_PASSE` de `deploy/.env.prod`.
- Le jeton porte l'école choisie : il est renouvelé au changement d'école (`src/api/http/authentification.ts`).
- Les données de démo sont vidées au démarrage ; chaque module remplit son store depuis la passerelle (`src/api/http/synchro`) selon le rôle : Scolarité, Finance, RH, Évaluation, Vie scolaire, Communication, Administratif, et les écrans famille (parent, élève).
- Écritures : chaque action appelle le service puis relit les données touchées (`executer` / `reussir` affichent l'erreur du serveur).
- Tableaux de bord : calculés sur les mêmes stores tant que les routes « accueil » n'existent pas côté services.

Les tableaux de bord sont calculés sur les mêmes données que les écrans : un encaissement, un appel ou une note publiée se retrouvent sur l’accueil. Les écoles de Cotonou et Porto-Novo, sans écrans détaillés, gardent des chiffres fixes pour la vue groupe.

## Écrans

Tous les écrans PC du prompt Figma (lots 1 à 12) sont livrés, plus une version de bureau des écrans parent et élève (prévus sur mobile).

| Lot | Écrans | Chemins |
|---|---|---|
| 1 | Connexion (téléphone + OTP, e-mail), compte bloqué, choix école/rôle, notifications, préférences, sessions, synchronisation hors ligne, école suspendue, accès refusé, vérification d’un reçu ou document | `/connexion`, `/compte`, `/notifications`, `/synchronisation`, `/verifier` |
| 2 | Paramètres de l’école, utilisateurs de l’école et création de comptes par le fondateur ou le directeur, rôles, moyens de paiement de l’école | `/parametres`, `/parametres/utilisateurs`, `/parametres/utilisateurs/nouveau`, `/parametres/paiements`, `/moyens-paiement` |
| 3 | Années scolaires, classes, élèves (fiche, création avec doublons, import Excel, tuteurs), inscriptions, réinscriptions | `/parametres/annees`, `/classes`, `/eleves`, `/inscriptions` |
| 4 | Transferts entrants et sortants | `/transferts` |
| 5 | Grilles tarifaires, échéancier, réductions, caisse, reçu, Mobile Money, clôture, journal, impayés, dépenses, rapprochement | `/grilles`, `/caisse`, `/journal`, `/impayes`, `/depenses`, `/rapprochement`, `/finance` |
| 6 | Paiements parent (version bureau) | `/paiements` |
| 7 | Personnel, fiche employé, contrats, affectations, feuilles d’heures, paie, bulletins, avances, congés, mes heures | `/personnel`, `/affectations`, `/paie`, `/heures` |
| 8 | Évaluations, saisie des notes au clavier, publication, modifications, suivi de saisie, bulletins, conseils de classe | `/notes`, `/conseils` |
| 9 | Emploi du temps (glisser-déposer, conflits), séances, appel, absences, justificatifs, incidents, sanctions, cahier de textes | `/emploi-du-temps`, `/appel`, `/absences`, `/incidents`, `/vie-scolaire`, `/cahier` |
| 10 | Documents (QR), registre, cartes d’élève, examens, archive | `/documents`, `/cartes`, `/examens` |
| 11 | Messagerie, annonces, rendez-vous, notifications, modèles SMS | `/messages`, `/annonces` |
| 12 | Tableaux de bord, comparaison, statistiques ministère, exports, abonnement, support, administration plateforme, comptes de toutes les écoles | `/`, `/rapports`, `/abonnement`, `/ecoles-clientes`, `/factures-saas`, `/tickets`, `/comptes`, `/comptes/nouveau`, `/paiements-plateforme` |

Chaque rôle n’accède qu’aux chemins de son menu (sinon « Accès refusé »).

## Connexion et comptes

- L’app s’ouvre sur `/connexion` tant qu’aucun compte n’est connecté. Un compte d’une école suspendue est renvoyé vers `/suspendu`.
- Par téléphone (code SMS) ou par e-mail et mot de passe. Trois codes faux bloquent le compte.
- Un compte peut avoir plusieurs rôles dans plusieurs écoles : choix de l’école et du rôle après la connexion.
- Qui crée des comptes :
  - l’admin plateforme, pour n’importe quelle école et tous les rôles, plus les autres admins (`/comptes/nouveau`) ;
  - le fondateur, pour son école, tous les rôles ;
  - le directeur, pour son école, tous les rôles SAUF fondateur et directeur.
- Accès donné par invitation SMS, ou par mot de passe provisoire (affiché une fois, à changer à la première connexion).
- Un numéro déjà connu ne crée pas de doublon : les rôles sont ajoutés au compte existant.
- Un parent est rattaché à au moins un enfant, un élève à sa fiche.
- Fiche d’un compte : débloquer, réinitialiser le mot de passe, désactiver, ajouter ou retirer un rôle.

## Transferts, documents, abonnements, factures

- Transfert côté parent (`/transfert`) :
  - le parent consent avec le code reçu par SMS (démo : `123456`), après avoir vu ce qui suit l'enfant et ce qui reste à l'école ;
  - il peut aussi demander lui-même un transfert, ce qui vaut consentement, et l'annuler tant que l'élève n'est pas libéré.
- Le motif de report d'un transfert ne doit contenir AUCUN chiffre (5 à 300 caractères), car il est montré au parent.
- Le secrétariat peut refuser une demande de document (motif obligatoire, affiché au parent).
- Admin plateforme, fiche d'une école : Renouveler (un an, prix inchangé) et Résilier (définitif, motif obligatoire, brouillons supprimés, impayés toujours dus), avec un historique.
- Factures SaaS : brouillons préparés puis émis (numéro définitif à l'émission, plus modifiables ensuite). Paiements partiels et avoirs, jamais au-delà du reste dû. Détail et impression de la facture (`/factures-saas/:numero`).
- Imprimer n'imprime que le document, sans le reste de l'app.
- Sanctions : Proposée → Prononcée (validée) → Exécutée ou Annulée (motif, parents prévenus). Détail en panneau latéral (Vie scolaire, onglet Sanctions).
- Appréciations du bulletin : par matière et générale, modifiables tant que les bulletins sont générés (brouillon) ; à défaut, appréciation proposée d'après la moyenne.
- Sortie d'un employé (fiche employé) : fin de TOUS les contrats en cours, affectations libérées, rôles de l'école retirés du compte lié ; tout est listé avant confirmation. Un employé peut avoir un contrat mensuel et un contrat vacataire en même temps.
- Feuille d'heures du vacataire (Mes heures) : brouillon, soumission, correction après rejet avec le motif affiché.
- Tickets : Ouvert → Pris en charge → Résolu → Fermé. L'école ferme un ticket résolu ou le rouvre en répondant ; un ticket fermé ne reçoit plus de réponse.

## Finance et paie

- Frais facultatifs (tenue, cantine) : choisis à l'inscription, modifiables depuis l'échéancier de l'élève (bouton « Frais facultatifs »).
- Réductions (fratrie, enfant du personnel, bourse) : NON cumulables, seule la plus forte s'applique, sur les tranches de scolarité.
- Fournisseurs (`/fournisseurs`) : nom, téléphone béninois (01 suivi de 8 chiffres), catégorie, IFU facultatif. Une dépense peut être rattachée à un fournisseur.
- Budgets (`/budgets`, onglet Budgets de la page Finance) : un plafond annuel par catégorie, jauge de consommation, alerte « Budget dépassé », y compris pendant la saisie d'une dépense.
- Grand livre (`/grand-livre`) : écritures SYSCOHADA générées depuis les reçus (journaux CA et MM) et les dépenses (BQ), plus les écritures saisies (OD). Filtres compte et période, export CSV.
- Saisir une écriture (`/grand-livre/nouvelle`) : au moins deux lignes, une ligne porte soit un débit soit un crédit, total débit = total crédit.
- Contre-passation : une écriture saisie se contre-passe une seule fois, à une date égale ou postérieure. Une écriture générée s'annule depuis sa pièce (reçu ou dépense).
- Primes et retenues (bulletin d'une paie préparée) : net = brut + primes − avances − retenues. La paie ne se valide pas tant qu'un net est négatif. Marquer la paie payée enregistre la dépense « Paie » et solde les avances.

## Familles, dossier élève, traçabilité

- Parent : « Mes enfants » (`/enfants`) et fiche de l'enfant (`/enfants/:id`) avec moyenne, absences à justifier, reste à payer, transfert et accès rapides. Bouton « Fiche » sur les cartes enfant de l'accueil.
- Bulletins (`/bulletins`, parent et élève) : le bulletin de l'année apparaît une fois PUBLIÉ par l'école ; les bulletins d'écoles précédentes sont toujours visibles.
- Bulletin reçu hors plateforme (fiche élève, onglet Bulletins) : saisi d'après le papier, scan obligatoire (PDF, JPG, PNG, 5 Mo). Refusé pour une école qui utilise la plateforme (ses bulletins arrivent avec le transfert). Un bulletin reçu par transfert ne se retire pas.
- Modifier le dossier (`/eleves/:id/modifier`) : état civil, photo, téléphones des tuteurs (01 suivi de 8 chiffres ; le compte parent suit le numéro), contact principal (un seul par élève), détacher un tuteur (jamais le dernier), retirer une pièce. Chaque modification est notée sur la fiche.
- Conseil de classe (`/conseils/:classeId`) : en cours d'année, une distinction (félicitations, encouragements, tableau d'honneur ; suggérée d'après la moyenne) et une sanction (avertissement, blâme) par élève ; passage, redoublement et exclusion au conseil de la dernière période. Les décisions se changent jusqu'à la clôture, qui les enregistre au dossier et propose les réinscriptions.
- Créer un élève : s'il est déjà connu d'une autre école de la plateforme (même identifiant, ou même nom, date de naissance et prénoms proches), « Reprendre son identité » garde son identifiant et importe son parcours. Notes, paiements et sanctions de l'autre école ne suivent pas.
- Cartes (onglet « Cartes des élèves ») : réimprimer crée un nouveau numéro (`…-V2`) et l'ancien ne passe plus à la vérification ; révoquer bloque la carte. La page Vérifier reconnaît les cartes : valide, remplacée ou révoquée.
- Annuler une séance (surveillant, page Appel) : motif obligatoire, familles de la classe prévenues par SMS, plus d'appel possible.
- Journal des notifications (`/journal-notifications`, direction) : canal, tentatives, statut Envoyée / Échouée / Abandonnée. Une relance qui échoue à la 3e tentative abandonne l'envoi. Export CSV.
- Offres SaaS (`/offres`, admin plateforme) : prix par élève (100 à 5 000 FCFA, pas de 25), SMS inclus, modules. Le prix est FIGÉ à la souscription : changer le prix d'une offre ne touche pas les écoles déjà abonnées. « Changer d'offre » sur la fiche d'une école applique le prix actuel dès la prochaine facture. Une offre archivée n'est plus proposée.
- Adresse inconnue : page « Page introuvable » avec retour à l'accueil.

## Moyens de paiement

- Plateforme (`/paiements-plateforme`, admin plateforme) : catalogue des opérateurs (MTN MoMo, Moov Money, Celtiis Cash en direct ; FedaPay, KkiaPay en agrégateurs).
  - Pour chaque opérateur : statut (actif, maintenance avec message aux écoles, désactivé), environnement test ou production, frais, commission plateforme.
  - Comptes autorisés aux écoles : leur propre compte marchand, et/ou le compte de la plateforme (la plateforme encaisse puis reverse).
  - Identifiants du compte plateforme, test de connexion, URL de notification à déclarer chez l’opérateur.
  - Onglet Écoles : toutes les configurations, filtrables, testables. Onglet Historique : toutes les modifications.
- École (`/parametres/paiements` ; `/moyens-paiement` pour le comptable) :
  - le fondateur configure chaque opérateur : compte utilisé, identifiants ou compte de reversement, canaux (parents, caisse), frais payés par l’école ou ajoutés au parent ;
  - pour chaque moyen (MTN, Moov, Celtiis), il choisit l’opérateur qui traite les paiements ;
  - directeur et comptable : lecture seule et test de connexion.
- La caisse et le paiement parent ne proposent que les moyens réellement disponibles ; le parent voit les frais quand l’école les lui facture.
- Mobile Money au guichet (caisse ouverte) : la demande part au téléphone du payeur, la caissière suit le paiement jusqu'au reçu `REC-MM-…`. Il ne compte pas dans les espèces du tiroir.
- Sécurité : un secret saisi n’est JAMAIS réaffiché ni conservé en clair (seul un masque « •••• 1234 » est gardé) ; changer le compte qui reçoit l’argent demande une confirmation et va dans l’historique.

## Mode démo

Les données sont générées au démarrage (graine fixe) et les actions les modifient pour la session : encaisser, valider une inscription, faire l’appel, publier des notes, etc. Rechargez la fenêtre pour revenir à l’état initial.

- Connexion : code SMS `123456`, mot de passe `demo`. La page de connexion liste les comptes de démonstration (bouton « Utiliser »). « Tous les rôles » (+229 01 90 00 00 00, demo@ecole.bj) ouvre tous les rôles des trois écoles Les Lauriers et l’admin plateforme.
- Les comptes créés existent jusqu’au rechargement de la fenêtre ; la session reste ouverte au redémarrage.
- Pièces jointes téléversées et logo : gardés en mémoire pour la session. Les exports (tableau de bord, modèle d’import, lignes en erreur) sont des CSV en « ; » lisibles par Excel.
- Rôles parent et élève : famille Tossou (Ulrich en 3e A, Grâce en CM2 B).
- Enseignant connecté : Rodrigue Hounkpatin (mathématiques).

## Organisation

```
electron/            main (fenêtre sécurisée : contextIsolation, sandbox) et preload
src/api/             contrat EcoleApi des tableaux de bord, HttpApi (passerelle), DemoApi
src/demo/            données et actions de démo par module (scolarite, finance, rh, evaluation, vieScolaire…)
src/domain/          rôles et matrice des menus, formatage FCFA / % / notes / montants en lettres
src/session/         compte connecté, école et rôle actifs, thème clair/sombre
src/shell/           barre latérale, barre d’application, menu du compte
src/components/      tuiles, badges, tableaux paginés, formulaires, dialogues, onglets, documents imprimables, graphiques
src/dashboards/      un tableau de bord par rôle
src/ecrans/          écrans par module ; registre.tsx déclare toutes les routes
tests/               unit (Vitest), rendu (Vitest + jsdom, mode http) et e2e (Playwright)
build/               icône de l’app (svg, png, ico)
ci/                  workflow GitHub Actions à copier dans .github/workflows
```

## Côté API

- Existant (Reporting) : `GET /api/reporting/v1/tableau-de-bord?ecoleIds=…` et `GET /api/reporting/v1/comparaison-ecoles`.
- Les écrans lisent les stores de `src/demo/*` dans les deux modes : en démo ils sont générés, en http ils sont remplis par `src/api/http/synchro/*`. Les écritures passent par `MODE_DEMO ? actions de démo : appel http`.
- Paiements : `src/demo/paiements.ts` correspond au futur service Paiements. Côté serveur, les secrets vont dans un coffre (jamais renvoyés au client), les notifications des opérateurs arrivent sur `/paiements/notifications/{operateur}[/{ecole}]` et leur signature doit être vérifiée.
- Comptes : `src/demo/comptes.ts` (`creerCompte`, `actionsComptes`) correspond au service Identité ; la connexion (`ConnexionPage`) appellera l’envoi du code SMS, sa vérification et le changement de mot de passe. La règle « qui peut donner quel rôle » (`rolesAttribuables`) doit aussi être vérifiée côté serveur.

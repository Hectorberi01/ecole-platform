# ecole-desktop

Client de bureau de la plateforme Ecole (Electron + React + TypeScript) : un tableau de bord par rôle.

## Lancer

```bash
npm install
npm run dev          # Vite + fenêtre Electron
npm run dev:web      # renderer seul dans le navigateur (http://localhost:5173)
npm run build        # typecheck + build renderer (dist/) + main/preload (dist-electron/)
npm test             # tests unitaires (Vitest)
npm run test:e2e     # parcours dans Chromium (Playwright) ; la 1re fois : npx playwright install chromium
npm run package:win  # installateur Windows (release/Ecole-Setup-x.y.z.exe), sans publication
```

## Tests

- `tests/unit` : montants en lettres, accès par rôle, échéancier et encaissements, moyennes et décisions du conseil, conflits d’emploi du temps, appel, consolidation des tableaux de bord.
- `tests/e2e` : tableau de bord de chaque rôle, encaissement et reçu, validation d’inscription, appel, saisie de notes au clavier, connexion (code valide et blocage), paiement Mobile Money, accès refusé, publication bloquée par un conflit.

## Installateur Windows et mises à jour

- `npm run package:win` produit un installateur NSIS (choix du dossier, raccourcis « École », désinstallation). À lancer sous Windows ; sous macOS ou Linux il faut Wine.
- Signature : définir `CSC_LINK` (certificat .pfx, chemin ou base64) et `CSC_KEY_PASSWORD` avant la commande. Sans certificat, Windows SmartScreen affiche un avertissement au premier lancement.
- Mises à jour automatiques (electron-updater, serveur « generic ») : l’app installée vérifie au démarrage puis toutes les 4 h l’URL `publish.url` de `package.json` (par défaut `https://ecole.hbatechettrade.com/desktop/`), télécharge en arrière-plan et propose « Redémarrer pour mettre à jour ». Il suffit de déposer `latest.yml`, l’`.exe` et le `.blockmap` d’une nouvelle version à cette URL.
- CI : `ci/ecole-desktop.yml` est à placer dans `.github/workflows/`. Il lance les tests à chaque push, et sur un tag `desktop-vX.Y.Z` construit l’installateur sur `windows-latest`, l’attache à une release GitHub et peut le copier sur le serveur de mises à jour (secrets `WIN_CSC_LINK`, `WIN_CSC_KEY_PASSWORD`, `UPDATE_SSH_*`, variables `ECOLE_DESKTOP_UPDATE_URL`, `DESKTOP_DEPLOY_ENABLED`).

Copier `.env.example` en `.env` :

- `VITE_API_MODE=demo` : données fictives embarquées (groupe « Les Lauriers », 3 écoles).
- `VITE_API_MODE=http` + `VITE_API_BASE_URL` : appels à la passerelle.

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
- Sécurité : un secret saisi n’est JAMAIS réaffiché ni conservé en clair (seul un masque « •••• 1234 » est gardé) ; changer le compte qui reçoit l’argent demande une confirmation et va dans l’historique.

## Mode démo

Les données sont générées au démarrage (graine fixe) et les actions les modifient pour la session : encaisser, valider une inscription, faire l’appel, publier des notes, etc. Rechargez la fenêtre pour revenir à l’état initial.

- Connexion : code SMS `123456`, mot de passe `demo`. La page de connexion liste les comptes de démonstration (bouton « Utiliser »). « Tous les rôles » (+229 01 90 00 00 00, demo@ecole.bj) ouvre tous les rôles des trois écoles Les Lauriers et l’admin plateforme.
- Les comptes créés existent jusqu’au rechargement de la fenêtre ; la session reste ouverte au redémarrage.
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
tests/               unit (Vitest) et e2e (Playwright)
build/               icône de l’app (svg, png, ico)
ci/                  workflow GitHub Actions à copier dans .github/workflows
```

## Côté API

- Existant (Reporting) : `GET /api/reporting/v1/tableau-de-bord?ecoleIds=…` et `GET /api/reporting/v1/comparaison-ecoles`.
- Les écrans des modules lisent `src/demo/*` : chaque fichier expose un store et des actions dont les noms suivent les cas d’usage des services. Pour brancher un service, remplacez ses actions par des appels à la passerelle.
- Le jeton (claim `role`) n’est pas encore branché : `creerApi(() => null)` dans `SessionContext`.
- Paiements : `src/demo/paiements.ts` correspond au futur service Paiements. Côté serveur, les secrets vont dans un coffre (jamais renvoyés au client), les notifications des opérateurs arrivent sur `/paiements/notifications/{operateur}[/{ecole}]` et leur signature doit être vérifiée.
- Comptes : `src/demo/comptes.ts` (`creerCompte`, `actionsComptes`) correspond au service Identité ; la connexion (`ConnexionPage`) appellera l’envoi du code SMS, sa vérification et le changement de mot de passe. La règle « qui peut donner quel rôle » (`rolesAttribuables`) doit aussi être vérifiée côté serveur.

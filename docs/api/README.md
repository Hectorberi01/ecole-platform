# Couche API

Chaque service expose ses endpoints en Minimal APIs sous `/api/{service}/v1`, joignable via la gateway. Un endpoint appelle un seul cas d'usage. La liste exhaustive des routes est le document OpenAPI de chaque service : `GET /api/{service}/v1/openapi.json`.

Rangement : `Api/Endpoints/<SousDomaine>Endpoints.cs` (un `SousDomaine(...)` par fichier), `Api/Webhooks/` (Finance), `Program.cs`.

## Socle (BuildingBlocks.Web)

| Sujet | Mise en œuvre |
|---|---|
| Groupe versionné | `MapApiV1(service)` : préfixe `/api/{service}/v1`, jeton exigé, filtre de concurrence, OpenAPI. |
| Accès | `.Pour<TRequete>()` reprend `[Public]` ou `[Autoriser(...)]` de la requête : une policy par rôle (`AddEcoleApi`), endpoint public = sans jeton et débit limité. L'Application revérifie rôles et portée. |
| Portée parent / élève | Claim `eleve` du jeton (un par enfant suivi dans l'école). `IConcerneEleve` + `PorteeBehavior` : sans rôle du personnel, l'élève visé doit figurer dans le jeton (403). Les handlers qui lisent un élève via une autre ressource (absence, paiement, document) font le même contrôle. |
| Erreurs | ProblemDetails avec `code` (celui de l'erreur métier, sinon générique : `requete.invalide`, `authentification.requise`, `acces.refuse`, `ressource.introuvable`, `conflit`, `regle-metier`, `debit.depasse`, `fonction.non-implementee`) et `traceId`. |
| Pagination | `?page=&taille=` (50 par défaut, ramené entre 1 et 200), total dans `X-Total-Count`, corps = éléments. |
| Hors ligne | `Idempotency-Key` (UUID) obligatoire sur l'appel, la saisie des notes et l'encaissement ; il devient l'`IdentifiantClient` de la commande. Absent : 400 `idempotence.cle-requise`. |
| Lecture différentielle | `?depuis=` reprend l'en-tête `X-Curseur` de la lecture précédente (instant ISO 8601). Branché sur `GET /moi/notifications`. |
| Concurrence | Colonne `version_ligne` (`rowversion` SQL Server, jeton de concurrence EF, propriété cachée sans colonne métier). `If-Match: "n"` sur une modification : vérifié au chargement de la ressource `{id}` puis à l'enregistrement ; écart = 409 `concurrence.version-perimee`. La réponse porte l'`ETag` de la nouvelle version ; une lecture dont le DTO implémente `IVersionne` aussi. |
| Fichiers | Envoi en multipart (`DisableAntiforgery`) ; PDF avec `Accept: application/pdf` sur la ressource (bulletin) ou route de téléchargement. |
| Public | Débit par IP : `Api:Public:RequetesParMinute` (30) dans le service, `Gateway:RateLimit:PublicPermitLimit` (60) à la gateway. |
| Webhooks | Hors JWT, HMAC-SHA256 du corps (`X-Signature`), secret `Webhooks:MobileMoney:{operateur}:Secret` (variable d'environnement ou user-secrets). 200 immédiat, confirmation traitée par `ITraitementsDifferes`. |
| Ports absents | `AjouterPortsNonImplementes` : en développement, le service démarre et l'appel répond 501 `fonction.non-implementee` ; ailleurs, le démarrage est refusé (sauf `Ports:ToleresManquants=true`, réservé à une recette). |
| Enums | Jamais ceux du domaine : commandes, requêtes et corps HTTP utilisent les enums `<Nom>Dto` de `Application/Echanges`, traduits valeur par valeur par `ConversionsEchanges`. Les valeurs JSON sont les mêmes noms que dans le domaine. Vérifié par `LayerTests` et `EchangesTests`. |

## Gateway

- Route `/api/{service}/{**reste}` avec jeton pour tous les services, Identité comprise.
- Sans jeton : `/v1/ping` et `/v1/openapi.json` (débit par école), et les routes publiques déclarées dans `ProxyConfiguration.RoutesPubliques` (débit par IP) : OTP, connexion, rafraîchissement, jetons de dev (Identité), vérification de reçu et webhooks (Finance), vérification de document (Administratif), hub SignalR (Communication, jeton vérifié par le service).

## Tests

`ApiDeTest<TMarqueur>` (BuildingBlocks.Testing) : l'API réelle du service sans Docker, ports en mémoire partagés entre requêtes (`MagasinEnMemoire`), jetons signés par une clé générée à chaque exécution. Un fichier `Api/<Service>ApiTests.cs` par service vérifie routes, statuts, en-têtes, autorisations. Les anciens `Api/ApiTests.cs` (Testcontainers) restent pour les tests avec base réelle.

## Écarts au cahier

- `POST /auth/jetons/rafraichissement` reste public : le jeton d'accès a souvent expiré quand l'application rafraîchit ; le jeton de rafraîchissement fait foi.
- Notes : `POST /evaluations/{id}/notes/{eleveId}/demandes-modification` (une note n'a pas d'identifiant propre).
- Conseil de classe : `PUT /classes/{classeId}/periodes/{periodeId}/conseil-de-classe/decisions` et `.../cloture` (le conseil est désigné par sa classe et sa période).
- Justificatif : `POST /absences/{id}/justificatif/decision` (un seul justificatif en cours par absence).
- `GET /emploi-du-temps` : `classeId` seulement ; `enseignantId` et `semaine` restent à faire.
- `GET /eleves` : `statut` non pris en charge (pas de statut d'élève lisible côté lecture).
- Modèles de message : `PUT /modeles/{evenement}`, la langue dans le corps.
- Paie : une période est désignée par son mois, `/periodes-paie/2026-10`.
- Ajouts : `GET /factures/{id}` (PDF SaaS, Plateforme), `GET /comptes-eleves/{eleveId}` (parcours témoin, Finance), `POST /sessions-examen/{id}/cloture` (Administratif).
- `GET /tableau-de-bord` : `periode` ignorée pour l'instant (projections cumulées).
- Hub SignalR `/hubs/notifications`, agrégation OpenAPI par la gateway, client Dart généré : lot suivant.

## Changements dans la couche Application

- Rôles alignés sur les tableaux du cahier (attributs `[Autoriser]`).
- Plateforme : `AcheterPackSms` par le directeur de l'école du jeton ; `AccorderAccesAssistance` / `RevoquerAcces` par l'administrateur plateforme, ticket de l'école obligatoire (vaut consentement) ; `SuspendreAbonnement` par école.
- Scolarité : `ImporterEleves` reçoit le fichier et range rapport et fichier (`imports/{ecole}/{import}/`) ; `ObtenirRapportImport` ; `ObtenirTransfert` ; `ConsentirTransfert` exige un code OTP (port `IConfirmationOtp`), confirmé par Identité `POST /auth/otp/confirmation` avec le jeton du tuteur (204, ou 4xx si code faux, expiré ou bloqué). Identité répond 429 `otp.trop-de-demandes` au-delà des limites de demandes et de vérifications d'OTP.
- Évaluation : `DefinirPlanEvaluation` par classe (le plan vaut pour le niveau) ; `ObtenirBulletin` (JSON) et `TelechargerBulletin` (PDF) par élève et période.
- Vie scolaire : `SignalerRetard` (domaine : `Seance.SignalerRetard`, absence convertie en retard après l'appel) ; justificatif avec pièce jointe stockée ; `DevoirsAFaire` par élève ; publication de l'emploi du temps par classe ; DTO d'emploi du temps versionné.
- Finance : `SaisirGrilleTarifaire` (brouillon remplacé) puis `PublierGrilleTarifaire` ; reçu annulé par son numéro et vérifié par son jeton ; `ObtenirPaiement`.
- Communication : `MesNotifications` avec `Depuis` ; `ModeleMessage.Version` renommé `Revision`.
- Reporting : tableau de bord consolidé sur plusieurs écoles du groupe (50 au plus) ; export identifié, téléchargé par son seul demandeur (`TelechargerExport`) ; `POST /reconstructions` (corps `{ "ecoleId": null | uuid }`, 201 avec l'identifiant) et `GET /reconstructions/{id}` (statut, événements lus, rejoués, en échec), réservés à l'administrateur plateforme.
- Scolarité : `POST /inscriptions/{id}/validation` (dispense de frais décidée par la direction, idempotente).
- Validation de forme (ADR 0004) : listes saisies non vides, bornées et sans doublon (notes, appel, décisions du conseil, résultats d'examen, incident, emploi du temps, grille tarifaire) ; justificatif d'absence en PDF, JPG ou PNG de 5 Mo au plus. Réponse 400 avec les erreurs par champ.
- Administratif : `TelechargerDocument` ; vérification par jeton seul ; `CarteEleve.Version` renommé `Edition`.

## Infrastructure

Persistance, messagerie et adaptateurs : `docs/infrastructure/README.md`.

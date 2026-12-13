# Audit Clean Architecture, SOLID et DDD : ecole-platform

Date : 7 décembre 2026. Périmètre : les 10 services, les building blocks, la gateway, le modèle `ecole-service` et le client Flutter. Complète l'audit des flux du 2 décembre (`audit-2026-12.md`), qui reste valable.

## Synthèse

| Axe | Verdict | Corrigé dans ce lot | Reste à faire |
|---|---|---|---|
| Clean Architecture | Respectée, trois fuites corrigées | Ping -> Tenancy, BuildingBlocks.Application -> ASP.NET Core, enums du domaine dans le contrat HTTP ; règles NetArchTest élargies | - |
| SOLID | Respecté | 204 fichiers à plusieurs types découpés (SRP), démarrage refusé si un port manque (LSP), `IReferentielLocal` scindé (ISP) | - |
| DDD | Modèle riche et correct | Un dépôt par agrégat (5 dépôts scindés), test qui l'impose | Handlers multi-agrégats |
| Un type par fichier | Corrigé | 702 fichiers créés, test qui empêche le retour | `ConnexionPage` (Flutter) gardée volontairement |

Build : 0 avertissement (TreatWarningsAsErrors, IDE0005 imposé). Tests : 935 tests .NET verts, `flutter analyze` sans remarque, tests Flutter verts.

## 1. Clean Architecture

### Ce qui est conforme

- Règle de dépendance vérifiée par service (NetArchTest) : Domain ne dépend que de `BuildingBlocks.Domain`, Application ni d'EF Core, ni de Kafka, ni d'ASP.NET Core, Infrastructure pas de l'Api, Contracts de rien, aucun service ne référence le code d'un autre.
- Ports dans Application (`Application/Abstractions`), adaptateurs dans Infrastructure ou `BuildingBlocks.Adapters`. Aucun `new` d'une implémentation technique dans Application.
- Les endpoints ne parlent qu'au médiateur (`ISender`) ; seul `Program.cs` (racine de composition) touche au DbContext, pour la migration.
- Événements de domaine dans Domain, traduits en événements d'intégration (Contracts) dans `Application/IntegrationEvents`.

### Écarts corrigés

| Écart | Correction |
|---|---|
| Les 10 `PingQueryHandler` (et le modèle) dépendaient de `BuildingBlocks.Tenancy`, brique qui embarque EF Core et ASP.NET Core. La règle NetArchTest ne voyait pas les briques techniques. | Le handler lit l'école via `IUtilisateurCourant` (port de `BuildingBlocks.Application`). Nouvelle règle `Application_ne_depend_pas_des_briques_techniques` : Persistence, Messaging, Tenancy, Web, Adapters interdits dans Application. |
| `BuildingBlocks.Application` référençait tout `Microsoft.AspNetCore.App` alors qu'il n'utilise que l'injection de dépendances et les logs. | Remplacé par `Microsoft.Extensions.DependencyInjection.Abstractions` et `Microsoft.Extensions.Logging.Abstractions`. |

### Enums du domaine dans le contrat HTTP (corrigé)

27 enums du domaine (`TypeContrat`, `Operateur`, `Role`, `Sexe`, `Niveau`...) arrivaient par l'API, la plupart via des commandes liées directement au corps de la requête : renommer une valeur côté domaine cassait l'application Flutter.

- Chaque service a désormais `Application/Echanges` : un enum `<Nom>Dto` par enum exposé (`RoleUtilisateurDto` pour Identité, `RoleDto` existant déjà) et `ConversionsEchanges` (`VersDomaine`, `VersDto`), traduction écrite valeur par valeur.
- Les valeurs JSON n'ont pas changé (mêmes noms) : aucun impact sur le client Flutter.
- Garde-fous : `Api_ne_depend_pas_du_domaine` et `Les_commandes_et_requetes_n_exposent_pas_d_enum_du_domaine` (`LayerTests`), `EchangesTests` (chaque valeur traduite dans les deux sens, aucune oubliée).

## 2. SOLID

| Principe | Constat |
|---|---|
| S | Un handler par cas d'usage, endpoints minces. Après découpage, un type par fichier. Deux handlers à surveiller : `EnvoyerNotificationHandler` (7 dépendances, déjà visé par T3) et `AccueillirEleveTransfereHandler` (7 dépendances, 5 dépôts, voir T4). |
| O | Le pipeline (validation, autorisation, école, portée, idempotence, transaction, logs) s'étend par behaviors sans toucher aux handlers. |
| L | `PortsNonImplementes` remplace un port sans adaptateur par un proxy qui lève `NotImplementedException`. Corrigé : ce n'est plus toléré qu'en développement ; ailleurs le démarrage est refusé (log critique et exception), sauf `Ports:ToleresManquants=true` pour une recette. Les tests Api (environnement Testing) démarrent : aucun port ne manque dans la composition réelle. |
| I | Interfaces courtes (9 membres au plus). Corrigé : `IReferentielLocal` (Évaluation, Vie scolaire) ne garde que les lectures utilisées par les handlers ; les écritures des handlers d'intégration passent par `IAlimentationReferentiel`. Une seule classe d'infrastructure implémente les deux. |
| D | Handlers dépendants des seuls ports, horloge injectée (`TimeProvider`), implémentations enregistrées par l'Infrastructure. |

## 3. DDD

### Ce qui est conforme

- 60 agrégats, 39 entités, environ 290 objets valeur et identifiants typés ; aucun setter public ; fabriques qui renvoient `Result`.
- Les agrégats se référencent par identifiant seulement (vérifié : aucune propriété d'un agrégat typée par un autre agrégat).
- Les dépôts ne servent que des racines d'agrégat ; services de domaine pour les règles à plusieurs agrégats (`ServiceInscription`...).
- Isolation par école portée par `ITenantOwned`, contrôlée en base (filtre EF, garde d'écriture, RLS).

### Écarts

1. **Un dépôt pour plusieurs agrégats** (corrigé). Cinq dépôts servaient plusieurs agrégats ; chacun est scindé, avec ses implémentations EF, ses doublures de test et l'injection de dépendances :

| Avant | Après |
|---|---|
| `IDocumentRepository` (Administratif) | `IDemandeDocumentRepository`, `IDocumentRepository`, `ISequenceDocuments` (numérotation, qui n'est pas un agrégat) |
| `IExamenRepository` (Administratif) | `ISessionExamenRepository`, `ICandidatureRepository` |
| `IBulletinRepository` (Évaluation) | `IBulletinRepository`, `IBulletinRecuRepository`, `IConseilDeClasseRepository` |
| `IEvaluationRepository` (Évaluation) | `IEvaluationRepository`, `IDemandeModificationNoteRepository` |
| `IDisciplineRepository` (Vie scolaire) | `IIncidentRepository`, `ISanctionRepository` |

Garde-fou : le test d'architecture `Un_depot_ne_sert_qu_un_agregat` (chaque service et le modèle) échoue si un `I*Repository` ajoute plus d'un type, ou un type qui n'est pas une racine d'agrégat.

2. **Plusieurs agrégats modifiés dans une transaction** : `AccueillirEleveTransfere` et `CreationEleve` (Élève, IdentiteEleve, Inscription, DemandeTransfert), dans la seule école d'accueil. Écart assumé à la règle « un agrégat par transaction » : même base, même service, et le passage d'une école à l'autre se fait déjà par événement.

3. **Petite règle métier dans Application** : `PlanificationSeances.LundiDe` (calcul de semaine) relève du domaine de l'emploi du temps. Mineur.

## 4. Un type par fichier

- 204 fichiers C# contenaient 702 types (dépôts regroupés dans `Depots.cs`, ports dans `Ports.cs`, DTO avec leur requête, configurations EF regroupées, doublures de test...). Chaque type a maintenant son fichier, au nom du type, dans le même dossier et le même namespace : aucun appel n'a changé.
- Les `using` de chaque nouveau fichier ont été réduits au nécessaire (IDE0005 est une erreur de build).
- Les originaux sont conservés dans `.agent/trash/avant-decoupage/` (le dépôt n'est pas sous git) : à supprimer une fois la revue faite.
- Garde-fou : `building-blocks/tests/UnitTests/UnTypeParFichierTests.cs` échoue si un fichier `.cs` (hors migrations) déclare plus d'un type de premier niveau.
- Flutter : `Support`, `Mutation`, `MutationsEnAttente`, `Affiliation` (freezed régénéré), `EtatSession` et `DioEcoleApi` ont leur fichier ; le port `EcoleApi` est séparé de son adaptateur Dio. `ConnexionPage` garde son `_ConnexionPageState` : en Dart, une classe privée n'est visible que dans son fichier, c'est l'usage Flutter.

## 5. Validation des entrées

La règle existe (ADR 0004) : le domaine porte les règles métier, FluentValidation ne contrôle que la forme des listes saisies, des fichiers et de la pagination. Le nombre de validateurs par service (0 pour RH) n'était donc pas un écart en soi. Cinq entrées n'avaient pourtant pas leur validateur ; c'est corrigé :

| Service | Requête | Contrôle ajouté |
|---|---|---|
| Communication | `MesConversationsQuery`, `MesNotificationsQuery` | Pagination (page ≥ 1, taille 1 à 200) |
| Évaluation | `DefinirPlanEvaluationCommand` | Matières : liste non vide, 30 au plus (le doublon reste refusé par le domaine) |
| Plateforme | `RapprocherEffectifCommand` | Listes présentes (vides permises : école sans élève) |
| Scolarité | `ImporterElevesCommand` | Fichier présent, 5 Mo au plus |

Garde-fou : `Les_listes_fichiers_et_paginations_recus_ont_un_validateur` dans les `LayerTests` de chaque service et du modèle.

## 6. Client Flutter

- Règles de dépendances décrites dans `clients/README.md` et testées par module ; `flutter analyze` sans remarque.
- Les modules de `packages/features` n'ont encore que la couche `presentation` : les dossiers `domain/` et `data/` annoncés par le README sont à créer avec les premiers vrais écrans.

## Prochaines étapes proposées

Le transfert entre écoles est déjà découpé en une étape par école (T4 corrigé depuis l'audit du 2 décembre, test sur base réelle compris) ; `AccueillirEleveTransfere` modifie encore plusieurs agrégats, mais dans la seule école d'accueil.

1. Avant la production : clés de signature OpenIddict persistées (Identité utilise encore des clés éphémères).
2. Webhooks Mobile Money à aligner sur le prestataire retenu (un secret par opérateur aujourd'hui).
3. Couches `domain/` et `data/` des modules Flutter, avec les premiers vrais écrans.
4. Supprimer `.agent/trash/avant-decoupage/` (le dépôt est sous git depuis le commit `efa7a04`).

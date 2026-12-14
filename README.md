# Plateforme Ecole

SaaS de gestion d'écoles privées (Bénin / UEMOA), en microservices .NET 10, avec une application Flutter unique (Windows, Android, iOS).

## Prérequis

- SDK .NET 10 (`global.json` épingle la bande 10.0.x)
- Docker (Testcontainers, Aspire, docker-compose)
- Flutter 3.47+ (Dart 3.13+) pour `clients/`

## Arborescence

| Dossier | Contenu |
|---|---|
| `building-blocks/` | Briques partagées, un dossier par brique (projets et namespaces `BuildingBlocks.*`) : Domain (Entity, AggregateRoot, ValueObject, Money), Application (médiateur maison, behaviors, Result), Messaging (enveloppe, outbox, inbox, DLQ), Tenancy (ITenantContext, filtre EF, RLS), Persistence (DbContext de base, intercepteurs), Web (ProblemDetails, JWT, health checks) |
| `services/` | 10 services identiques générés depuis le modèle : identite, plateforme, scolarite, evaluation, vie-scolaire, finance, rh, communication, reporting, administratif |
| `gateway/Ecole.Gateway` | YARP : routes `/api/{service}/v1/**`, JWT, tenant par sous-domaine, rate limiting par école (renforcé par IP sur les routes publiques) |
| `aspire/` | AppHost (tout le système en local) et ServiceDefaults (OpenTelemetry, health checks, résilience, découverte) |
| `tests/Ecole.EndToEnd.Tests` | Parcours témoin Scolarite -> Kafka -> Finance (Testcontainers) |
| `templates/ecole-service` | Modèle `dotnet new ecole-service` |
| `clients/` | Workspace Flutter : `ecole_app` + `packages/core` + `packages/features` (voir `clients/README.md`) |
| `deploy/` | docker-compose de dev, scripts SQL Server (une base et deux utilisateurs par service), chart Helm générique, données de démo |
| `docs/adr/` | Décisions d'architecture |
| `docs/domain`, `docs/application`, `docs/api`, `docs/infrastructure` | Une note par couche (conventions, écarts au cahier, points ouverts) |

## Construire et tester

```bash
dotnet build EcolePlatform.sln          # 0 avertissement : TreatWarningsAsErrors
dotnet test EcolePlatform.sln           # Docker requis (SQL Server et Kafka via Testcontainers ; `-m:1` limite le nombre de conteneurs SQL Server simultanés)
dotnet test services/finance/Finance.slnf   # un seul service
```

Chaque service compte trois projets :

```
services/finance/
├── src/Finance/            # UN projet de code : Domain/, Application/, Infrastructure/, Api/ (namespaces = dossiers)
├── src/Contracts/          # Finance.Contracts : événements publiés, sans dépendance
└── tests/Finance.Tests/    # UN projet de tests : Domain/, Application/, Api/ (SQL Server Testcontainers), Architecture/
```

Les règles de couches sont vérifiées par namespace (NetArchTest, `tests/*/Architecture`) : Domain -> rien (sauf BuildingBlocks.Domain), Application -> Domain et ports de BuildingBlocks.Application (jamais Persistence, Messaging, Tenancy, Web ni Adapters), Infrastructure -> pas d'Api, Contracts -> rien, et jamais le code d'un autre service, seulement ses Contracts.

Un fichier `.cs` = un seul type de premier niveau (le nom du fichier est celui du type ; `ResultOfT.cs` pour `Result<T>`). Vérifié par `building-blocks/tests/UnitTests/UnTypeParFichierTests.cs`.

## Lancer tout le système avec Aspire

```bash
dotnet run --project aspire/Ecole.AppHost
```

Le tableau de bord Aspire s'ouvre (http://localhost:15080, l'URL de connexion est affichée dans la console). L'AppHost démarre SQL Server 2022 (une base par service : `identite_db`, `finance_db`, `vie_scolaire_db`...), Kafka (+ Kafka UI), Redis, MinIO, les 10 services et la gateway (http://localhost:5080). La clé JWT de développement et le mot de passe MinIO sont générés au premier lancement et conservés dans les user-secrets de l'AppHost.

En développement, les services se connectent en `sa` (sysadmin) : la RLS est installée mais ne s'applique qu'à l'utilisateur applicatif (voir ADR 0003). L'image SQL Server n'existe qu'en amd64 : sur Mac Apple Silicon, activer l'émulation Rosetta de Docker Desktop ou OrbStack et prévoir 2 Go de mémoire. Les migrations EF sont appliquées au démarrage (`Database:MigrateOnStartup`).

## Parcours témoin via la gateway

École de démo : **Complexe Scolaire Les Étoiles — Abomey-Calavi** (`0193a5b0-7c1e-7a00-8000-000000000001`, slug `les-etoiles`).

```bash
G=http://localhost:5080
T=0193a5b0-7c1e-7a00-8000-000000000001

# 1. Connexion factice (dev) : écoles et rôles proposés
curl -s -X POST $G/api/identite/v1/dev/connexion -H 'Content-Type: application/json' \
  -d '{"nom":"Awa","roles":["secretaire","caissier"]}'

# 2. Un jeton par rôle choisi
jeton() { curl -s -X POST $G/api/identite/v1/dev/jeton -H 'Content-Type: application/json' \
  -d "{\"utilisateurId\":\"dev-awa\",\"nom\":\"Awa\",\"tenantId\":\"$T\",\"role\":\"$1\"}" | jq -r .accessToken; }
SEC=$(jeton secretaire); CAI=$(jeton caissier)

# 3. Enregistrement d'un élève (Scolarite) : agrégat + outbox dans la même transaction
ID=$(curl -s -X POST $G/api/scolarite/v1/eleves -H "Authorization: Bearer $SEC" -H 'Content-Type: application/json' \
  -d '{"nom":"Agossou","prenoms":"Kossi","sexe":"Masculin","dateNaissance":"2014-05-20"}' | jq -r .id)

# 4. Le relais publie EleveCree sur scolarite.eleve.v1, Finance consomme et ouvre le compte
curl -s $G/api/finance/v1/comptes-eleves/$ID -H "Authorization: Bearer $CAI"
# {"eleveId":"...","matricule":"ELV-2026-00001","solde":{"montant":0,"devise":"XOF"},...}

# Contrôles d'accès côté serveur
curl -s -o /dev/null -w '%{http_code}\n' $G/api/finance/v1/comptes-eleves/$ID                                  # 401
curl -s -o /dev/null -w '%{http_code}\n' $G/api/finance/v1/comptes-eleves/$ID -H "Authorization: Bearer $(jeton parent)"   # 403

# Ping de chaque service (anonyme) ; tenant par sous-domaine
curl -s $G/api/scolarite/v1/ping -H "X-Tenant-Id: $T"
curl -s $G/api/scolarite/v1/ping -H 'Host: les-etoiles.ecole.localhost'
```

Modèle du domaine Scolarite : `docs/domain/scolarite.md`. Dans le tableau de bord Aspire (Traces), la requête POST, la publication `scolarite.eleve.v1 publish` et la consommation `scolarite.eleve.v1 process` forment une seule trace. `deploy/demo/seed.sh` inscrit les élèves de démo.

## Sans Aspire : docker-compose

```bash
cp deploy/.env.example deploy/.env      # choisir des mots de passe locaux (fichier non versionné)
docker compose -f deploy/docker-compose.dev.yml --env-file deploy/.env up -d
```

SQL Server 2022 (1433, 10 bases, utilisateurs `{service}_proprietaire` et `{service}_app` créés par `sqlserver-init`), Kafka KRaft (9092), Kafka UI (8085), Redis (6379), MinIO (9000/9001). Les services lisent alors leurs chaînes de connexion depuis l'environnement, par exemple :

```bash
dotnet run --project services/scolarite/src/Scolarite -- --migrer   # avec la chaîne de scolarite_proprietaire
export ConnectionStrings__scolarite-db="Server=localhost,1433;Database=scolarite_db;User Id=scolarite_app;Password=<ECOLE_APP_PASSWORD>;TrustServerCertificate=True"
export ConnectionStrings__kafka=localhost:9092
export Auth__DevSigningKey=<clé d'au moins 32 caractères>
dotnet run --project services/scolarite/src/Scolarite
```

## Prod locale (simulation de la production)

```bash
cp deploy/.env.prod.example deploy/.env.prod                 # secrets locaux (fichier non versionné)
docker compose -f deploy/docker-compose.prod.yml --env-file deploy/.env.prod up -d --build
dotnet run --project tools/Ecole.Amorcage -- --env deploy/.env.prod   # données cohérentes (groupe « Les Lauriers », 3 écoles)
```

- Images Release, environnement Production, migrations par l'utilisateur `{service}_proprietaire`, services soumis à la RLS ; seule la gateway est exposée (http://localhost:8080).
- L'amorçage écrit `deploy/comptes-amorcage.md` (non versionné) : un compte par rôle et par école. Familles : connexion par téléphone, le code SMS est dans les logs de Communication (http://localhost:18888).
- Mettre à jour un service : `docker compose … build <service>-migration` puis `docker compose … up -d --no-build <service>-migration <service>`.
- Client de bureau sur cette prod : `VITE_API_MODE=http` (voir `clients/ecole-desktop/README.md`).
- HTTPS (Traefik) : superposer `deploy/docker-compose.https.yml` ; passage sur un serveur : `docs/infrastructure/mise-en-production.md`.
- Repartir de zéro (SUPPRIME toutes les données) : `docker compose -f deploy/docker-compose.prod.yml --env-file deploy/.env.prod down -v`, supprimer `deploy/.amorcage-etat.json`, puis relancer la stack et l'amorçage.

## Créer un service avec le modèle

```bash
dotnet new install ./templates/ecole-service
dotnet new ecole-service -n NomDuService -o services/nom-du-service
# slug différent du nom en minuscules : --slug nom-du-service
```

Le modèle produit le projet du service (dossiers Domain, Application, Infrastructure, Api), son projet Contracts (`src/Contracts`), son projet de tests unique, le Dockerfile (image chiselée, utilisateur non root), le filtre de solution et la migration initiale (outbox/inbox). `scripts/generate-services.sh` régénère les 10 services, crée leurs sous-domaines et les ajoute à la solution. Le dossier de sortie doit être `services/<slug>` (chemins relatifs vers `building-blocks/`).

## Migrations EF Core

```bash
dotnet tool restore     # dotnet-ef 10.0.x (dotnet-tools.json)
dotnet ef migrations add NomMigration --project services/finance/src/Finance --output-dir Infrastructure/Persistence/Migrations
```

Après la création d'une table `ITenantOwned`, ajouter `migrationBuilder.EnableTenantRowLevelSecurity("nom_table");` dans la migration.

## Messagerie

- Topic `{service}.{agregat}.v{n}`, clé = identifiant de l'agrégat, en-têtes `traceparent`, `tenant-id`, `event-type`, `event-version`, `content-type`.
- Publication par OUTBOX (même transaction que l'agrégat), relais `BackgroundService` avec `FOR UPDATE SKIP LOCKED`.
- Consommation par INBOX (`event_id` unique) : un doublon est ignoré. 3 nouvelles tentatives à délai croissant, puis `{topic}.dlq`.
- Montants : entier + devise (`XOF`), jamais de décimal.

Détails : `docs/adr/0002-kafka-envelope.md`.

## CI/CD

`.github/workflows/` : un workflow par service (déclenché sur `services/{service}/**` et `building-blocks/**` : restore, build, tests dont architecture, image Docker, push vers `vars.CONTAINER_REGISTRY`, déploiement Helm désactivé tant que `vars.DEPLOY_ENABLED` n'est pas `true`), `building-blocks.yml` (briques, parcours témoin, modèle), `gateway.yml`, `clients.yml` (analyse, tests, MSIX Windows, AAB Android).

## Conventions

- Namespaces = chemins de dossiers. Domaine en français (Eleve, Inscription, CompteEleve), technique en anglais (Repository, Handler, Endpoint).
- Pas de MediatR ni d'AutoMapper : médiateur maison (`ISender`, `ICommand`, `IQuery`, behaviors) et mappings explicites.
- Commentaires courts : une ligne, le fait utile. MAJUSCULES pour l'emphase.
- Aucun secret versionné : user-secrets en dev, variables d'environnement ailleurs.

# Déploiement

Ce dossier contient tout ce qu'il faut pour faire tourner la plateforme, du poste du développeur jusqu'au serveur de production. Le même code et les mêmes images passent par quatre environnements ; seuls la configuration (`.env`), les fournisseurs externes et les données changent.

> Présentation du projet : [`../README.md`](../README.md). Liste de contrôle détaillée avant la mise en ligne : [`../docs/infrastructure/mise-en-production.md`](../docs/infrastructure/mise-en-production.md).

## Les quatre environnements

| | **Local** | **Dev** | **Staging** | **Production** |
|---|---|---|---|---|
| **But** | Écrire et déboguer le code | Vérifier la version telle qu'elle sera livrée | Recette avant la mise en ligne, démonstrations aux écoles | Les vraies écoles |
| **Où** | Poste du développeur | Poste du développeur (« prod locale ») ou serveur de dev partagé | Serveur dédié, identique à la production | Serveur de production |
| **Code lancé** | Sources (`dotnet run`, Aspire), rechargement à chaud | Images Docker Release | Images Release | Images Release |
| **Fichiers** | `docker-compose.dev.yml` ou Aspire | `docker-compose.prod.yml` | `docker-compose.prod.yml` + `docker-compose.https.yml` | `docker-compose.prod.yml` + `docker-compose.https.yml` (ou Helm) |
| **Configuration** | `.env` / user-secrets | `.env.prod` | `.env.staging` | `.env.prod` du serveur |
| **Adresse** | http://localhost:5080 (Aspire) | http://localhost:8080 | https://api-staging.\<domaine\> | https://api.\<domaine\> |
| **HTTPS** | Non | Non (ou auto-signé sur 8443) | Let's Encrypt | Let's Encrypt |
| **Connexion à SQL Server** | `sa`, RLS non appliquée | Utilisateur applicatif, RLS appliquée | RLS appliquée | RLS appliquée |
| **Données** | Démo (`demo/seed.sh`) | Amorçage « Les Lauriers » | Amorçage ou données anonymisées | Réelles, JAMAIS d'amorçage |
| **Mobile Money** | Simulateur | Simulateur | FedaPay `sandbox` | FedaPay `live` |
| **E-mails** | Mailpit | Mailpit (http://localhost:18025) | Postal, domaine de test (ou Mailpit) | Postal ou Postfix, domaine réel |
| **SMS** | Codes dans les logs | Codes dans les logs | Fournisseur SMS, numéros de test | Fournisseur SMS |
| **Application de bureau** | `npm run dev` (mode démo ou http) | `npm run dev`, mode http | Build pointé sur le staging | Build signé, mises à jour automatiques |

```mermaid
flowchart LR
    L["Local<br/>sources, Aspire"] -->|commit, tests verts| D["Dev<br/>images Release<br/>prod locale"]
    D -->|tag de version| S["Staging<br/>serveur, HTTPS<br/>FedaPay sandbox"]
    S -->|recette validée| P["Production<br/>serveur, HTTPS<br/>FedaPay live"]
    P -.->|incident : correctif| L
```

## Fichiers de ce dossier

| Fichier | Rôle | Versionné |
|---|---|---|
| `docker-compose.dev.yml` | Infrastructure seule (SQL Server, Kafka, Kafka UI, Redis, MinIO) pour lancer les services depuis les sources | Oui |
| `docker-compose.prod.yml` | Toute la plateforme en images Release : infrastructure, 10 services et leurs jobs de migration, gateway, Mailpit, tableau de bord OpenTelemetry | Oui |
| `docker-compose.https.yml` | À superposer à la prod : Traefik devant la gateway (HTTPS, Let's Encrypt, HSTS) | Oui |
| `.env.example`, `.env.prod.example` | Modèles des fichiers de configuration | Oui |
| `.env`, `.env.prod`, `.env.staging` | Configuration réelle et SECRETS | **NON** |
| `generer-secrets.sh` | Crée un fichier `.env` avec des secrets aléatoires (droits 600, rien n'est affiché) | Oui |
| `sqlserver/` | Création des 10 bases et de deux utilisateurs par service (`{service}_proprietaire`, `{service}_app`) | Oui |
| `helm/ecole-service/` | Chart Helm générique d'un service (déploiement Kubernetes) | Oui |
| `demo/` | Données de démo de l'école « Les Étoiles » (mode Aspire) | Oui |
| `comptes-amorcage.md`, `.amorcage-etat.json` | Identifiants et état écrits par l'amorçage | **NON** |

## Ce qui tourne

Topologie de `docker-compose.prod.yml` (Dev, Staging et Production) :

```mermaid
flowchart TB
    Client["Application de bureau"] -->|"HTTPS 443"| TR

    subgraph Hote["Serveur (réseau Docker « ecole »)"]
        TR["Traefik<br/>(docker-compose.https.yml)"] --> GW["gateway :8080"]

        subgraph Svc["Services (port 8080, non exposés)"]
            direction LR
            ID[identite] ~~~ PL[plateforme] ~~~ SC[scolarite] ~~~ EV[evaluation] ~~~ VS[vie-scolaire]
            FI[finance] ~~~ RH[rh] ~~~ CM[communication] ~~~ RP[reporting] ~~~ AD[administratif]
        end

        subgraph Mig["Jobs de migration (une fois par démarrage)"]
            M["{service}-migration<br/>utilisateur {service}_proprietaire"]
        end

        GW --> Svc
        M -->|schéma EF Core| SQL
        Svc -->|"utilisateur {service}_app (RLS)"| SQL[("sqlserver<br/>10 bases")]
        Svc <--> KF{{kafka}}
        Svc --> RD[(redis)]
        Svc --> MN[(minio)]
        Svc -.->|traces, logs| OT["aspire-dashboard :18888"]
        CM -.-> MP["mailpit :18025"]
        INIT["sqlserver-init<br/>bases et utilisateurs"] --> SQL
    end

    FI <-->|API, webhook| FP[FedaPay]
    CM --> SMTP[Postal / SMTP]
    CM --> SMS[Fournisseur SMS]
```

Ordre de démarrage, géré par `depends_on` :

```mermaid
flowchart LR
    A[sqlserver] --> B[sqlserver-init]
    B --> C["{service}-migration<br/>(se termine)"]
    K[kafka, redis, minio] --> D
    C --> D["{service}"]
    D --> G[gateway]
    G --> T[traefik]
```

- Chaque `{service}-migration` applique les migrations EF Core avec le compte propriétaire, puis s'arrête. Le service démarre ensuite avec le compte applicatif, qui ne peut ni modifier le schéma ni contourner la RLS.
- Seule la **gateway** (ou Traefik avec HTTPS) est joignable de l'extérieur. Le tableau de bord OpenTelemetry, Mailpit et la console MinIO ont aussi un port : à fermer sur un serveur (voir [Staging](#3-staging)).

---

## 1. Local

Pour écrire du code. Deux façons de faire.

### Option A : Aspire (tout en une commande)

```bash
dotnet run --project aspire/Ecole.AppHost
```

- Démarre SQL Server, Kafka (+ Kafka UI), Redis, MinIO, les 10 services et la gateway (http://localhost:5080).
- Tableau de bord Aspire : http://localhost:15080 (l'URL de connexion s'affiche dans la console) : logs, traces de bout en bout, état des ressources.
- Clé JWT de développement et mot de passe MinIO générés au premier lancement (user-secrets de l'AppHost).
- Données de démo : `deploy/demo/seed.sh`.

### Option B : infrastructure en Docker, services depuis l'IDE

```bash
cp deploy/.env.example deploy/.env           # mots de passe locaux
docker compose -f deploy/docker-compose.dev.yml --env-file deploy/.env up -d
```

Infrastructure exposée : SQL Server 1433, Kafka 9092, Kafka UI 8085, Redis 6379, MinIO 9000/9001. Chaque service se lance ensuite depuis l'IDE ou en ligne de commande :

```bash
dotnet run --project services/scolarite/src/Scolarite -- --migrer      # avec la chaîne de scolarite_proprietaire
export ConnectionStrings__scolarite-db="Server=localhost,1433;Database=scolarite_db;User Id=scolarite_app;Password=<ECOLE_APP_PASSWORD>;TrustServerCertificate=True"
export ConnectionStrings__kafka=localhost:9092
export Auth__DevSigningKey=<clé d'au moins 32 caractères>
dotnet run --project services/scolarite/src/Scolarite
```

```mermaid
flowchart LR
    subgraph Poste["Poste du développeur"]
        IDE["IDE / dotnet run<br/>services et gateway"]
        APP["npm run dev<br/>Vite :5173 + Electron"]
        subgraph Docker["docker-compose.dev.yml"]
            SQL[(SQL Server 1433)]
            KF{{Kafka 9092}}
            UI[Kafka UI 8085]
            RD[(Redis 6379)]
            MN[(MinIO 9000)]
        end
    end
    APP -->|"/api relayé par Vite"| IDE
    IDE --> SQL & KF & RD & MN
```

### Application de bureau en local

```bash
cd clients/ecole-desktop
cp .env.example .env
#   VITE_API_MODE=demo  -> données fictives embarquées, aucun serveur nécessaire
#   VITE_API_MODE=http  -> la passerelle ; Vite relaie /api vers VITE_PROXY_PASSERELLE
npm install && npm run dev
```

> Mac Apple Silicon : l'image SQL Server n'existe qu'en amd64. Activer l'émulation Rosetta (Docker Desktop ou OrbStack) et prévoir 2 Go de mémoire pour le conteneur.

---

## 2. Dev

La **version livrée**, sur une machine de développement : images Release, environnement `Production`, RLS appliquée, migrations par jobs, seule la gateway exposée. C'est ici qu'on vérifie qu'une fonctionnalité marche « comme en vrai » avant le staging.

### Premier lancement

```bash
deploy/generer-secrets.sh deploy/.env.prod          # ou : cp deploy/.env.prod.example deploy/.env.prod, puis remplir
docker compose -f deploy/docker-compose.prod.yml --env-file deploy/.env.prod up -d --build
dotnet run --project tools/Ecole.Amorcage -- --env deploy/.env.prod
```

L'amorçage crée, par les API, le groupe « Les Lauriers » (3 écoles, classes, élèves, familles, personnel, paiements) et écrit `deploy/comptes-amorcage.md` : un compte par rôle et par école. Il est idempotent (état dans `deploy/.amorcage-etat.json`) : le relancer ne crée pas de doublons.

| Adresse | Contenu |
|---|---|
| http://localhost:8080 | Gateway (API) |
| http://localhost:18888 | Traces et logs OpenTelemetry, dont les codes SMS de connexion des familles (logs de Communication) |
| http://localhost:18025 | E-mails envoyés (Mailpit) |
| http://localhost:19001 | Console MinIO (fichiers) |

Ports modifiables dans `.env.prod` : `GATEWAY_PORT`, `DASHBOARD_PORT`, `MAILPIT_PORT`, `MINIO_CONSOLE_PORT`.

### Mettre à jour un service après une modification

```bash
docker compose -f deploy/docker-compose.prod.yml --env-file deploy/.env.prod build finance-migration
docker compose -f deploy/docker-compose.prod.yml --env-file deploy/.env.prod up -d --no-build finance-migration finance
```

Le job de migration et le service partagent la même image (`ecole/finance:local`) : construire l'un construit l'autre.

### Tester le HTTPS en local

```bash
# dans .env.prod : HTTP_PORT=8088, HTTPS_PORT=8443 (DOMAINE=localhost, CERT_RESOLVER vide)
docker compose -f deploy/docker-compose.prod.yml -f deploy/docker-compose.https.yml --env-file deploy/.env.prod up -d
curl -k https://localhost:8443/api/identite/v1/ping     # certificat auto-signé de Traefik
```

Pour revenir au HTTP simple, relancer la commande sans `docker-compose.https.yml`. Lancer l'amorçage AVANT de passer en HTTPS : le certificat auto-signé n'est pas accepté par l'outil.

### Repartir de zéro

```bash
docker compose -f deploy/docker-compose.prod.yml --env-file deploy/.env.prod down -v   # SUPPRIME toutes les données
rm deploy/.amorcage-etat.json
```

Puis relancer la stack et l'amorçage.

---

## 3. Staging

Une **copie de la production** sur un serveur séparé : même compose, même HTTPS, mêmes types de fournisseurs, mais en mode test et sans données réelles. Elle sert à la recette (chaque version y passe avant la production) et aux démonstrations aux écoles.

> Il n'y a pas de fichier compose propre au staging : c'est la configuration de production avec un autre fichier `.env`. Le serveur de staging doit être séparé de celui de production (Traefik occupe les ports 80 et 443, et les données ne doivent jamais se mélanger).

### Préparer le serveur (une fois)

- Petit VPS Linux (4 vCPU, 8 Go de RAM au minimum : SQL Server, Kafka et 11 conteneurs .NET), Docker et le plugin compose.
- DNS : un enregistrement A (et AAAA) `api-staging.<domaine>` vers le serveur ; ports 80 et 443 ouverts, tout le reste fermé.
- Cloner le dépôt sur la version à recetter (`git checkout <tag>`).

### Configurer

```bash
deploy/generer-secrets.sh deploy/.env.staging      # secrets PROPRES au staging, jamais ceux de la production
```

Puis compléter `deploy/.env.staging` :

```ini
DOMAINE=api-staging.exemple.bj
ACME_EMAIL=admin@exemple.bj
CERT_RESOLVER=letsencrypt
HTTP_PORT=80
HTTPS_PORT=443

# Outils internes : écoute locale seulement, accès par tunnel SSH
DASHBOARD_PORT=127.0.0.1:18888
MAILPIT_PORT=127.0.0.1:18025
MINIO_CONSOLE_PORT=127.0.0.1:19001

MOBILE_MONEY_MODE=FedaPay
FEDAPAY_ENVIRONNEMENT=sandbox
FEDAPAY_CLE_SECRETE=<clé sandbox>
FEDAPAY_SECRET_WEBHOOK=<secret du webhook sandbox>

# Mailpit (EMAIL_HOTE=mailpit) ou un serveur Postal sur un domaine de test
EMAIL_EXPEDITEUR=ne-pas-repondre@staging.exemple.bj
```

Webhook FedaPay (sandbox) : `https://api-staging.<domaine>/api/finance/v1/webhooks/fedapay`.

### Lancer

```bash
docker compose -f deploy/docker-compose.prod.yml -f deploy/docker-compose.https.yml --env-file deploy/.env.staging up -d --build

# Données fictives pour la recette (SDK .NET 10 sur le serveur), par l'adresse publique : la gateway n'a plus de port direct
dotnet run --project tools/Ecole.Amorcage -- --gateway https://api-staging.exemple.bj --env deploy/.env.staging --etat deploy/.amorcage-etat-staging.json
```

L'amorçage n'utilise que `ADMIN_EMAIL`, `ADMIN_MOT_DE_PASSE` et `COMPTES_MOT_DE_PASSE` du fichier `--env` ; il écrit les identifiants créés dans `deploy/comptes-amorcage.md` (non versionné, à ne pas copier hors du serveur).

Accéder aux outils internes depuis son poste :

```bash
ssh -L 18888:127.0.0.1:18888 -L 18025:127.0.0.1:18025 utilisateur@serveur-staging
# puis http://localhost:18888 (traces) et http://localhost:18025 (e-mails)
```

### Recette

- Construire l'application de bureau sur le staging : `VITE_API_BASE_URL=https://api-staging.<domaine>` dans `clients/ecole-desktop/.env`, puis `npm run package:win` ou `npm run package:mac`.
- Parcours à dérouler à chaque version : connexion de chaque rôle, inscription jusqu'au reçu, paiement Mobile Money MTN, Moov et Celtiis (sandbox), saisie de notes et publication d'un bulletin, appel, demande et délivrance d'un document, transfert entre deux écoles.
- Vérifier : certificat valide, redirection HTTP vers HTTPS, en-tête HSTS, aucune erreur dans les traces.

---

## 4. Production

Deux façons de faire, selon la taille. **Commencer par l'option A** : c'est celle qui a été validée de bout en bout.

### Option A : un serveur, Docker Compose et Traefik

```mermaid
flowchart LR
    subgraph Internet
        APP[Applications de bureau<br/>des écoles]
        FP[FedaPay]
    end
    subgraph VPS["Serveur de production"]
        TR["Traefik<br/>:80 -> :443<br/>Let's Encrypt, HSTS"]
        GW[gateway]
        S["10 services"]
        D[("SQL Server, MinIO<br/>volumes sauvegardés")]
        K{{Kafka, Redis}}
        TR --> GW --> S --> D
        S <--> K
    end
    subgraph Sauvegardes["Hors du serveur"]
        B[("Copies chiffrées<br/>sqlserver-data, minio-data,<br/>letsencrypt")]
        V["Coffre de secrets<br/>copie de .env.prod"]
    end
    APP -->|HTTPS| TR
    FP -->|webhook signé| TR
    D -.->|chaque nuit| B
```

**Mise en place (une fois)** : suivre la liste de contrôle [`mise-en-production.md`](../docs/infrastructure/mise-en-production.md). En résumé :

1. **Serveur** : VPS Linux (8 vCPU, 16 Go de RAM conseillés), Docker, pare-feu (80 et 443 seulement), accès SSH par clé.
2. **DNS** : `api.<domaine>` vers le serveur.
3. **Secrets** : `deploy/generer-secrets.sh deploy/.env.prod` SUR LE SERVEUR, puis compléter `ADMIN_EMAIL`, `DOMAINE`, `ACME_EMAIL`, `CERT_RESOLVER=letsencrypt`, les ports internes en `127.0.0.1:` (comme en staging), FedaPay `live`, SMTP. Garder une copie chiffrée dans un coffre : perdre `RH_CLE_CHIFFREMENT_MONTANTS` rend les salaires illisibles, perdre `IDENTITE_CLE_SIGNATURE` déconnecte tout le monde.
4. **Fournisseurs** : FedaPay en `live` (nouvelle clé et nouveau secret de webhook), Postal avec SPF, DKIM, DMARC et PTR, fournisseur SMS (OBLIGATOIRE avant d'ouvrir l'accès aux familles : leur code de connexion arrive par SMS).
5. **Premier démarrage** :

   ```bash
   docker compose -f deploy/docker-compose.prod.yml -f deploy/docker-compose.https.yml --env-file deploy/.env.prod up -d --build
   ```

   Les jobs de migration créent les bases et le premier administrateur plateforme (`ADMIN_EMAIL`). **Ne PAS lancer l'amorçage** : les écoles sont créées par l'administrateur depuis Plateforme.
6. **Application de bureau** : `VITE_API_BASE_URL=https://api.<domaine>`, installateurs signés (Windows et macOS), dépôt sur le serveur de mises à jour (`publish.url` de `package.json`) ; l'origine `ecole://app` est déjà autorisée par la gateway.

**Livrer une nouvelle version** :

```mermaid
sequenceDiagram
    autonumber
    actor Ops as Exploitant
    participant G as Dépôt Git
    participant S as Serveur
    participant M as Jobs de migration
    participant Svc as Services

    Ops->>S: sauvegarde (sqlserver-data, minio-data)
    Ops->>G: git fetch, git checkout v1.4.0 (déjà recetté en staging)
    Ops->>S: docker compose ... build
    Ops->>S: docker compose ... up -d
    S->>M: migrations EF Core (compte propriétaire)
    M-->>S: terminé
    S->>Svc: redémarrage des services modifiés
    Ops->>Svc: GET /api/{service}/v1/ping, traces sans erreur
```

```bash
cd ecole-platform && git fetch --tags && git checkout v1.4.0
docker compose -f deploy/docker-compose.prod.yml -f deploy/docker-compose.https.yml --env-file deploy/.env.prod up -d --build
```

- Une migration peut être irréversible : toujours sauvegarder AVANT, et ne livrer que des versions passées par le staging.
- **Retour arrière** : revenir au tag précédent et relancer ; si une migration a modifié le schéma, restaurer la sauvegarde.
- **Sauvegardes** : volumes `sqlserver-data`, `minio-data` et `letsencrypt`, chaque nuit, copiés hors du serveur, avec un test de restauration régulier (sur le staging).

### Option B : Kubernetes et Helm (montée en charge)

Quand une seule machine ne suffit plus, chaque service se déploie avec le chart générique `helm/ecole-service` :

```mermaid
flowchart TB
    CI["GitHub Actions<br/>un workflow par service"] -->|image| REG[(Registre d'images)]
    CI -->|"helm upgrade --install<br/>si vars.DEPLOY_ENABLED"| K8S
    subgraph K8S["Cluster Kubernetes, namespace ecole"]
        ING[Ingress HTTPS] --> GW[gateway]
        GW --> SVC["Deployment {service}<br/>2 réplicas, HPA 2 à 6"]
        JOB["Job de migration<br/>hook pre-install / pre-upgrade"] -.-> DB
        SVC --> DB[(SQL Server managé)]
        NP["NetworkPolicy :<br/>seule la gateway joint les services"] -.- SVC
    end
    SEC["Secrets du cluster<br/>(existingSecret)"] -.-> SVC
    SEC -.-> JOB
```

- Le chart fournit : Deployment, Service, HPA, NetworkPolicy et le Job de migration (hook Helm). Les secrets attendus par service sont listés dans `helm/ecole-service/values.yaml` ; ils sont créés hors du chart, jamais dans le dépôt.
- Les workflows `.github/workflows/<service>.yml` construisent et publient l'image puis lancent `helm upgrade --install` quand la variable de dépôt `DEPLOY_ENABLED` vaut `true` (désactivé aujourd'hui).
- **Pas encore fourni** : chart de la gateway et de l'Ingress, et l'infrastructure (SQL Server, Kafka, Redis, stockage objet), à prendre en services managés ou en opérateurs Kubernetes.

---

## Secrets par environnement

| | Local | Dev | Staging | Production |
|---|---|---|---|---|
| Où | user-secrets (Aspire), `.env` | `.env.prod` | `.env.staging` sur le serveur | `.env.prod` sur le serveur, copie chiffrée dans un coffre |
| Création | Automatique (Aspire) ou à la main | `generer-secrets.sh` | `generer-secrets.sh` | `generer-secrets.sh` |
| FedaPay | Aucun (simulateur) | Aucun (simulateur) | Clés `sandbox` | Clés `live` |
| Partage entre environnements | Jamais | Jamais | Jamais | Jamais |

Rôle et rotation de chaque secret : [`mise-en-production.md`](../docs/infrastructure/mise-en-production.md#1-secrets).

## Dépannage

| Symptôme | Cause probable | Solution |
|---|---|---|
| « Passerelle injoignable (Failed to fetch) » dans l'app packagée | Origine `ecole://app` refusée par le CORS | Vérifier `Gateway__OriginesAutorisees__*` de la gateway |
| Un service redémarre en boucle au démarrage | Job de migration en échec, ou secret manquant | `docker compose ... logs {service}-migration {service}` |
| Erreurs d'API Docker de Traefik | Version de Traefik trop ancienne pour le moteur Docker | Garder `traefik:v3.6` ou plus récent |
| SQL Server ne démarre pas sur Mac | Image amd64 seulement | Émulation Rosetta, 2 Go de mémoire |
| Les familles ne reçoivent pas leur code | Pas de fournisseur SMS en Dev | Lire le code dans les logs de Communication (http://localhost:18888) |
| Pas de certificat Let's Encrypt | DNS pas encore propagé, ou port 80/443 fermé | Vérifier `dig api.<domaine>` et le pare-feu, puis `docker compose ... logs traefik` |
| Données d'une autre école visibles | Ne doit jamais arriver : la RLS l'empêche | Vérifier que les services utilisent `{service}_app` et non `sa` |

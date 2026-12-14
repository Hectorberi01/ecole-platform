# Plateforme École

Logiciel de gestion des écoles privées du Bénin et de l'espace UEMOA, édité par **HBA Tech et Trade**.
Une seule plateforme en ligne (SaaS) pour toute la vie d'une école : inscriptions, scolarité payée par tranches, notes et bulletins, absences, emploi du temps, personnel et paie, documents officiels, et le lien avec les familles.

- **Backend** : 10 microservices .NET 10, une passerelle YARP, SQL Server 2022, Kafka, Redis, MinIO.
- **Client** : une application de bureau (Electron + React) pour Windows et macOS, un tableau de bord par rôle.
- **Déploiement** : voir [`deploy/README.md`](deploy/README.md) (local, dev, staging, production).

---

## Le problème

Dans la plupart des écoles privées de la région, la gestion repose encore sur des registres papier, des cahiers et quelques fichiers Excel isolés. Les conséquences sont connues de tous les fondateurs :

| Constat sur le terrain | Conséquence |
|---|---|
| Scolarité payée en espèces, par tranches, avec des reçus écrits à la main | Impayés mal suivis, erreurs de caisse, reçus contestés, fraude difficile à détecter |
| Notes recopiées d'un cahier à l'autre, moyennes calculées à la main | Bulletins en retard, erreurs de calcul, conseils de classe mal préparés |
| Les parents apprennent une absence ou un impayé des semaines plus tard | Décrochage scolaire détecté trop tard, relances par téléphone une à une |
| Certificats, attestations et cartes d'élève faits sous Word | Documents faciles à falsifier, aucun registre de ce qui a été délivré |
| Un élève qui change d'école repart de zéro (dossier papier, bulletins perdus) | Ressaisie, pièces manquantes, contestations entre écoles |
| Groupes scolaires avec plusieurs sites, chacun avec ses propres fichiers | Aucune vue consolidée pour le fondateur |
| Connexion internet instable, paiements surtout en Mobile Money | Les logiciels pensés pour l'Europe ne collent pas au terrain |

## Le but

Donner à chaque acteur de l'école **un outil unique, simple et fiable**, et au fondateur **une vue claire et à jour** de son ou ses écoles :

1. **Fiabiliser l'argent** : échéancier par élève, encaissements en caisse ou en Mobile Money (MTN, Moov, Celtiis via FedaPay), reçus numérotés, impayés visibles en temps réel, comptabilité et budget.
2. **Fiabiliser la pédagogie** : saisie des notes, moyennes et rangs calculés, conseils de classe, bulletins publiés aux familles.
3. **Rapprocher les familles** : les parents suivent notes, absences, échéances et paiements, et reçoivent les alertes par SMS, e-mail ou dans l'application.
4. **Sécuriser les documents** : certificats et cartes numérotés, vérifiables par QR code, registre des documents délivrés.
5. **Faire circuler l'élève** : transfert d'une école à l'autre avec consentement du parent, dossier transmis sans ressaisie.
6. **Tenir compte du terrain** : saisie hors ligne rejouée sans doublon, montants en FCFA sans décimales, langues locales prévues pour les messages.

```mermaid
mindmap
  root((Plateforme École))
    Argent
      Échéanciers par tranches
      Caisse et reçus
      Mobile Money
      Comptabilité et budget
    Pédagogie
      Notes et moyennes
      Conseils de classe
      Bulletins
    Vie scolaire
      Emploi du temps
      Appel et absences
      Discipline
    Familles
      Suivi des enfants
      Alertes SMS et e-mail
      Messagerie
    Administration
      Inscriptions et transferts
      Documents vérifiables
      Examens nationaux
    Personnel
      Contrats et affectations
      Feuilles d'heures
      Paie
```

## Qui l'utilise

Chaque compte a un ou plusieurs rôles, dans une ou plusieurs écoles. Le client affiche un tableau de bord différent selon le rôle choisi.

| Rôle | Ce qu'il fait dans la plateforme |
|---|---|
| **Fondateur** | Vue consolidée de ses écoles (effectifs, encaissements, impayés), paramètres, comptes de la direction |
| **Directeur** | Pilotage de l'école, années scolaires, validation des inscriptions, de la paie et des documents |
| **Censeur** | Classes, emploi du temps, plans d'évaluation, conseils de classe |
| **Secrétaire** | Élèves, inscriptions, transferts, documents, cartes, examens nationaux |
| **Caissier** | Encaissements en espèces ou Mobile Money, reçus, sessions de caisse |
| **Comptable** | Dépenses, budget, grand livre, préparation de la paie |
| **Enseignant** | Appel, cahier de textes, saisie des notes, sa feuille d'heures |
| **Surveillant** | Absences, retards, incidents |
| **Parent** | Suivi de ses enfants, paiements, demandes de documents, consentement aux transferts |
| **Élève** | Notes, emploi du temps, devoirs |
| **Administrateur plateforme** (HBA) | Écoles clientes, abonnements, crédits SMS, assistance |

```mermaid
flowchart LR
    subgraph Ecole["École (un tenant)"]
        F[Fondateur] --- D[Directeur]
        D --- C[Censeur]
        D --- S[Secrétaire]
        D --- CA[Caissier]
        D --- CO[Comptable]
        C --- E[Enseignant]
        C --- SU[Surveillant]
    end
    subgraph Familles
        P[Parent] --- EL[Élève]
    end
    HBA[Administrateur plateforme HBA] -->|crée et facture| Ecole
    Familles <-->|alertes, paiements, documents| Ecole
```

## Ce que couvre chaque service

| Service | Domaine | Exemples |
|---|---|---|
| **Identité** | Comptes, connexion, rôles, sessions | Mot de passe pour le personnel, code SMS pour les familles, jetons signés, paramètres de l'école |
| **Plateforme** | Le logiciel de HBA | Écoles clientes, offres, abonnements, factures SaaS, crédits SMS |
| **Scolarité** | Élèves et classes | Années scolaires, classes, inscriptions et réinscriptions, tuteurs, transferts, import Excel |
| **Évaluation** | Notes et bulletins | Plans d'évaluation, notes, moyennes, conseils de classe, bulletins |
| **Vie scolaire** | Le quotidien | Emploi du temps, séances, appel, absences, cahier de textes, discipline |
| **Finance** | L'argent des familles et de l'école | Grilles tarifaires, échéanciers, caisse, Mobile Money, dépenses, budget, grand livre |
| **RH** | Le personnel | Embauche, contrats, affectations, congés, feuilles d'heures, paie |
| **Communication** | Les messages | Notifications (application, SMS, e-mail), préférences, messagerie, annonces, rendez-vous |
| **Reporting** | Les tableaux de bord | Projections consolidées : effectifs, encaissements, impayés, assiduité |
| **Administratif** | Les documents officiels | Certificats et attestations vérifiables, cartes d'élève, examens nationaux (CEP, BEPC, BAC) |

---

## Vue d'ensemble

```mermaid
flowchart TB
    subgraph Postes["Postes des utilisateurs"]
        APP["Application de bureau<br/>Electron + React<br/>Windows, macOS"]
    end

    subgraph Plateforme["Plateforme (serveur)"]
        PX["Traefik<br/>HTTPS, Let's Encrypt"]
        GW["Gateway YARP<br/>JWT, école courante,<br/>limite de débit, CORS"]
        subgraph Services["10 microservices .NET 10"]
            ID[Identité]
            PL[Plateforme]
            SC[Scolarité]
            EV[Évaluation]
            VS[Vie scolaire]
            FI[Finance]
            RH[RH]
            CM[Communication]
            RP[Reporting]
            AD[Administratif]
        end
        SQL[("SQL Server 2022<br/>une base par service<br/>RLS par école")]
        KF{{"Kafka<br/>événements"}}
        RD[("Redis<br/>cache, limites")]
        MN[("MinIO<br/>fichiers, PDF, photos")]
    end

    subgraph Externes["Fournisseurs externes"]
        FP[FedaPay<br/>Mobile Money]
        SMTP[Postal / SMTP<br/>e-mails]
        SMS[Passerelle SMS<br/>à choisir]
    end

    APP -->|HTTPS /api/service/v1| PX --> GW --> Services
    Services --> SQL
    Services <--> KF
    Services --> RD
    Services --> MN
    FI <-->|paiements, webhooks| FP
    CM --> SMTP
    CM --> SMS
```

Règles d'architecture :

- **Un service = une base** : aucun service ne lit la base d'un autre. Ils se parlent par **événements Kafka** (publiés via une outbox, consommés via une inbox) et ne partagent que leurs projets `Contracts`.
- **Clean Architecture dans chaque service** : un seul projet de code (`Domain/`, `Application/`, `Infrastructure/`, `Api/`), règles de dépendances vérifiées par des tests d'architecture.
- **CQRS** : commandes sur les agrégats, requêtes sur des modèles de lecture SQL, médiateur maison (pas de MediatR).
- **Seule la gateway est exposée** ; les services sont sur un réseau privé.

### Comment les services se parlent

Principaux flux d'événements (le catalogue complet est dans [`docs/architecture/evenements.md`](docs/architecture/evenements.md)) :

```mermaid
flowchart LR
    PL[Plateforme] -->|EcoleProvisionnee| ID[Identité]
    ID -->|EcoleCreee| SC[Scolarité]
    ID -->|OtpDemande, CompteTuteurLie| CM[Communication]
    SC -->|InscriptionDemandee, EleveTransfere| FI[Finance]
    SC -->|EleveInscrit| EV[Évaluation]
    SC -->|EleveInscrit| VS[Vie scolaire]
    SC -->|EleveInscrit, EleveCree| AD[Administratif]
    SC -->|EffectifConstate| PL
    FI -->|FraisInscriptionPayes| SC
    FI -->|PaiementRecu, EcheanceEnRetard| CM
    FI -->|EcheancierCree, PaiementRecu| RP[Reporting]
    EV -->|BulletinPublie| AD
    EV -->|NotesPubliees, BulletinPublie| CM
    EV -->|DecisionConseilPrise| SC
    VS -->|AbsenceSignalee, SanctionPrononcee| CM
    VS -->|SeanceEffectuee| RH[RH]
    RH -->|PersonnelEmbauche| ID
    RH -->|EnseignantAffecte| EV
    RH -->|EnseignantAffecte| VS
    RH -->|PaieValidee| RP
```

Une écriture et son événement partent dans la **même transaction** ; un événement reçu deux fois n'est traité qu'une fois :

```mermaid
sequenceDiagram
    autonumber
    participant U as Client
    participant S as Scolarité
    participant DB as Base scolarite_db
    participant K as Kafka
    participant F as Finance
    participant DBF as Base finance_db

    U->>S: POST /inscriptions (demande d'inscription)
    S->>DB: BEGIN : inscription + événement InscriptionDemandee dans l'outbox
    S->>DB: COMMIT
    S-->>U: 204
    loop relais de l'outbox
        S->>DB: lit les événements non publiés
        S->>K: publie scolarite.inscription.v1 (InscriptionDemandee)
    end
    K->>F: InscriptionDemandee
    F->>DBF: inbox : event_id déjà vu ? sinon échéancier créé
    Note over F,K: Échec : 3 nouvelles tentatives, puis {topic}.dlq
```

### Une plateforme, plusieurs écoles

Chaque école est un **tenant**. L'identifiant de l'école voyage dans le jeton ; chaque table métier porte une colonne `tenant_id`, protégée par la **sécurité au niveau des lignes (RLS) de SQL Server** : même en cas d'erreur dans le code, une école ne peut pas lire les données d'une autre.

```mermaid
flowchart LR
    U[Utilisateur] -->|connexion| ID[Identité]
    ID -->|jeton : école courante + rôles| U
    U -->|requête + jeton| GW[Gateway]
    GW -->|vérifie le jeton,<br/>limite par école| S[Service]
    S -->|SESSION_CONTEXT tenant_id| DB[(SQL Server)]
    DB -->|"politique RLS :<br/>WHERE tenant_id = école courante"| S
```

Un utilisateur présent dans plusieurs écoles (un parent dont les enfants sont dans deux écoles, un enseignant vacataire) garde **un seul compte** et choisit son école ; un fondateur de groupe passe d'un site à l'autre.

### Un parcours complet : de l'inscription au reçu

```mermaid
sequenceDiagram
    actor Sec as Secrétaire
    actor Pa as Parent
    actor Cai as Caissier
    participant SC as Scolarité
    participant FI as Finance
    participant FP as FedaPay
    participant CM as Communication

    Sec->>SC: demande d'inscription dans une classe
    SC-->>FI: InscriptionDemandee
    FI->>FI: échéancier selon la grille (tranches, réductions)
    alt paiement à la caisse
        Cai->>FI: encaissement en espèces
    else paiement Mobile Money
        Pa->>FI: paie depuis l'application
        FI->>FP: transaction MTN, Moov ou Celtiis
        FP-->>FI: webhook signé : payé
    end
    FI->>FI: reçu numéroté, échéances soldées
    FI-->>CM: PaiementRecu
    CM->>Pa: SMS ou e-mail : reçu
    FI-->>SC: FraisInscriptionPayes
    SC->>SC: inscription validée
    SC-->>CM: EleveInscrit (aussi Évaluation, Vie scolaire, Administratif, Reporting)
```

---

## État du projet (décembre 2026)

| Fait | Reste à faire |
|---|---|
| 10 services, gateway, base de données SQL Server avec RLS | Choisir et brancher un **fournisseur SMS** (les codes de connexion des familles en dépendent) |
| Application de bureau branchée sur le serveur pour tous les rôles | Louer le **serveur** de staging puis de production |
| Mobile Money via FedaPay (testé en simulateur), e-mails via SMTP (Postal) | Certificats de signature Windows et macOS de l'application |
| Prod locale complète, HTTPS validé en local, données de démonstration | Sauvegardes automatisées et test de restauration |
| Tests : domaine, application, API, architecture, rendu de tous les écrans | Workflow CI `clients.yml` obsolète (ancien client Flutter) à remplacer par `clients/ecole-desktop/ci/ecole-desktop.yml` |

---

## Démarrer en 5 minutes

Prérequis : SDK .NET 10, Docker, Node.js (LTS).

```bash
# 1. Le serveur complet, comme en production (images Release)
cp deploy/.env.prod.example deploy/.env.prod                  # choisir les secrets locaux
docker compose -f deploy/docker-compose.prod.yml --env-file deploy/.env.prod up -d --build

# 2. Des données cohérentes : groupe « Les Lauriers », 3 écoles, comptes par rôle
dotnet run --project tools/Ecole.Amorcage -- --env deploy/.env.prod
#    -> identifiants dans deploy/comptes-amorcage.md (non versionné)

# 3. L'application de bureau, branchée sur ce serveur
cd clients/ecole-desktop && cp .env.example .env              # VITE_API_MODE=http
npm install && npm run dev
```

Les autres façons de lancer le projet (Aspire, staging, production) sont décrites dans [`deploy/README.md`](deploy/README.md).

---

## Arborescence

| Dossier | Contenu |
|---|---|
| `services/` | Les 10 services : `identite`, `plateforme`, `scolarite`, `evaluation`, `vie-scolaire`, `finance`, `rh`, `communication`, `reporting`, `administratif` |
| `gateway/Ecole.Gateway` | YARP : routes `/api/{service}/v1/**`, JWT, école courante, limite de débit par école, CORS |
| `building-blocks/` | Briques partagées `BuildingBlocks.*` : Domain, Application (médiateur, behaviors, Result), Messaging (outbox, inbox, DLQ), Tenancy (RLS), Persistence, Web, Adapters (stockage, e-mail, SMS…), Testing |
| `clients/ecole-desktop` | Application de bureau Electron + React (voir son [README](clients/ecole-desktop/README.md)) |
| `aspire/` | AppHost (tout le système en développement) et ServiceDefaults (OpenTelemetry, health checks, résilience) |
| `tools/Ecole.Amorcage` | Données de démonstration cohérentes, créées par les API |
| `deploy/` | Fichiers docker-compose, scripts SQL Server, HTTPS, secrets, chart Helm, guide de déploiement |
| `templates/ecole-service` | Modèle `dotnet new ecole-service` |
| `tests/Ecole.EndToEnd.Tests` | Parcours témoin Scolarité -> Kafka -> Finance (Testcontainers) |
| `docs/` | ADR, notes par couche (`domain`, `application`, `api`, `infrastructure`), catalogue des événements, audits |

Chaque service compte trois projets :

```
services/finance/
├── src/Finance/            # UN projet de code : Domain/, Application/, Infrastructure/, Api/
├── src/Contracts/          # Finance.Contracts : événements publiés, sans dépendance
└── tests/Finance.Tests/    # UN projet de tests : Domain/, Application/, Api/, Architecture/
```

```mermaid
flowchart LR
    Api --> Application
    Infrastructure --> Application
    Application --> Domain
    Infrastructure --> Domain
    Domain --> BBD[BuildingBlocks.Domain]
    Application -.->|ports| BBA[BuildingBlocks.Application]
    Api -.->|jamais| Infrastructure
    X[Autre service] -.->|seulement| Contracts
```

## Développer

### Construire et tester

```bash
dotnet build EcolePlatform.sln              # 0 avertissement : TreatWarningsAsErrors
dotnet test EcolePlatform.sln               # Docker requis (SQL Server et Kafka via Testcontainers)
dotnet test services/finance/Finance.slnf   # un seul service
```

- Les règles de couches sont vérifiées par namespace (NetArchTest, `tests/*/Architecture`) : Domain -> rien (sauf BuildingBlocks.Domain) ; Application -> Domain et ports ; Infrastructure -> pas d'Api ; Contracts -> rien ; jamais le code d'un autre service.
- Un fichier `.cs` = un seul type de premier niveau (vérifié par `building-blocks/tests/UnitTests/UnTypeParFichierTests.cs`).
- Client : `npm test` (unitaires), `npm run test:rendu` (tous les écrans de tous les rôles), `npm run test:e2e` (Playwright).

### Créer un service

```bash
dotnet new install ./templates/ecole-service
dotnet new ecole-service -n NomDuService -o services/nom-du-service
```

Le modèle produit le projet du service, son projet Contracts, son projet de tests, le Dockerfile (image chiselée, utilisateur non root), le filtre de solution et la migration initiale (outbox, inbox).

### Migrations EF Core

```bash
dotnet tool restore
dotnet ef migrations add NomMigration --project services/finance/src/Finance --output-dir Infrastructure/Persistence/Migrations
```

Après la création d'une table `ITenantOwned`, ajouter `migrationBuilder.EnableTenantRowLevelSecurity("nom_table");` dans la migration.

### Messagerie

- Topic `{service}.{agregat}.v{n}`, clé = identifiant de l'agrégat, en-têtes `traceparent`, `tenant-id`, `event-type`, `event-version`.
- Publication par OUTBOX, consommation par INBOX (`event_id` unique), 3 nouvelles tentatives puis `{topic}.dlq`.
- Montants : entier + devise (`XOF`), jamais de décimal.

Détails : [`docs/adr/0002-kafka-envelope.md`](docs/adr/0002-kafka-envelope.md).

### Conventions

- Namespaces = chemins de dossiers. Domaine en français (Eleve, Inscription, Echeancier), technique en anglais (Repository, Handler, Endpoint).
- Pas de MediatR ni d'AutoMapper : médiateur maison (`ISender`, `ICommand`, `IQuery`, behaviors) et mappings explicites.
- Commentaires courts : une ligne, le fait utile. MAJUSCULES pour l'emphase.
- Aucun secret versionné : user-secrets en développement, fichiers `.env*` non versionnés ou variables d'environnement ailleurs.

### CI

`.github/workflows/` : un workflow par service (build, tests dont architecture, image Docker, déploiement Helm désactivé tant que `vars.DEPLOY_ENABLED` n'est pas `true`), `building-blocks.yml`, `gateway.yml`. Application de bureau : `clients/ecole-desktop/ci/ecole-desktop.yml`.

## Documentation

| Sujet | Où |
|---|---|
| Déploiement (local, dev, staging, production) | [`deploy/README.md`](deploy/README.md) |
| Liste de contrôle avant la mise en production | [`docs/infrastructure/mise-en-production.md`](docs/infrastructure/mise-en-production.md) |
| Décisions d'architecture | [`docs/adr/`](docs/adr/) |
| Modèle du domaine, par service | [`docs/domain/`](docs/domain/) |
| Conventions applicatives, par service | [`docs/application/`](docs/application/) |
| API et contrats HTTP | [`docs/api/README.md`](docs/api/README.md) ; OpenAPI de chaque service : `GET /api/<service>/v1/openapi.json` |
| Événements d'intégration | [`docs/architecture/evenements.md`](docs/architecture/evenements.md) |
| Infrastructure (persistance, messagerie, fournisseurs, secrets) | [`docs/infrastructure/README.md`](docs/infrastructure/README.md) |

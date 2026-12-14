# Couche infrastructure

Lot 1 : persistance (EF Core 10 + SQL Server 2022), RLS, migrations, outbox / inbox Kafka avec reprise et DLQ, abonnements, lectures SQL.
Lot 2 : stockage objet (MinIO), Redis, PDF (QuestPDF) et Excel (ClosedXML), tâches planifiées (Quartz), SignalR, adaptateurs SMS, WhatsApp, push, e-mail et Mobile Money. Reste à venir : schema registry.

## Conventions de persistance (BuildingBlocks.Persistence)

| Sujet | Mise en œuvre |
|---|---|
| Nommage | snake_case (EFCore.NamingConventions). Un identifiant typé `XxxId` non suffixé devient `{nom}_id` (`ConventionsEcole.SuffixerIdentifiants`). |
| Types | Énumérations en texte (60). Identifiants typés en `uuid`. `Money` : `{nom}` bigint + `{nom}_devise` char(3) (`Argent`). Value object à une valeur : `EnValeur()` (relu par son constructeur privé, sans revalidation). |
| Collections | Entité enfant avec montant ou type complexe : `HasMany` + table propre + `AutoInclude`. Sinon `OwnsMany`. Listes simples (`List<Guid>`, `List<TypeFrais>`) : colonne JSON (`nvarchar(max)`, `OPENJSON` en SQL). |
| Constructeurs | EF passe par un constructeur privé sans paramètre quand un paramètre ne correspond à aucune propriété (types complexes). Ces constructeurs sont marqués « Réservé à EF Core ». |
| Tenant | `ITenantOwned` : colonne `tenant_id` + filtre global. Entité enfant ou projection sans propriété : colonne cachée `tenant_id`, remplie à l'insertion (`TenantPartout`). `.SansTenant()` : table globale, hors RLS. |
| RLS | Le job de migration pose une security policy sur toute table à `tenant_id` : aucune table oubliée. L'utilisateur `{service}_app` n'a aucun rôle fixe (`deploy/sqlserver/utilisateurs.sql`). |
| Ajout seul | `.AjoutSeul()` (entité ou collection possédée) : `REVOKE UPDATE, DELETE, TRUNCATE` au rôle applicatif après chaque migration. |
| Concurrence | `version_ligne` (`rowversion`, propriété cachée) sur chaque racine d'agrégat, exposée en ETag. Pas de colonne `Version` dans le domaine. |
| Transactions | Une commande s'exécute dans une transaction (`ITransactionCommande`) : compteurs sous verrou de ligne et enregistrement validés ensemble, donc numérotation sans trou. |
| Lectures | SQL Dapper sur la connexion du DbContext (`LectureSql`) : la RLS s'applique ; chaque requête filtre aussi `tenant_id` explicitement. `datetimeoffset` relu en `DateTimeOffset`, `date` et `time` en `DateOnly` et `TimeOnly` (handlers Dapper de `LectureSql`). Pagination `OFFSET … FETCH NEXT`. |
| Migrations | Une migration `Initial` par service, appliquée par `{slug}-migration` (`--migrer`), jamais au démarrage du service. `MigrerAsync` : migration, droits sur les schémas, RLS, ajout seul, puis `SqlApresMigration` du service. |

## Messagerie

- Outbox (`type`, `payload` nvarchar(max), `attempts`) et inbox (`event_id` PK) dans chaque base, hors RLS.
- Échec d'un traitement : topic `{topic}.retry` (en-têtes `retry-attempt`, `retry-not-before`, délai de base 2 s), puis `{topic}.dlq`. Commit de l'offset après traitement.
- `PublishesAll(XxxEvenements.Tous).SubscribeAll(typeof(XxxAbonnements), assembly)` : chaque descripteur d'abonnement est relié au handler dont le type de données porte son nom.
- Tenant d'un événement : celui de la requête, ou explicite (`Publish(..., tenantId)`). Identité et Plateforme, services globaux, publient au nom de l'école concernée ; comptes, sessions et OTP au nom de la plateforme (`TenantEvenement.Plateforme` = Guid vide).
- Rétention alignée au démarrage, y compris sur les topics existants : 400 jours pour les événements et leurs `.dlq`, 7 jours pour les `.retry` (`Messaging:RetentionEvenements`, `Messaging:RetentionNouvellesTentatives`). `identite.otp.v1` : 1 heure (`AvecRetention`, déclarée par Identité et Communication). Sans droit sur le cluster, un avertissement est journalisé et le service démarre.
- Relecture (`RelecteurEvenements`) : lit les topics abonnés depuis le début jusqu'à leur fin au moment de l'appel, sans valider de position, et fait traiter les messages retenus par l'inbox. `IPauseConsommation` suspend la consommation en direct sans perdre la position.
- Action après le commit : un service peut s'abonner à son propre événement (Scolarité `EleveLibere` et `DossierTransfere`, Administratif `DocumentDelivre`, Évaluation `BulletinPublie`) ; l'effet (PDF, étape de transfert dans l'autre école) n'a lieu que si la transaction d'origine est validée.
- Catalogue des événements et de leurs consommateurs : `docs/architecture/evenements.md`.

## Par service

| Service | Points notables |
|---|---|
| Identité | Hors RLS. Attribution en vigueur unique (index filtré ; SQL Server y tient les NULL pour égaux). Tables OpenIddict en snake_case. Hachage PBKDF2-SHA256 (600 000 itérations), empreinte HMAC des OTP et jetons (clé `Identite:CleEmpreinte`). |
| Plateforme | Hors RLS. Numéros de facture : `sequences_factures` (MERGE). Effectif facturé rapproché chaque mois de l'instantané de Scolarité : ajoute les manquants, retire les transférés, ne retire jamais un élève absent de l'instantané (inscrit après lui) ; élèves retirés par transfert gardés (`retires`) pour ne pas les recompter. `acces_assistance` en ajout seul : seule la colonne `statut` reste modifiable, d'Accordé à Révoqué (droit par colonne + trigger). |
| Scolarité | Schéma `ecole` (RLS) et `global` (identités, écoles fréquentées, empreintes, transferts, annuaire des écoles). `global.journal_transferts` alimenté par trigger, en ajout seul. Matricule : unique (tenant, matricule), séquence par école et par année. Une inscription non annulée par élève et par année. Une demande de transfert n'est visible que des écoles d'origine et d'accueil. |
| Communication | Annuaire des contacts : comptes (Identité, toutes écoles), élèves et tuteurs (Scolarité, par école), direction de l'école (rôles fondateur et directeur reçus d'Identité, `annuaire_direction`) pour les alertes de la plateforme. Un parent sans compte est joint par téléphone, l'identifiant du tuteur servant de destinataire. Quota SMS : inclus du mois, restant, achetés (Plateforme reste la source des crédits achetés). |
| Finance | `recus` en ajout seul sauf l'annulation (une fois) ; `ecritures` et `lignes_ecriture` en ajout seul. `series_recus` par poste et par année. Unique (opérateur, référence) pour l'idempotence Mobile Money. Vérification publique d'un reçu : lecture élargie quand `SESSION_CONTEXT(N'verification_recu')` = jeton, le temps de la lecture. Contexte de facturation projeté depuis Scolarité (niveau, tranches, fratrie). |
| RH | Montants salariaux (salaire, taux horaire, bulletins, primes, retenues, avances) chiffrés en AES-256-GCM, colonnes `text`. Clé `Rh:CleChiffrementMontants` (base64, 32 octets) ; en développement, dérivée de `Auth:DevSigningKey`. |
| Évaluation | `notes_historique` en ajout seul (une ligne par correction). Copies locales : classes, élèves par classe, affectations (par école) et départs de transfert (toutes écoles). Dossier de transfert : policy `dossier_transfert` ouverte par `app.dossier_ecole` / `app.dossier_eleve`, bulletins publiés de cet élève seulement. |
| Vie scolaire | Index (tenant, date) sur séances et absences ; présences uniques par (séance, élève) ; absence unique par (séance, élève). ETag de l'emploi du temps = `version_ligne`. |
| Reporting | Une table par projection, clé (tenant_id, clé), `version_ligne` contre les mises à jour concurrentes (l'événement perdant est rejoué). Vue du fondateur : lecture élargie aux écoles listées dans `SESSION_CONTEXT(N'tenant_ids')`, après vérification que l'école est du groupe (`ecoles_groupes`, projeté depuis Identité). Reconstruction (`POST /reconstructions`, administrateur plateforme) : consommation en direct suspendue, projections et inbox de l'école effacées (filtre `tenant_id` explicite en plus de la RLS), relecture de Kafka filtrée sur l'école. |
| Administratif | Contenu figé en JSON (`nvarchar(max)`) + empreinte. Numérotation `sequences_documents` par école, type et année. Vérification publique : lecture élargie par `SESSION_CONTEXT(N'verification_document')`. Éléments d'archive uniques par (dossier, nature, référence). Lien du QR : `Administratif:UrlPublique` (passé par l'AppHost). |

## Adaptateurs (BuildingBlocks.Adapters, lot 2)

| Sujet | Mise en œuvre |
|---|---|
| Stockage | `AddStockageObjets(config, bucket)` : MinIO par l'API S3, un bucket par service (créé au premier usage). Les chemins commencent par `{dossier}/{ecole}/` : dans une requête d'école, écrire hors de son école est refusé et lire le fichier d'une autre école rend « introuvable ». Administratif : bucket en verrouillage d'objet, mode conformité, 10 ans par défaut (`Stockage:VerrouillageAnnees`). Image de développement : `pgsty/silo`, fork maintenu de MinIO. |
| PDF | `AddGenerateurPdf(config, gabarits)` : un `IGabaritPdf` par document (`administratif/document`, `evaluation/bulletin`, `plateforme/facture-saas`, `reporting/export`, `rh/bulletin-de-paie`), rangé dans `Infrastructure/Adapters/Pdf` du service. Le modèle de l'Application arrive en JSON. Rendu hors du fil de la requête. |
| Excel | ClosedXML : lecteur d'import (Scolarité, première feuille, ligne 1 = en-têtes, 5 000 lignes au plus) et générateur d'export (Reporting). |
| Redis | `AddRedisEcole` (`ConnectionStrings:redis`) : limiteur à fenêtre fixe partagé entre instances (script Lua) et fond de panier SignalR. |
| Tâches | `AddEcoleTaches<TDbContext>` : Quartz en cluster sur la base du service (tables `qrtz_`, créées par `--migrer`, seulement validées au démarrage), heure du Bénin. `ParEcole` envoie la commande une fois par école active, dans le contexte de cette école ; `Systeme` s'exécute une fois. Une école en échec n'arrête pas les autres. `Taches:Actives=false` coupe l'ordonnanceur (tests). |
| Écoles actives | Table `ecoles_actives` (hors RLS) alimentée par déclencheur à chaque écriture d'outbox ou d'inbox d'une école : liste des écoles pour les tâches, sans ouvrir la RLS. |
| Hors ligne | Table `commandes_hors_ligne` (RLS) : journal d'idempotence des commandes rejouées par l'application mobile. |

## Tâches planifiées

| Service | Tâche | Quand (heure du Bénin) | Portée |
|---|---|---|---|
| Identité | Purge des demandes d'OTP (expirées depuis 1 jour) et des sessions (expirées depuis 30 jours) | toutes les heures, à :05 | globale |
| Identité | Réécriture de l'ensemble Redis des écoles suspendues (lu par la gateway) | toutes les 5 min | globale |
| Plateforme | Émission des factures SaaS, factures en retard, fin des essais (école suspendue) | chaque jour, 6 h, 6 h 15, 6 h 30 | globale |
| Scolarité | Constat de l'effectif de l'année (`EffectifConstate`, rapprochement de la facture SaaS) | le 1er du mois, 2 h | par école |
| Vie scolaire | Génération des séances de la semaine suivante (la publication de l'emploi du temps planifie déjà la semaine en cours) | dimanche 20 h | par école |
| Finance | Rapprochement Mobile Money de la veille ; expiration des paiements non confirmés depuis 2 jours ; échéances en retard | chaque jour, 1 h 30, 2 h 30, 5 h | par école |
| RH | Clôture des feuilles d'heures du mois écoulé (brouillon → soumise) | le 1er du mois, 1 h | par école |
| Communication | Renouvellement du quota SMS inclus ; purge des notifications traitées de plus d'un an | chaque jour, 0 h 10 ; chaque nuit, 3 h | par école |

Hors Quartz, deux travailleurs en continu (`BackgroundService`, coupés par `Taches:Actives=false`) :
- Communication, file d'envoi `envois_a_faire` : réservation `FOR UPDATE SKIP LOCKED` (OTP d'abord), remise HORS transaction avec une clé d'idempotence par notification, 8 essais à délai croissant.
- Reporting, reconstructions des projections (table `reconstructions`) : une à la fois, bail de 5 min renouvelé pendant la relecture.

Commandes ajoutées pour ces tâches : `DetecterFacturesSaasEnRetard`, `SuspendreEssaisExpires`, `ExpirerPaiementsMobileMoney`, `CloturerFeuillesDHeures`, `PurgerNotifications`, `RenouvelerQuotaSms`, `ConstaterEffectif` (toutes `Systeme = true`).

## Fournisseurs externes

Chaque fournisseur est un adaptateur derrière le port du service, choisi par configuration, avec un simulateur pour le développement (l'AppHost les active).

| Port | Adaptateurs | Configuration |
|---|---|---|
| SMS (Communication) | Simulateur ; passerelle HTTP générique (POST JSON, clé en Bearer) | `Communication:Fournisseurs:Sms` = `Simulateur` ou `Http` ; `Communication:Sms:Url`, `CleApi`, `Expediteur` |
| WhatsApp | Simulateur ; WhatsApp Business Cloud API (message texte) | `Communication:Fournisseurs:WhatsApp` = `CloudApi` ; `Communication:WhatsApp:PhoneNumberId`, `Jeton`, `Version` |
| Push | Simulateur ; Firebase Cloud Messaging, sujet `utilisateur-{id}` | `Communication:Fournisseurs:Push` = `Fcm` ; `Communication:Push:CredentialsJson` |
| E-mail | Simulateur ; SMTP (MailKit) : Mailpit en local, Postal ou Postfix en production | `Communication:Fournisseurs:Email` = `Smtp` ; `Communication:Email:Hote`, `Port`, `Utilisateur`, `MotDePasse`, `Expediteur`, `Securite` (`Auto` par défaut, `StartTls` pour exiger le chiffrement, `Tls` pour le port 465, `Aucune` pour un relais local) |
| Mobile Money (Finance) | Simulateur (confirmation 3 s plus tard, numéro finissant par 99 = refus) ; FedaPay (transaction, jeton, envoi direct au téléphone ; webhook `/webhooks/fedapay` signé `t=…,s=…`, 5 min de tolérance ; relevé par la liste des transactions) ; agrégateur HTTP générique | `MobileMoney:Mode` = `Simulateur`, `FedaPay` ou `Agregateur` (défaut) ; `MobileMoney:FedaPay:Environnement` (`sandbox`, `live`), `CleSecrete`, `SecretWebhook`, `UrlRetour`, `Modes:{Mtn,Moov,Celtiis}` (défauts `mtn_open`, `moov`, `celtiis_bj`, à confirmer en sandbox) ; `MobileMoney:Agregateur:Url`, `CleApi`, `UrlNotification` |
| Confirmation OTP (Scolarité) | Appel à Identité `POST /auth/otp/confirmation` avec le jeton de l'utilisateur relayé | `Services:Identite` (défaut : découverte de service `https+http://identite`) |
| Destinataires de message (Communication) | Appel à Identité `GET /utilisateurs/interlocuteurs` avec le jeton relayé : un parent écrit au personnel, le personnel au personnel et aux parents de l'école | `Services:Identite` (même défaut) |

Un canal sans fournisseur configuré échoue proprement : la notification passe au canal suivant. Débit par fournisseur partagé entre instances (Redis, `Communication:{Canal}:ParSeconde`, 10 par défaut) : au-delà, attente jusqu'à 5 s puis échec du canal. Les erreurs des fournisseurs sont rendues, jamais levées.

## Temps réel et limites

- Hub SignalR `/api/communication/v1/hubs/notifications` (fond de panier Redis), jeton en `access_token` pour le WebSocket, route publique de la gateway (le service vérifie le jeton). Signal `message` aux autres participants d'une conversation ; le client recharge par l'API, aucun contenu ne passe par le hub.
- Identité : OTP limités par Redis, en plus de la règle du domaine (3 demandes par numéro en 15 min) : 10 demandes par IP et 5 par numéro en 15 min, 20 vérifications par IP. Réponse 429 `otp.trop-de-demandes`. IP lue dans `X-Forwarded-For` posé par la gateway.

## Contrats enrichis (ajouts compatibles)

Un champ ajouté est nullable avec une valeur par défaut ; le consommateur tolère son absence (anciens messages relus).

- `rh.personnel.v1` `PersonnelSorti` : `UtilisateurId` (retrait des rôles dans Identité).
- `plateforme.abonnement.v1` `AbonnementRenouvele` : `QuotaSmsMensuel`.
- `communication.notification.v1` `NotificationEnvoyee` : `SegmentsAchetes` (seule part débitée par Plateforme).
- `vie-scolaire.seance.v1` `RetardSignale` : `Date`.
- `vie-scolaire.absence.v1` `AbsenceJustifiee` : `ClasseId`, `Date` (taux d'absentéisme de Reporting).
- Nouveau : `scolarite.inscription.v1` `EffectifConstate` (élèves facturables et partis par transfert, mensuel).
- `identite.utilisateur.v1` `UtilisateurCree` : `Telephone`, `Email` (facultatifs) pour l'annuaire de Communication.
- `scolarite.eleve.v1` `EleveCree` et `EtatCivilCorrige` : `Nom`, `Prenoms`.
- `scolarite.annee-scolaire.v1` `AnneeScolaireOuverte` : `DebutsPeriodes` (facultatif) pour les tranches de Finance.

## Secrets et configuration

Aucun secret dans le dépôt : user-secrets en développement, secrets chiffrés du cluster ailleurs.

| Clé | Service | Usage |
|---|---|---|
| `Auth:DevSigningKey` | tous | Développement : jetons signés, et à défaut empreintes (Identité) et clé des montants (RH). |
| `Identite:CleEmpreinte` | Identité | HMAC des OTP et jetons de rafraîchissement. |
| `Identite:Signature:Cle` | Identité | Clé RSA privée PKCS#8 (DER, base64) qui signe les jetons ; le kid publié (JWKS) en découle et ne change pas au redémarrage. Sans elle (développement, tests) : clé éphémère. |
| `Identite:Signature:ClePrecedente` | Identité | Rotation : l'ancienne clé, encore publiée le temps que ses jetons expirent, puis retirée. |
| `Rh:CleChiffrementMontants` | RH | Clé AES-256 (base64). La perdre rend les montants illisibles : à sauvegarder avec les secrets du cluster. |
| `Administratif:UrlPublique` | Administratif | Adresse publique de la passerelle pour le QR. |
| `Webhooks:MobileMoney:{operateur}:Secret` | Finance | HMAC des webhooks. |
| `Stockage:CleAcces`, `Stockage:CleSecrete` | services à fichiers | Accès MinIO (développement : mot de passe généré par l'AppHost). |
| `MobileMoney:Agregateur:CleApi` | Finance | Clé de l'agrégateur Mobile Money. |
| `MobileMoney:FedaPay:CleSecrete` / `SecretWebhook` | Finance | Clé secrète de l'API FedaPay ; secret du webhook (signature X-FEDAPAY-SIGNATURE). |
| `Communication:Sms:CleApi`, `Communication:WhatsApp:Jeton`, `Communication:Push:CredentialsJson`, `Communication:Email:MotDePasse` | Communication | Fournisseurs de messages. |
| `QuestPdf:Licence` | services à PDF | `Community` par défaut : à revoir selon le chiffre d'affaires (licence payante au-delà du seuil QuestPDF). |

## Tests

`<Service>.Tests/Infrastructure/PersistanceTests.cs` (Testcontainers, SQL Server 2022) : allers-retours des agrégats, contraintes d'unicité, compteurs, lectures SQL, projections et contrôles d'ajout seul par trigger. `BuildingBlocks.IntegrationTests` couvre la RLS avec un utilisateur applicatif, la rowversion et la DLQ. Les conteneurs de test se connectent en `sa` : la RLS et les DENY n'y sont pas vérifiés service par service.

Les doublures d'API (`ApiDeTest`) enregistrent des lecteurs vides : les lectures SQL ne sont testées que sur SQL Server.

Lot 2 : `BuildingBlocks.IntegrationTests/AdaptateursTests` (SQL Server, Redis, Silo réels) couvre le limiteur, le stockage et son cloisonnement, le verrouillage d'objet, une tâche par école et le déclenchement Quartz en cluster. `<Service>.Tests/Infrastructure/AdaptateursTests` rend chaque gabarit PDF et les classeurs Excel. Les tests d'API remplacent Redis par un limiteur en mémoire et coupent Quartz.

## Hypothèses

- Finance : date limite d'une tranche = début de période + 14 jours ; enfant du personnel et boursier = non, faute de source ; aucun frais facultatif choisi à l'inscription.
- Vie scolaire : l'emploi du temps lu est le plus récent de la classe (brouillon compris), pour l'édition avec ETag.
- Communication : un compte utilisateur est réputé avoir l'application (canal push possible).
- Scolarité : schéma `global` lu par le même rôle applicatif que `ecole` ; l'isolation tient aux dépôts de mobilité.
- Budget (Finance) : plafonds et consommation en JSON, montants supposés en XOF.

## Écarts au cahier

- Plateforme : `mouvements_sms` scindé en `achats_sms` et `debits_sms` (deux entités du domaine) ; `acces_assistance` garde une mise à jour (la révocation), encadrée par trigger.
- Finance : la révocation d'un reçu (annulation) reste une mise à jour encadrée, comme ci-dessus.
- Scolarité : pas de table `imports` (rapport et fichier rangés dans le stockage, `imports/{ecole}/{import}/`).
- Stockage : pas d'URL présignées. Les fichiers passent par les endpoints de téléchargement des services, qui appliquent les droits ; à ajouter au port si des fichiers lourds doivent être servis directement.
- Communication : pas de file d'envoi à priorités dédiée. Le consommateur Kafka joue le rôle de travailleur ; le débit est limité par fournisseur. Les échecs sont repris pendant l'envoi par le repli sur un autre canal ; la tâche périodique ne reprend que les envois interrompus.
- Redis : pas de cache des paramètres d'école ni des droits dérivés pour l'instant (les jetons portent les rôles) ; Redis sert au débit et à SignalR.
- Images MinIO officielles retirées des registres publics : développement et tests sur `pgsty/silo` (même API S3).

## Questions ouvertes

1. Rôle SQL dédié au schéma `global` de Scolarité : faut-il une connexion séparée pour la mobilité ?
2. Purge des archives (Administratif) en fin de conservation : rôle et job dédiés, la table restant sans DELETE pour l'application ?
3. Source des statuts « enfant du personnel » et « boursier » pour les réductions (RH ? saisie à l'inscription ?).
4. Journalisation des accès aux montants salariaux (RH) : prévue au lot 2 avec la rotation de clé.
5. Modèle `templates/ecole-service` : à réaligner sur ces conventions (configurations, `MigrerSiDemandeAsync`, tests d'infrastructure).
6. Clés de signature OpenIddict éphémères en dehors du développement : certificat à fournir.
7. Fournisseur SMS local (contrat de l'adaptateur HTTP générique à aligner sur son API) et agrégateur Mobile Money retenu (FedaPay, KKiaPay, CinetPay ou autre) : format des demandes, du relevé et de la signature des webhooks.
8. WhatsApp : modèles de messages à faire approuver par Meta pour les envois hors fenêtre de 24 h.
9. Push : l'application s'abonne-t-elle au sujet `utilisateur-{id}`, ou faut-il stocker les jetons d'appareil (Identité) ?
10. Rappel des absences non justifiées (Vie scolaire) : délai et destinataires à définir ; tâche non créée.
11. Licence QuestPDF au regard du chiffre d'affaires de l'éditeur.
12. Durée de conservation des notifications (un an supposé) et des documents verrouillés (10 ans supposés).

## E-mails en production (Postal ou Postfix)

- Postal (recommandé : interface, suivi des envois, clés DKIM) : créer une organisation, un serveur de messagerie et un identifiant SMTP (Credentials > SMTP). Renseigner `EMAIL_HOTE`, `EMAIL_PORT` (25 ou 587), `EMAIL_UTILISATEUR` (nom de l'identifiant), `EMAIL_MOT_DE_PASSE` (sa clé), `EMAIL_EXPEDITEUR` (adresse du domaine vérifié) et `EMAIL_SECURITE=StartTls`.
- Postfix : un relais SMTP authentifié sur le même modèle ; sur le même hôte, `EMAIL_SECURITE=Aucune` est admis.
- DNS du domaine expéditeur, sans quoi les messages finissent en spam : SPF (inclure le serveur), DKIM (clé fournie par Postal ou opendkim), DMARC, et un reverse DNS (PTR) sur l'IP du serveur. Beaucoup d'hébergeurs bloquent le port 25 sortant par défaut : demander son ouverture.
- Les SMS (codes de connexion des familles) restent sur la passerelle SMS générique (`Communication:Sms`) tant qu'aucun fournisseur SMS n'est choisi.

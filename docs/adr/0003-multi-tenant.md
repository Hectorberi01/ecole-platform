# 0003 — Multi-tenant : une école = un tenant

Statut : accepté (mis à jour en décembre 2026 : rôles par service, RLS posée par MigrerAsync)

## Décision

- Résolution : claim JWT `tenant_id` en priorité. La gateway résout aussi le sous-domaine `{ecole}.domaine.tld` (et l'en-tête `X-Tenant-Id` en développement), refuse un jeton d'une autre école (403), supprime l'en-tête envoyé par le client et transmet le sien aux services.
- Les services acceptent `X-Tenant-Id` car ils ne sont joignables que par la gateway (NetworkPolicy du chart Helm). Claim et en-tête contradictoires : 403.
- `ITenantContext` est injecté partout ; toute entité multi-tenant implémente `ITenantOwned`.
- Défense en profondeur, trois niveaux :
  1. Filtre global EF Core sur `TenantId` (sans tenant : aucune ligne).
  2. `TenantGuardInterceptor` : écriture refusée pour une entité d'un autre tenant.
  3. Row-Level Security PostgreSQL : policy `tenant_isolation` sur `tenant_id`, `FORCE ROW LEVEL SECURITY`, variable `app.tenant_id` positionnée à chaque ouverture de connexion (`TenantConnectionInterceptor`). Posée par `MigrerAsync` sur TOUTES les tables à `tenant_id` du modèle (idempotent : aucune table oubliée par une migration), après `MigrateAsync`. Une table sans école se déclare avec `SansTenant()`.
- Une base par service et deux rôles par base (`deploy/postgres/roles.sql`) :
  - `{service}_proprietaire` : propriétaire du schéma, utilisé par le job de migration (`--migrer`, hook Helm pre-install/pre-upgrade) ;
  - `{service}_app` : rôle du service, `NOBYPASSRLS`, non superutilisateur, SELECT/INSERT/UPDATE/DELETE seulement (UPDATE et DELETE retirés sur les tables en ajout seul).
  Les mots de passe viennent des secrets du cluster, jamais du dépôt.
- Tables techniques (`outbox`, `inbox`, `ecoles_actives`, files de travail) hors RLS : les travailleurs agissent pour toutes les écoles, puis se placent dans le contexte de chaque école.
- Une suppression de masse écrite à la main filtre aussi explicitement sur `tenant_id` : la RLS ne protège pas un superutilisateur.

## Conséquences

- Les tests couvrent les trois niveaux (briques : filtre EF, garde d'écriture, RLS avec un rôle applicatif ; e2e : une école ne voit pas le compte d'une autre).
- En développement avec Aspire et dans les tests Testcontainers, l'utilisateur PostgreSQL est superutilisateur : seuls les niveaux 1 et 2 s'appliquent.
- `ecole_enable_tenant_rls()` (scripts `deploy/postgres/init`) reste disponible pour l'environnement Docker Compose, mais n'est plus nécessaire : `MigrerAsync` pose la RLS.

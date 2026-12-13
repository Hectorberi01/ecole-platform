# 0003 — Multi-tenant : une école = un tenant

Statut : accepté (mis à jour en décembre 2026 : utilisateurs par service, RLS posée par MigrerAsync, passage à SQL Server)

## Décision

- Résolution : claim JWT `tenant_id` en priorité. La gateway résout aussi le sous-domaine `{ecole}.domaine.tld` (et l'en-tête `X-Tenant-Id` en développement), refuse un jeton d'une autre école (403), supprime l'en-tête envoyé par le client et transmet le sien aux services.
- Les services acceptent `X-Tenant-Id` car ils ne sont joignables que par la gateway (NetworkPolicy du chart Helm). Claim et en-tête contradictoires : 403.
- `ITenantContext` est injecté partout ; toute entité multi-tenant implémente `ITenantOwned`.
- Défense en profondeur, trois niveaux :
  1. Filtre global EF Core sur `TenantId` (sans tenant : aucune ligne).
  2. `TenantGuardInterceptor` : écriture refusée pour une entité d'un autre tenant.
  3. Row-Level Security SQL Server : une security policy `securite.isolation_{schema}_{table}` par table (prédicat FILTER + prédicats BLOCK en insertion, modification et suppression) sur la fonction `securite.predicat_ecole`, qui compare `tenant_id` à `SESSION_CONTEXT(N'tenant_id')`, positionné à chaque ouverture de connexion (`TenantConnectionInterceptor`). Une lecture élargie (vérification publique, vue du fondateur) passe par une clé de `SESSION_CONTEXT` posée le temps de la lecture (`LectureSql.AvecContexteAsync`) et une fonction `securite.lecture_{schema}_{table}`, SQL Server n'acceptant qu'un prédicat FILTER par table. Posée par `MigrerAsync` sur TOUTES les tables à `tenant_id` du modèle (idempotent : aucune table oubliée par une migration), après `MigrateAsync`. Une table sans école se déclare avec `SansTenant()`.
- Une base par service et deux utilisateurs par base (`deploy/sqlserver/utilisateurs.sql`) :
  - `{service}_proprietaire` : `db_owner`, utilisé par le job de migration (`--migrer`, hook Helm pre-install/pre-upgrade) ;
  - `{service}_app` : utilisateur du service, sans rôle fixe ; la migration lui accorde SELECT/INSERT/UPDATE/DELETE/EXECUTE sur les schémas et lui refuse (DENY) UPDATE et DELETE sur les tables en ajout seul.
  Les mots de passe viennent des secrets du cluster, jamais du dépôt.
- Tables techniques (`outbox`, `inbox`, `ecoles_actives`, files de travail) hors RLS : les travailleurs agissent pour toutes les écoles, puis se placent dans le contexte de chaque école.
- Une suppression de masse écrite à la main filtre aussi explicitement sur `tenant_id` : la RLS ne filtre pas un sysadmin.

## Conséquences

- Les tests couvrent les trois niveaux (briques : filtre EF, garde d'écriture, RLS avec un rôle applicatif ; e2e : une école ne voit pas le compte d'une autre).
- En développement avec Aspire et dans les tests Testcontainers, les services se connectent en `sa` : le prédicat laisse passer un sysadmin (`IS_SRVROLEMEMBER('sysadmin')`), seuls les niveaux 1 et 2 s'appliquent.
- Un `db_owner` est filtré par la RLS mais peut modifier les policies : seul le job de migration utilise ce compte.

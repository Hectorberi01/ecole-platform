#!/usr/bin/env bash
# Installe ecole_enable_tenant_rls() dans chaque base. app.tenant_id est positionnée à chaque connexion par les services.
set -euo pipefail
for db in identite plateforme scolarite evaluation vie_scolaire finance rh communication reporting administratif; do
  psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "${db}_db" -f /docker-entrypoint-initdb.d/rls-function.psql
done

#!/usr/bin/env bash
# Crée le rôle applicatif (NON superutilisateur : la RLS s'applique) et une base par service.
set -euo pipefail
: "${ECOLE_APP_PASSWORD:?ECOLE_APP_PASSWORD est obligatoire}"

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname postgres -v pwd="$ECOLE_APP_PASSWORD" <<'SQL'
CREATE ROLE ecole_app LOGIN PASSWORD :'pwd';
SQL

for db in identite plateforme scolarite evaluation vie_scolaire finance rh communication reporting administratif; do
  psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname postgres -c "CREATE DATABASE ${db}_db OWNER ecole_app"
done

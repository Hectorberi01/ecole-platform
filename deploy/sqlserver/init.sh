#!/usr/bin/env bash
# Crée une base et ses deux utilisateurs par service (docker compose de dev et de prod locale).
# ECOLE_PROPRIETAIRE_PASSWORD absent : les propriétaires prennent ECOLE_APP_PASSWORD (dev).
set -euo pipefail
: "${MSSQL_SA_PASSWORD:?MSSQL_SA_PASSWORD est obligatoire}"
: "${ECOLE_APP_PASSWORD:?ECOLE_APP_PASSWORD est obligatoire}"

sqlcmd=/opt/mssql-tools18/bin/sqlcmd
until "$sqlcmd" -S sqlserver -U sa -P "$MSSQL_SA_PASSWORD" -C -Q "SELECT 1" >/dev/null 2>&1; do sleep 2; done

for service in identite plateforme scolarite evaluation vie_scolaire finance rh communication reporting administratif; do
  "$sqlcmd" -S sqlserver -U sa -P "$MSSQL_SA_PASSWORD" -C -b \
    -v service="$service" mdp_proprietaire="${ECOLE_PROPRIETAIRE_PASSWORD:-$ECOLE_APP_PASSWORD}" mdp_app="$ECOLE_APP_PASSWORD" \
    -i /init/utilisateurs.sql
done

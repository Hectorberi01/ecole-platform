#!/usr/bin/env bash
# Inscrit les élèves de démo via la gateway (Aspire ou docker-compose + services lancés).
# Usage : ./deploy/demo/seed.sh [http://localhost:5080]
set -euo pipefail
G="${1:-http://localhost:5080}"
DIR="$(cd "$(dirname "$0")" && pwd)"
TENANT=$(python3 -c "import json;print(json.load(open('$DIR/les-etoiles.json'))['ecole']['tenantId'])")

TOKEN=$(curl -sf -X POST "$G/api/identite/v1/dev/jeton" -H 'Content-Type: application/json' \
  -d "{\"utilisateurId\":\"dev-seed\",\"nom\":\"Secrétariat\",\"tenantId\":\"$TENANT\",\"role\":\"secretaire\"}" \
  | python3 -c 'import sys,json;print(json.load(sys.stdin)["accessToken"])')

python3 -c "import json;[print(json.dumps(e)) for e in json.load(open('$DIR/les-etoiles.json'))['eleves']]" | while read -r eleve; do
  curl -sf -X POST "$G/api/scolarite/v1/eleves" -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' -d "$eleve"
  echo
done

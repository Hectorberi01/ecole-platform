#!/usr/bin/env bash
# Génère un fichier d'environnement de production avec des secrets aléatoires (rien n'est affiché).
#   deploy/generer-secrets.sh deploy/.env.prod
# Refuse d'écraser un fichier existant. Reste à compléter à la main : ADMIN_EMAIL, DOMAINE, ACME_EMAIL, FedaPay, SMTP.
set -euo pipefail

cible="${1:?Usage : deploy/generer-secrets.sh <fichier>}"
if [ -e "$cible" ]; then
  echo "$cible existe déjà : rien n'est écrit." >&2
  exit 1
fi
command -v openssl >/dev/null || { echo "openssl est requis." >&2; exit 1; }

# Mot de passe SQL Server : majuscule, minuscule, chiffre et symbole garantis, sans apostrophe.
mot_de_passe() { printf '%sAa1-' "$(openssl rand -base64 30 | tr -d '/+=\n' | cut -c1-28)"; }
cle_base64() { openssl rand -base64 "$1" | tr -d '\n'; }

umask 077
cat > "$cible" <<FIN
MSSQL_SA_PASSWORD=$(mot_de_passe)
ECOLE_PROPRIETAIRE_PASSWORD=$(mot_de_passe)
ECOLE_APP_PASSWORD=$(mot_de_passe)
MINIO_ROOT_PASSWORD=$(mot_de_passe)

IDENTITE_CLE_EMPREINTE=$(cle_base64 48)
ADMIN_EMAIL=
ADMIN_MOT_DE_PASSE=$(mot_de_passe)
IDENTITE_CLE_SIGNATURE=$(openssl genpkey -algorithm RSA -pkeyopt rsa_keygen_bits:2048 -outform DER 2>/dev/null | openssl base64 -A)
IDENTITE_CLE_SIGNATURE_PRECEDENTE=

COMPTES_MOT_DE_PASSE=$(mot_de_passe)
RH_CLE_CHIFFREMENT_MONTANTS=$(cle_base64 32)

GATEWAY_PORT=8080
DASHBOARD_PORT=18888
MAILPIT_PORT=18025
MINIO_CONSOLE_PORT=19001

MOBILE_MONEY_MODE=Simulateur
FEDAPAY_ENVIRONNEMENT=sandbox
FEDAPAY_CLE_SECRETE=
FEDAPAY_SECRET_WEBHOOK=

EMAIL_HOTE=mailpit
EMAIL_PORT=1025
EMAIL_UTILISATEUR=
EMAIL_MOT_DE_PASSE=
EMAIL_EXPEDITEUR=ne-pas-repondre@ecole.local
EMAIL_SECURITE=Auto

DOMAINE=localhost
ACME_EMAIL=
CERT_RESOLVER=
HTTP_PORT=80
HTTPS_PORT=443
FIN
echo "Secrets écrits dans $cible (droits 600). À compléter : ADMIN_EMAIL, DOMAINE, ACME_EMAIL, CERT_RESOLVER, FedaPay et SMTP."

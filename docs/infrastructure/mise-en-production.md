# Mise en production

Liste de contrôle pour passer de la prod locale à un serveur. Rien ici n'est automatique : chaque étape se fait une fois, puis à chaque rotation.

## 1. Secrets

- Générer le fichier d'environnement du serveur, JAMAIS versionné ni copié dans un ticket : `deploy/generer-secrets.sh deploy/.env.prod` (droits 600, rien n'est affiché).
- Le compléter : `ADMIN_EMAIL`, `DOMAINE`, `ACME_EMAIL`, `CERT_RESOLVER=letsencrypt`, clés FedaPay, identifiants SMTP.
- Garder une copie chiffrée hors du serveur (coffre de mots de passe). Perdre `RH_CLE_CHIFFREMENT_MONTANTS` rend les salaires illisibles ; perdre `IDENTITE_CLE_SIGNATURE` déconnecte tout le monde.

| Secret | Rôle | Rotation |
|---|---|---|
| `MSSQL_SA_PASSWORD`, `ECOLE_PROPRIETAIRE_PASSWORD`, `ECOLE_APP_PASSWORD` | SQL Server (administrateur, migrations, services soumis à la RLS) | Changer le mot de passe SQL puis le fichier, redémarrer les services |
| `MINIO_ROOT_PASSWORD` | Stockage des fichiers | Idem |
| `IDENTITE_CLE_EMPREINTE` | HMAC des codes OTP et jetons de rafraîchissement | La changer invalide les codes en cours et les sessions |
| `IDENTITE_CLE_SIGNATURE` (+ `_PRECEDENTE`) | Signature des jetons (JWKS stable) | Nouvelle clé dans `IDENTITE_CLE_SIGNATURE`, l'ancienne dans `_PRECEDENTE` le temps que ses jetons expirent, puis la retirer |
| `RH_CLE_CHIFFREMENT_MONTANTS` | Chiffrement des montants salariaux | Pas de rotation sans re-chiffrement des données |
| `ADMIN_MOT_DE_PASSE`, `COMPTES_MOT_DE_PASSE` | Premier administrateur, comptes créés par l'amorçage | À changer à la première connexion |
| `FEDAPAY_CLE_SECRETE`, `FEDAPAY_SECRET_WEBHOOK` | Mobile Money | Régénérer dans le tableau de bord FedaPay |
| `EMAIL_MOT_DE_PASSE` | SMTP (Postal, Postfix) | Nouvel identifiant SMTP dans Postal |

## 2. HTTPS

- DNS : un enregistrement A (et AAAA) du `DOMAINE` de l'API vers le serveur ; ports 80 et 443 ouverts.
- Lancer la stack avec Traefik : `docker compose -f deploy/docker-compose.prod.yml -f deploy/docker-compose.https.yml --env-file deploy/.env.prod up -d --build`.
- Traefik obtient le certificat Let's Encrypt (défi TLS), redirige le HTTP vers le HTTPS et ajoute HSTS. La gateway n'est plus exposée et lit l'IP du client dans `X-Forwarded-For` (`Gateway:DerriereProxy`).
- Ne pas publier le tableau de bord OpenTelemetry, Mailpit ni la console MinIO sur Internet : retirer leurs ports, ou les garder derrière un tunnel SSH.
- Vérifié en local : `HTTPS_PORT=8443`, certificat auto-signé de Traefik, ping et connexion en HTTPS, redirection du HTTP, HSTS, CORS.

## 3. CORS

- Application de bureau packagée : origine `ecole://app`, déjà autorisée par `docker-compose.https.yml`.
- Client web éventuel : ajouter son origine exacte (`Gateway__OriginesAutorisees__N`). Jamais de joker.

## 4. Mobile Money (FedaPay)

- Compte FedaPay, d'abord en `sandbox` : clé secrète (Développeurs > API), webhook vers `https://<DOMAINE>/api/finance/v1/webhooks/fedapay` (événements transaction.*), secret du webhook.
- `MOBILE_MONEY_MODE=FedaPay`. Tester un paiement MTN, Moov et Celtiis en sandbox : les modes envoyés par défaut (`mtn_open`, `moov`, `celtiis_bj`) se surchargent par `MobileMoney__FedaPay__Modes__Mtn` etc. si FedaPay en attend d'autres.
- Passage en `live` : nouvelle clé et nouveau secret de webhook (ils diffèrent de la sandbox).

## 5. E-mails et SMS

- E-mails : Postal ou Postfix, voir « E-mails en production » dans `README.md` de ce dossier (SPF, DKIM, DMARC, PTR, port 25 sortant).
- SMS : la passerelle SMS reste générique (`Communication:Sms`) tant qu'aucun fournisseur n'est choisi. Sans elle, les familles ne reçoivent pas leur code de connexion : à régler AVANT d'ouvrir l'accès aux parents.

## 6. Application de bureau

- Adresse de la passerelle au build : `VITE_API_BASE_URL=https://<DOMAINE>` dans `clients/ecole-desktop/.env`, puis `npm run package:win` (Windows) ou `npm run package:mac` (sur un Mac).
- CI : tag `desktop-vX.Y.Z`, voir `clients/ecole-desktop/ci/ecole-desktop.yml` (Windows et macOS, signature si les secrets existent).

## 7. Données

- Premier démarrage : le job de migration crée les bases et l'administrateur plateforme. L'amorçage (`tools/Ecole.Amorcage`) ne sert qu'aux démonstrations : ne PAS le lancer sur la production réelle.
- Sauvegardes : volumes `sqlserver-data` et `minio-data` (et `letsencrypt`), avec un test de restauration.

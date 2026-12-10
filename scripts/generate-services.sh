#!/usr/bin/env bash
# Génère les 10 services (un projet de code + Contracts + un projet de tests chacun) depuis le modèle ecole-service, crée les sous-domaines (.gitkeep) et les ajoute à la solution.
# Compatible bash 3.2 (macOS).
set -euo pipefail
cd "$(dirname "$0")/.."
dotnet new install ./templates/ecole-service --force

subdomains() {
  case "$1" in
    Identite) echo "Tenants Comptes Autorisations Sessions" ;;
    Plateforme) echo "EcolesClientes Abonnements FacturationSaas CreditsSms Support" ;;
    Scolarite) echo "Referentiel Eleves Familles Inscriptions" ;;
    Evaluation) echo "Programme Notes Calcul Bulletins ConseilDeClasse" ;;
    VieScolaire) echo "EmploiDuTemps Presences Discipline CahierDeTextes" ;;
    Finance) echo "Tarification Facturation Encaissement Caisse Depenses GrandLivre" ;;
    Rh) echo "Personnel Contrats Affectations Temps Paie" ;;
    Communication) echo "Notifications Modeles Preferences Messagerie Annonces Quotas" ;;
    Reporting) echo "TableauFondateur Pedagogie Ministere Exports Consolidation" ;;
    Administratif) echo "Documents Cartes Examens Archives" ;;
  esac
}

for name in Identite Plateforme Scolarite Evaluation VieScolaire Finance Rh Communication Reporting Administratif; do
  if [ "$name" = "VieScolaire" ]; then slug="vie-scolaire"; else slug="$(echo "$name" | tr '[:upper:]' '[:lower:]')"; fi
  if [ -d "services/$slug" ]; then echo "services/$slug existe déjà, ignoré"; continue; fi
  dotnet new ecole-service -n "$name" -o "services/$slug" --slug "$slug"
  for sd in $(subdomains "$name"); do
    mkdir -p "services/$slug/src/$name/Domain/$sd" && touch "services/$slug/src/$name/Domain/$sd/.gitkeep"
  done
  find "services/$slug" -name '*.csproj' | sort | xargs dotnet sln EcolePlatform.sln add --solution-folder "services/$slug"
done

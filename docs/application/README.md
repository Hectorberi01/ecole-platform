# Couche Application : conventions

- **Commande** : charge l'agrégat par son port, appelle la méthode du domaine. Le pipeline enregistre ; les événements partent dans l'outbox, même transaction.
- **Requête** : lit un modèle de lecture (port `ILecteur...`, SQL sans agrégat), paginée (`Pagination`, `Page<T>`), n'écrit jamais.
- **Événement entrant** : `IIntegrationEventHandler<T>` traduit l'événement en commande interne (`[Autoriser(Systeme = true)]`). L'inbox garantit un seul traitement ; un échec lève `EvenementRejeteException` (rejeu puis mise de côté).
- **Publication** : une classe `<Service>Publications` traduit les événements de domaine en contrats V1.
- **Pipeline** : logs → validation (FluentValidation) → autorisation → école courante → transaction (commandes) → idempotence hors ligne.
- **Autorisation** : refus par défaut. `[Public]`, `[Autoriser(roles...)]` (sans rôle = tout utilisateur connecté), `Systeme = true` pour les handlers et tâches planifiées. `[SansEcole]` dispense du contexte d'école.
- **Hors ligne** : `ICommandeHorsLigne` (identifiant client, heure de saisie) ; rejouée, la commande renvoie la première réponse sans rien refaire.
- **Erreurs** : `Result<T>` partout ; l'Api traduit en ProblemDetails.
- **Échec qui doit être gardé** (essai OTP raté, jeton rejoué) : le handler enregistre lui-même avant de renvoyer l'erreur.
- **Arborescence** : `Application/<SousDomaine>/Commands/<Nom>/` (Command, Validator, Handler), `Queries/<Nom>/` (Query, Dto, Handler), `IntegrationEvents/`, `Abstractions/` (ports).
- **Tests** : `BuildingBlocks.Testing.ApplicationDeTest` (pipeline réel, dépôts en mémoire, publicateur et horloge de test).

- **Ports sans implémentation** : `AjouterPortsNonImplementes` (BuildingBlocks.Web), appelé en fin de `Program.cs`, remplace chaque port absent par un proxy. Le service démarre ; l'appel lève `NotImplementedException` et la liste est journalisée au démarrage.

Par service : [Identité](identite.md), [Plateforme](plateforme.md), [Scolarité](scolarite.md), [Communication](communication.md), [Finance](finance.md), [RH](rh.md), [Évaluation](evaluation.md), [Vie scolaire](vie-scolaire.md), [Reporting](reporting.md), [Administratif](administratif.md).

# 0001 — Microservices par sous-domaine métier

Statut : accepté

## Contexte

La plateforme couvre des domaines au rythme d'évolution différent (scolarité, évaluation, finance, RH, communication...) et sera vendue à de nombreuses écoles privées du Bénin et de l'UEMOA.

## Décision

- 10 services : identite, plateforme, scolarite, evaluation, vie-scolaire, finance, rh, communication, reporting, administratif.
- Chaque service possède sa base PostgreSQL et une structure identique générée par `dotnet new ecole-service` : UN projet de code (couches Clean Architecture en dossiers Domain, Application, Infrastructure, Api), un projet Contracts, UN projet de tests.
- Les dépendances entre couches ne sont plus garanties par les références de projets mais par les tests d'architecture (NetArchTest, par namespace), exécutés en CI pour chaque service.
- Un service ne référence JAMAIS le code d'un autre : seulement son projet Contracts (événements publiés, sans dépendance). Règle vérifiée par les tests d'architecture de chaque service.
- Communication asynchrone par Kafka (ADR 0002) ; les clients passent toujours par la gateway YARP.
- Monorepo, versions centralisées (`Directory.Packages.props`), CI déclenchée par chemin.

## Conséquences

- Déploiement et montée en charge indépendants ; cohérence à terme entre services.
- Le coût d'exploitation est réduit en dev par Aspire et docker-compose.
- Toute nouvelle règle commune passe par les building blocks, puis le modèle.

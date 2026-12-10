# 0002 — Enveloppe des événements Kafka, outbox et inbox

Statut : accepté (mis à jour en décembre 2026 : nouvelles tentatives par topic `.retry`, rétention, relecture)

## Décision

Topic `{service}.{agregat}.v{n}` (ex. `scolarite.eleve.v1`), clé = identifiant de l'agrégat (ordre garanti par agrégat).

En-têtes : `traceparent`, `tenant-id`, `event-type`, `event-version`, `content-type` (`application/json`).

Valeur JSON, enveloppe EXACTE :

```json
{
  "eventId": "UUID v7",
  "eventType": "scolarite.eleve-inscrit",
  "eventVersion": 1,
  "occurredAt": "2026-09-01T08:00:00Z",
  "tenantId": "uuid",
  "source": "scolarite",
  "correlationId": "...",
  "causationId": null,
  "actorId": "...",
  "data": { }
}
```

- Publication : l'événement de domaine est traduit (mapping explicite) en événement d'intégration et écrit dans la table `outbox` pendant le `SaveChanges` de la commande, donc dans la même transaction que l'agrégat. `OutboxRelay` publie par lots (`FOR UPDATE SKIP LOCKED`, plusieurs instances possibles) et marque `processed_at`. Le tenant de l'enveloppe est celui de la requête, ou celui passé explicitement (étape de transfert destinée à l'autre école, événement de plateforme : `Guid.Empty`).
- Consommation : `InboxProcessor` insère `event_id` dans la table `inbox` dans la même transaction que les effets du handler ; un doublon est ignoré. Le tenant de l'enveloppe devient celui du scope.
- Échecs : le message en échec est republié sur `{topic}.retry` avec les en-têtes `retry-attempt` et `retry-not-before` ; délai de 2 s doublé à chaque tentative (2, 4, 8 s : `Messaging:RetryBaseDelay`, `Messaging:MaxRetries` = 3), puis `{topic}.dlq` avec les en-têtes `error` et `original-topic`. Le message d'origine est validé dans tous les cas : un échec ne bloque pas la partition.
- Rétention : 400 jours pour les topics d'événements et leurs `.dlq`, 7 jours pour les `.retry` (`Messaging:RetentionEvenements`, `Messaging:RetentionNouvellesTentatives`), alignée au démarrage y compris sur les topics existants. Un topic sensible déclare sa propre rétention avec `AvecRetention` chez tous ses producteurs et consommateurs (OTP : 1 heure).
- Relecture : `RelecteurEvenements` relit les topics abonnés depuis le début, sans valider de position ; Reporting s'en sert pour reconstruire ses projections, la consommation en direct étant suspendue (`IPauseConsommation`).
- Traçabilité : le `traceparent` de la requête HTTP est stocké dans l'outbox, repris par le span `publish` puis par le span `process` du consommateur : une seule trace OpenTelemetry.
- Versionnement : une rupture de contrat crée un nouveau topic `v{n+1}` et un nouveau record dans `Contracts/V{n+1}`.
- Montants : entier en unité mineure + devise ISO 4217 (`XOF`), jamais de décimal.
- Évolution compatible : un champ ajouté à un contrat V1 est nullable avec une valeur par défaut, et les consommateurs tolèrent son absence (anciens messages relus).
- Chaque contrat publié est classé (consommé, interne, audit, doublon, piste) dans `docs/architecture/evenements.md`.

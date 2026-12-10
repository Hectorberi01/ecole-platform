# Domaine Plateforme

Code : `services/plateforme/src/Plateforme/Domain/`. Tests : `services/plateforme/tests/Plateforme.Tests/Domain/`. Événements publiés : `services/plateforme/src/Contracts/V1/`.

Exigences couvertes : PL-01 (créer une école cliente), PL-02 (facturer l'abonnement et les crédits SMS).

Particularité : Plateforme est le logiciel de HBA, utilisé par l'administrateur plateforme. Ses agrégats sont de niveau plateforme (aucun `ITenantOwned`) et portent l'`EcoleId` concernée.

## Glossaire

| Terme | Définition |
|---|---|
| École cliente | Fiche commerciale d'une école ; son identifiant devient le tenant dans tous les services. |
| Offre | Formule commerciale : prix annuel par élève et quota de SMS inclus chaque mois. |
| Abonnement | Souscription d'une école à une offre, pour une période d'un an au plus. |
| Facture SaaS | Facture de HBA à l'école (abonnement, packs SMS). |
| Avoir | Réduction accordée après émission d'une facture. |
| Portefeuille SMS | Crédits SMS d'une école : achetés (ou inclus), débités à chaque envoi. |
| Accès d'assistance | Droit temporaire d'un agent HBA de voir les données d'une école, avec un motif. |

## Agrégats et invariants

### EcolesClientes

**EcoleCliente** (`EcoleId`), entité **ContactEcole**, VO `Ville`
- Nom de 3 à 150 caractères ; ville dans un pays de l'UEMOA ; au moins un contact joignable, toujours.
- Créée en prospect : l'école n'existe pas encore dans les services.
- Essai de 1 à 60 jours, seulement depuis prospect. `EcoleProvisionnee` est levé une seule fois, au début de l'essai ou à l'activation d'un prospect.
- Suspension (active ou en essai) et résiliation exigent un motif ; la résiliation est définitive.

### Abonnements

**Offre** (`OffreId`), VO `PrixParEleve`, `QuotaSmsInclus`
- Prix strictement positif en XOF ; quota positif ou nul ; une offre retirée n'accepte plus de souscription.

**Abonnement** (`AbonnementId`), VO `PeriodeAbonnement`
- Prix et quota figés à la souscription ; le renouvellement prend la période suivante au prix ACTUEL de l'offre.
- Période d'un an au plus ; on ne renouvelle qu'un abonnement actif.
- Chaque période n'est facturée qu'une fois (`PeriodeFacturee`).

### FacturationSaas

**FactureSaas** (`FactureSaasId`), entités **LigneFacture** et **Avoir**, VO `NumeroFacture`
- Numéro `FAC-{année}-{séquence}` ; lignes ajoutées seulement en brouillon ; émise, la facture est figée.
- Pas d'émission sans ligne ni avec une échéance passée.
- Paiements partiels et avoirs ne dépassent jamais le reste dû ; reste dû à zéro : payée.
- En retard seulement après l'échéance.

**EffectifFacture** (`EffectifFactureId`) : élèves inscrits d'une école pour une année scolaire.
- Un élève ne compte qu'une fois ; un élève transféré est retiré de l'école d'origine.

### CreditsSms

**PortefeuilleSms** (`PortefeuilleSmsId`), entités **AchatPack** et **DebitSms**, VO `SoldeCredits`, `SeuilAlerte`
- Le solde ne devient jamais négatif ; un envoi (référence de notification) n'est débité qu'une fois.
- L'alerte de seuil est levée au passage sous le seuil, pas à chaque envoi.

### Support

**TicketSupport** (`TicketSupportId`), entité **MessageTicket**
- Sujet et message obligatoires ; la réponse du support prend le ticket en charge ; une réponse de l'école rouvre un ticket résolu ; fermé, il ne reçoit plus rien.

**AccesAssistance** (`AccesAssistanceId`), VO `MotifAcces`, `FenetreAcces`
- Motif de 10 à 300 caractères ; fenêtre de 15 minutes à 24 heures ; révocable à tout moment.

## Machines à états

```mermaid
stateDiagram-v2
    direction LR
    state "EcoleCliente" as E {
        [*] --> Prospect : Creer
        Prospect --> EnEssai : DemarrerEssai(jours)
        Prospect --> Active : Activer
        EnEssai --> Active : Activer
        EnEssai --> Suspendue : Suspendre(motif)
        Active --> Suspendue : Suspendre(motif)
        Suspendue --> Active : Reactiver
        Active --> Resiliee : Resilier(motif)
        Suspendue --> Resiliee : Resilier(motif)
    }
    state "Abonnement" as A {
        [*] --> Actif : Souscrire
        Actif --> Actif : Renouveler
        Actif --> Suspendu : Suspendre
        Suspendu --> Actif : Reactiver
        Actif --> Resilie : Resilier
        Suspendu --> Resilie : Resilier
    }
```

```mermaid
stateDiagram-v2
    direction LR
    state "FactureSaas" as F {
        [*] --> Brouillon : Creer
        Brouillon --> Emise : Emettre
        Emise --> EnRetard : MarquerEnRetard (échéance dépassée)
        Emise --> Payee : paiement ou avoir (reste dû = 0)
        EnRetard --> Payee : paiement ou avoir (reste dû = 0)
    }
    state "TicketSupport" as T {
        [*] --> Ouvert : Ouvrir
        Ouvert --> EnCours : Repondre (support)
        Resolu --> EnCours : Repondre (école)
        Ouvert --> Resolu : Resoudre
        EnCours --> Resolu : Resoudre
        Resolu --> Ferme : Fermer
    }
```

## Événements

| Agrégat | Événements (domaine et contrat V1) | Topic |
|---|---|---|
| EcoleCliente | `EcoleProvisionnee`, `EcoleSuspendue`, `EcoleReactivee`, `EcoleResiliee` | `plateforme.ecole-cliente.v1` |
| Abonnement | `AbonnementActive`, `AbonnementSuspendu`, `AbonnementRenouvele` | `plateforme.abonnement.v1` |
| FactureSaas | `FactureSaasEmise`, `FactureSaasPayee`, `FactureSaasEnRetard` | `plateforme.facture-saas.v1` |
| PortefeuilleSms | `CreditsSmsAchetes`, `SeuilCreditsSmsAtteint` | `plateforme.credits-sms.v1` |
| AccesAssistance | `AccesAssistanceAccorde`, `AccesAssistanceRevoque` | `plateforme.acces-assistance.v1` |

Montants en `long` + devise dans les contrats. Aucun nom ni téléphone de contact.

## Hypothèses

- Plateforme génère l'`EcoleId` ; Identite crée l'école avec ce même identifiant à la réception de `EcoleProvisionnee` (ajouté à `Ecole.Creer` d'Identite).
- Le quota SMS inclus est crédité au portefeuille comme un achat à prix nul.
- `EcoleReactivee` (Plateforme) est ajouté au cahier pour lever la suspension dans Identite.

## Questions ouvertes

- Modèle économique (points ouverts du cahier) : prix par élève et par an, commission Mobile Money, offre premium parents.
- Effectif facturé : inscrits à quelle date ? Au prorata pour un élève transféré (cahier : « à confirmer ») ?
- Crédits SMS : le portefeuille de Plateforme et le quota de Communication décomptent-ils les mêmes crédits ? Proposition : Plateforme vend, Communication consomme et Plateforme débite sur `NotificationEnvoyee`.

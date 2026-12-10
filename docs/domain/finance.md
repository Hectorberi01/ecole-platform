# Domaine Finance

Code : `services/finance/src/Finance/Domain/`. Tests : `services/finance/tests/Finance.Tests/Domain/`. Événements publiés : `services/finance/src/Contracts/V1/`.

Exigences couvertes : FI-01 (grilles et réductions), FI-02 (échéancier, retards), FI-03 (espèces et Mobile Money), FI-04 (reçu numéroté avec QR, annulation par contre-écriture), FI-05 (session de caisse et écart), FI-06 (dépenses et budget). Le grand livre prépare la comptabilité SYSCOHADA. `CompteEleve` (parcours témoin) est conservé tel quel.

Tous les agrégats appartiennent à une école (`ITenantOwned`). Montants en `Money` (entier XOF), réductions en `Pourcentage`.

## Glossaire

| Terme | Définition |
|---|---|
| Grille tarifaire | Frais d'un niveau pour une année : inscription, scolarité, cantine... |
| Frais facultatif | Cantine, transport : facturé seulement à l'élève inscrit au service. |
| Réduction | Fratrie (à partir du 2e enfant), enfant du personnel, bourse ; en pourcentage. |
| Échéancier | Échéances d'un élève pour une année, générées depuis ses frais nets. |
| Échéance | Tranche à payer avant une date limite ; partiellement payée possible. |
| Imputation | Part d'un paiement affectée à une échéance. |
| Reçu | Pièce numérotée `REC-{poste}-{année}-{séquence}` avec un jeton QR ; il s'annule, jamais ne se supprime. |
| Poste de caisse | Guichet (C1, C2...) ; `MM` pour le Mobile Money ; une série de numéros par poste. |
| Session de caisse | Journée d'un caissier : fond initial + espèces = attendu ; écart = compté − attendu. |
| Écriture comptable | Écriture en partie double, équilibrée, immuable. |

## Agrégats et invariants

### Tarification

**GrilleTarifaire** (`GrilleTarifaireId`), entités **LigneFrais** et **RegleReduction**
- Un frais par type ; montant positif en XOF ; 1 à 10 échéances ; l'inscription se paie en une fois et est obligatoire.
- Une réduction vise au moins un frais, jamais l'inscription ; la fratrie commence au rang 2 ; une réduction par type.
- Publication seulement avec des frais d'inscription ; publiée, la grille est figée.

Service **CalculateurReductions** : frais nets d'un élève (obligatoires + facultatifs choisis). Réductions NON cumulables : la plus forte s'applique à chaque frais ; arrondi au franc inférieur.

### Facturation

**Echeancier** (`EcheancierId`), entité **Echeance**, VO `TotalDu`
- Une échéance par tranche, dates croissantes ; le reste de la division va à la première tranche.
- Une imputation est positive et ne dépasse pas le reste de l'échéance ; une échéance soldée ou annulée n'en reçoit plus.
- `FraisInscriptionPayes` quand l'échéance d'inscription est soldée (saga SC-04 avec Scolarite).
- Une échéance dépassée passe en retard une seule fois (`EcheanceEnRetard` déclenche la relance).
- Transfert : les échéances après la date de départ sont annulées ; ce qui était dû avant reste dû ; ce qui a été payé reste acquis.

- Réduction accordée en cours d'année (`Echeancier.AccorderReduction`) : motif obligatoire, au plus le reste dû du frais ; elle part de la dernière échéance ouverte, ce qui est payé reste acquis.

### Encaissement

**Paiement** (`PaiementId`), entités **Recu** et **Imputation**, VO `NumeroRecu`, `ReferenceOperateur`, `NumeroMobileMoney`, `MotifAnnulation`
- Montant strictement positif en XOF.
- Espèces : confirmé et reçu émis tout de suite. Mobile Money : initié, puis confirmé par le webhook.
- Un webhook reçu deux fois avec la même référence ne change rien ; une autre référence est refusée.
- Imputé une seule fois, pour le montant exact.
- Annulation du reçu : statut Annule, reçu conservé avec son motif, imputations retirées de l'échéancier.

Service **ImputeurPaiement** : l'inscription d'abord, puis par date limite ; refuse un paiement supérieur au total dû.

### Caisse

**SessionDeCaisse** (`SessionDeCaisseId`), entité **EncaissementEspeces**, VO `PosteCaisse`, `Ecart`
- Une session ouverte par poste ; fond initial positif ou nul.
- Un paiement n'est encaissé qu'une fois ; un encaissement annulé reste visible mais sort de l'attendu.
- Clôturée, la session ne bouge plus.

### Depenses

**Fournisseur**, **Depense** (`DepenseId`, VO `Justificatif`), **Budget** (`BudgetId`)
- Dépense positive, jamais datée dans le futur, immuable.
- Budget : plafond par catégorie ; une dépense n'est comptée qu'une fois ; `BudgetDepasse` au premier dépassement.

### GrandLivre

**EcritureComptable** (`EcritureComptableId`), entité **LigneEcriture**, VO `CompteComptable`
- Au moins un débit et un crédit ; montants positifs dans une seule devise ; débits = crédits.
- Compte SYSCOHADA de 2 à 10 chiffres. Une erreur se corrige par contre-passation.

## Machines à états

```mermaid
stateDiagram-v2
    direction LR
    state "Paiement" as P {
        [*] --> Confirme : EncaisserEspeces
        [*] --> Initie : InitierMobileMoney
        Initie --> Confirme : ConfirmerMobileMoney (webhook)
        Initie --> Echoue : Echouer
        Confirme --> Annule : AnnulerRecu (contre-écriture)
    }
    state "Echeance" as E {
        [*] --> AVenir
        AVenir --> Payee : imputations = montant
        AVenir --> EnRetard : MarquerLesRetards
        EnRetard --> Payee : imputations = montant
        Payee --> EnRetard : RetirerImputation (date passée)
        AVenir --> Annulee : AnnulerEcheancesFutures
        EnRetard --> Annulee : AnnulerEcheancesFutures
    }
    state "SessionDeCaisse" as S {
        [*] --> Ouverte : Ouvrir
        Ouverte --> Cloturee : Cloturer(montant compté)
    }
```

## Événements

| Agrégat | Événements (domaine et contrat V1) | Topic |
|---|---|---|
| GrilleTarifaire | `GrilleTarifairePubliee` | `finance.grille-tarifaire.v1` |
| Echeancier | `EcheancierCree`, `EcheanceEnRetard`, `EcheancesAnnulees`, `FraisInscriptionPayes` | `finance.echeancier.v1` |
| Paiement | `PaiementRecu`, `PaiementEchoue`, `RecuAnnule` | `finance.paiement.v1` |
| SessionDeCaisse | `CaisseOuverte`, `CaisseCloturee` | `finance.caisse.v1` |
| Depense / Budget | `DepenseEnregistree` / `BudgetDepasse` | `finance.depense.v1` / `finance.budget.v1` |
| EcritureComptable | `EcritureEnregistree` | `finance.ecriture.v1` |

Montants en `long` + devise ; pas de numéro de téléphone payeur dans les contrats.

## Hypothèses

- Réductions non cumulables (la plus forte) ; arrondi au franc inférieur.
- `FraisInscriptionPayes` est levé par l'échéancier (seul à savoir que l'échéance est soldée) et porte l'`InscriptionId` reçu de Scolarite.
- Pas de trop-perçu : un paiement supérieur au dû est refusé (pas d'avance sur l'année suivante).
- Un reçu Mobile Money est numéroté dans la série du poste `MM`.

## Questions ouvertes

- Réductions cumulables dans certaines écoles (fratrie + personnel) ? Plafond global ?
- Report des impayés sur l'année suivante (SC-06) : nouvel échéancier avec une ligne « reliquat » ?
- Remboursement d'un trop-perçu ou d'un élève parti : à modéliser (Remboursement cité dans la structure du cahier).
- Plan comptable : quels comptes par défaut (caisse 571, Mobile Money, produits 706) ?

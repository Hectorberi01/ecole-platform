# Domaine Administratif

Code : `services/administratif/src/Administratif/Domain/`. Tests : `services/administratif/tests/Administratif.Tests/Domain/`. Événements publiés : `services/administratif/src/Contracts/V1/`.

Exigences couvertes (lot suivant du cahier) : AD-01 (certificats, attestations, cartes d'élève avec QR), AD-02 (listes de candidats CEP, BEPC, BAC), AD-03 (archive du parcours). Transfert : certificat de radiation et dossier de transfert PDF.

Tous les agrégats appartiennent à une école (`ITenantOwned`).

## Glossaire

| Terme | Définition |
|---|---|
| Demande de document | Demande d'un parent ou du secrétariat, servie ou refusée avec un motif. |
| Document | Pièce officielle numérotée (CS, AF, AR, CR, DT), au contenu figé, vérifiable par QR. |
| Contenu figé | Champs imprimés au moment de la délivrance, scellés par une empreinte SHA-256. |
| Carte d'élève | Carte de l'année avec photo et QR ; seule la dernière version imprimée est valide. |
| Session d'examen | CEP, BEPC ou BAC d'une année pour l'école, avec une date limite d'inscription. |
| Candidature | Inscription d'un élève à une session ; admise ou ajournée au résultat. |
| Dossier archivé | Parcours complet d'un élève dans l'école, en ajout seul. |

## Agrégats et invariants

### Documents

**DemandeDocument** (`DemandeDocumentId`) : servie par un document du même élève et du même type, ou refusée avec un motif ; une seule issue.

**Document** (`DocumentId`), VO `NumeroDocument`, `ContenuFige`, `JetonVerification`
- Numéro `{type}-{année}-{séquence}` ; contenu non vide ; PDF obligatoire.
- Jamais modifié : annulé une seule fois, avec motif ; un document annulé n'est plus authentique au QR.

### Cartes

**CarteEleve** (`CarteEleveId`), VO `VersionCarte`, `JetonQr`
- Photo obligatoire ; une réimpression passe à la version suivante avec un nouveau QR (l'ancien ne passe plus) ; révoquée, la carte n'est plus valide ni réimprimable.

### Examens

**SessionExamen** (`SessionExamenId`), VO `DateLimiteInscription`
- Candidatures jusqu'à la date limite incluse ; la clôture inscrit les candidatures déposées et fige la liste.

**Candidature** (`CandidatureId`), entité **Resultat**, VO `Mention`
- CEP en CM2, BEPC en 3e, BAC en Terminale avec une série (pas de série pour CEP et BEPC).
- Retirée seulement avant la clôture ; résultat seulement pour un inscrit ; admis à 10, mentions à 12, 14 et 16.

### Archives

**DossierArchive** (`DossierArchiveId`), entité **ElementArchive**, VO `DureeConservation`
- Ajout seul, idempotent par référence ; purgeable à la fin de la durée de conservation après le dernier élément.

## Machines à états

```mermaid
stateDiagram-v2
    direction LR
    state "DemandeDocument" as D {
        [*] --> EnAttente : Demander
        EnAttente --> Delivree : Servir(document)
        EnAttente --> Refusee : Refuser(motif)
    }
    state "Document" as P {
        [*] --> Delivre : Delivrer
        Delivre --> Annule : Annuler(motif)
    }
    state "Candidature" as C {
        [*] --> Deposee : Deposer (avant la date limite)
        Deposee --> Retiree : Retirer
        Deposee --> Inscrite : CloreLaListe
        Inscrite --> Admise : EnregistrerResultat (≥ 10)
        Inscrite --> Ajournee : EnregistrerResultat (< 10)
    }
```

## Événements

| Agrégat | Événements (domaine et contrat V1) | Topic |
|---|---|---|
| Document | `DocumentDelivre`, `DocumentAnnule` | `administratif.document.v1` |
| CarteEleve | `CarteEleveEmise` | `administratif.carte-eleve.v1` |
| SessionExamen / Candidature | `CandidatsInscrits` / `ResultatExamenEnregistre` | `administratif.examen.v1` |
| DossierArchive | `DossierArchiveMisAJour` | `administratif.archive.v1` |

## Hypothèses

- Durée de conservation par défaut du dossier scolaire : 50 ans (à valider avec un juriste, APDP).
- Les données imprimées (nom, classe...) sont fournies par l'Application à partir des projections Scolarite et figées dans le document.
- Le certificat de radiation d'un transfert est délivré quand Scolarite publie `EleveLibere`.

## Questions ouvertes

- Format officiel des numéros et modèles des documents par le ministère ?
- Listes CEP/BEPC/BAC : quelles données exige l'administration (acte de naissance, photo, numéro de table) ?
- Une carte d'élève doit-elle expirer à la fin de l'année scolaire automatiquement ?

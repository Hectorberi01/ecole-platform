# Domaine Scolarite

Code : `services/scolarite/src/Scolarite/Domain/` (un dossier par sous-domaine). Tests : `services/scolarite/tests/Scolarite.Tests/Domain/`. Événements publiés : `services/scolarite/src/Contracts/V1/`.

Aligné sur le cahier des charges (tableaux du domaine Scolarité, exigences SC-01 à SC-07).

Les données d'une école (tenant) portent `TenantId` (l'`EcoleId`) et implémentent `ITenantOwned`. EXCEPTION : les agrégats de **Mobilite** (`IdentiteEleve`, `DemandeTransfert`) sont de niveau plateforme, car ils concernent plusieurs écoles. Les agrégats se référencent PAR IDENTIFIANT. Les erreurs métier sont des `Result.Failure` avec une `Error` nommée ; les exceptions signalent des bugs (argument null, données de deux écoles mélangées).

## Glossaire

| Terme | Définition |
|---|---|
| École | Établissement client de la plateforme ; c'est le tenant (`EcoleId`). |
| Année scolaire | Période d'enseignement d'une école (ex. 2026-2027), découpée en 3 trimestres ou 2 semestres (SC-01). |
| Période | Trimestre ou semestre d'une année : sert aux bulletins. |
| Niveau | Maternelle 1 et 2, CI, CP, CE1, CE2, CM1, CM2, 6e, 5e, 4e, 3e, 2nde, 1ère, Tle. |
| Cycle | Maternel, Primaire, Premier cycle (6e à 3e), Second cycle (2nde à Tle). |
| Série | Spécialité du second cycle : A1, A2, B, C, D, E, F1 à F4, G1 à G3. |
| Classe | Groupe d'élèves d'un niveau (et d'une série) pour une année, avec une capacité. |
| Effectif en cours | Inscriptions demandées ou validées d'une classe (calculé, fourni au domaine). |
| Élève | Dossier d'un enfant dans UNE école : matricule, état civil, photo, pièces, tuteurs (SC-02). |
| Matricule | Numéro de l'élève dans l'école : `ELV-{année}-{numéro sur 5 chiffres}`. |
| Identifiant plateforme | `EL-XXXX-XXXX`, commun à toutes les écoles de la plateforme (SC-07). Porté par `IdentiteEleve`. |
| Tuteur | Parent ou tuteur d'élèves de l'école ; se connecte avec son téléphone (SC-03). |
| Lien familial | Père, mère, tuteur légal, grand-parent, oncle ou tante, autre. |
| Fratrie | Élèves de l'école qui partagent un père, une mère ou un tuteur légal. |
| Inscription | Place d'un élève dans une classe pour une année : nouvelle, réinscription ou transfert. |
| Transfert | Passage d'un élève d'une école de la plateforme à une autre, avec l'accord du parent. |
| Même groupe | Deux écoles du même promoteur : consentement et libération automatiques. |

## Agrégats et invariants

### Referentiel

**AnneeScolaire** (`AnneeScolaireId`), entité **Periode** (`PeriodeId`), VO `LibelleAnnee`
- La fin est postérieure au début ; l'année commence une année civile et finit la suivante ; 366 jours au plus.
- Découpage en 3 trimestres ou 2 semestres, dans l'année, dans l'ordre, sans chevauchement ; modifiable seulement en préparation.
- Pas d'ouverture sans périodes ; pas de clôture avant la date de fin.
- Une seule année OUVERTE par école : service de domaine `OuvertureAnneeScolaire`.

**Classe** (`ClasseId`, référence `AnneeScolaireId`), VO `NomClasse`, `Capacite`
- Nom obligatoire (30 caractères au plus), capacité de 1 à 150.
- Série obligatoire au second cycle, interdite ailleurs.
- La capacité ne descend jamais sous l'effectif ; une classe non vide ne se ferme pas ; une classe fermée ne change plus.

### Eleves

**Eleve** (`EleveId`, référence `IdentiteEleveId`), entités **PieceDossier** et **LienTuteur**, VO `Matricule`, `EtatCivil`, `PhotoRef`
- État civil : nom et prénoms obligatoires (100 caractères au plus), nom en majuscules ; âge de 2 à 30 ans à la création et à chaque correction.
- Photo et pièces jointes : le domaine ne garde que la clé du fichier (stockage MinIO) ; 20 pièces au plus.
- 4 tuteurs au plus, chacun une seule fois ; le premier rattaché est le contact principal ; on ne détache le contact principal que s'il est le dernier tuteur.

### Familles

**Tuteur** (`TuteurId`), VO `Telephone`, `ContactUrgence`
- Nom et prénoms obligatoires ; téléphone au format E.164 (numéro béninois complété en +229).
- Le contact d'urgence a un nom et un autre numéro que le tuteur.
- Le lien avec chaque élève (lien familial, contact principal) est porté par l'élève.

Service de domaine **DetecteurFratrie** : élèves de la même école qui partagent un tuteur parental (père, mère, tuteur légal). Un grand-parent commun ne suffit pas.

### Inscriptions

**Inscription** (`InscriptionId`, références `EleveId`, `AnneeScolaireId`, `ClasseId`)
- La place est réservée dès la demande ; l'inscription est VALIDÉE quand Finance confirme le paiement des frais d'inscription (SC-04).
- Motif obligatoire pour annuler (200 caractères au plus) ; une inscription transférée ne s'annule plus.
- Changement de classe uniquement pour une inscription validée, vers une autre classe.
- `MarquerTransferee` : l'élève part en cours d'année ; l'inscription reste dans l'historique mais ne compte plus.

Service de domaine **ServiceInscription** (reçoit les agrégats et l'effectif en paramètres, sans repository) :
- l'année n'est pas clôturée ; la classe appartient à l'année, est ouverte et a une place (effectif en cours < capacité) ;
- une seule inscription en cours par élève et par année ;
- le type est DÉDUIT : `Reinscription` si l'élève a déjà été inscrit une autre année dans l'école, `Transfert` s'il arrive d'une autre école, sinon `Nouvelle` ;
- un élève déjà scolarisé dans l'école ne peut pas y arriver par transfert.

### Mobilite (niveau plateforme)

**IdentiteEleve** (`IdentiteEleveId`), entité **EcoleFrequentee**, VO `IdentifiantElevePlateforme`, `EmpreinteDedoublonnage`
- Identifiant `EL-XXXX-XXXX` (alphabet de Crockford, sans I, L, O, U), unique en base.
- Une seule école en cours à la fois ; les dates d'arrivée et de départ se suivent.
- Un retour dans une école déjà fréquentée garde la MÊME identité et l'historique.
- Empreinte : SHA-256 du nom, des prénoms, de la date de naissance et du téléphone d'un tuteur, normalisés ; aucune donnée lisible.

Service de domaine **DetecteurDoublon** : identités qui portent la même empreinte (élève déjà connu de la plateforme).

**DemandeTransfert** (`DemandeTransfertId`), VO `DossierTransfert`, `MotifReport`
- Écoles d'origine et d'accueil différentes.
- L'acceptation exige une place dans la classe d'accueil.
- Le motif de report (5 à 300 caractères) ne contient AUCUN chiffre : jamais de montant communiqué.
- Le dossier contient toujours l'état civil ; il ne peut contenir que : état civil, tuteurs, bulletins publiés, décisions du conseil, documents officiels. Paiements, impayés, sanctions et données médicales ne sont PAS transférables (absents de `ElementDossier`).
- Annulation possible jusqu'à la libération.

## Machines à états

```mermaid
stateDiagram-v2
    direction LR
    state "AnneeScolaire" as AS {
        [*] --> EnPreparation : Creer
        EnPreparation --> EnPreparation : DecouperEnPeriodes
        EnPreparation --> Ouverte : Ouvrir (périodes définies, une seule ouverte par école)
        Ouverte --> Cloturee : Cloturer (après la date de fin)
    }
```

```mermaid
stateDiagram-v2
    direction LR
    state "Classe" as C {
        [*] --> Ouverte : Creer
        Ouverte --> Ouverte : ModifierCapacite (>= effectif)
        Ouverte --> Fermee : Fermer (effectif = 0)
    }
```

```mermaid
stateDiagram-v2
    direction LR
    state "Inscription" as I {
        [*] --> Demandee : Demander (ServiceInscription, place réservée)
        Demandee --> Validee : Valider (frais d'inscription payés)
        Validee --> Validee : ChangerDeClasse (place libre)
        Demandee --> Annulee : Annuler(motif)
        Validee --> Annulee : Annuler(motif)
        Validee --> Transferee : MarquerTransferee
    }
```

```mermaid
stateDiagram-v2
    direction LR
    state "DemandeTransfert" as T {
        [*] --> Demande : Demander
        [*] --> Consenti : Demander (même groupe)
        Demande --> Consenti : Consentir (OTP du parent)
        Consenti --> Accepte : Accepter (place libre)
        Consenti --> Libere : Accepter (même groupe)
        Accepte --> Differe : Differer(motif)
        Accepte --> Libere : Liberer
        Differe --> Libere : Liberer
        Libere --> DossierTransfere : TransfererDossier
        DossierTransfere --> Transfere : CloturerALOrigine
        Transfere --> Accueilli : ConfirmerAccueil
        Demande --> Annule : Annuler
        Consenti --> Annule : Annuler
        Accepte --> Annule : Annuler
        Differe --> Annule : Annuler
    }
```

## Événements

### Événements de domaine (levés par les agrégats)

| Agrégat | Événement | Transition |
|---|---|---|
| AnneeScolaire | `AnneeScolaireOuverte`, `AnneeScolaireCloturee` | Ouvrir, Cloturer |
| Classe | `ClasseCreee`, `CapaciteClasseModifiee`, `ClasseFermee` | Creer, ModifierCapacite, Fermer |
| Eleve | `EleveCree`, `EtatCivilCorrige`, `TuteurRattache`, `TuteurDetache` | Creer, CorrigerEtatCivil, RattacherTuteur, DetacherTuteur |
| Inscription | `InscriptionDemandee`, `EleveInscrit` / `EleveReinscrit`, `InscriptionAnnulee`, `InscriptionTransferee`, `EleveChangeDeClasse` | Demander, Valider (selon le type), Annuler, MarquerTransferee, ChangerDeClasse |
| DemandeTransfert | `TransfertDemande`, `TransfertConsenti`, `TransfertAccepte`, `TransfertDiffere`, `EleveLibere`, `DossierTransfere`, `EleveTransfere`, `EleveAccueilliParTransfert`, `TransfertAnnule` | une par étape |

### Événements d'intégration (`Scolarite.Contracts.V1`)

Types primitifs uniquement, sans état civil ni donnée sensible ; l'enveloppe (eventId, tenantId, corrélation) est ajoutée par Messaging.

| Topic | Records | Publié |
|---|---|---|
| `scolarite.eleve.v1` | `EleveCree(EleveId, IdentiteEleveId, Matricule, CreeLe)` | OUI (consommé par Finance) |
| `scolarite.eleve.v1` | `EtatCivilCorrige`, `TuteurRattache`, `TuteurDetache` | à câbler |
| `scolarite.inscription.v1` | `InscriptionDemandee`, `EleveInscrit`, `EleveReinscrit`, `InscriptionAnnulee`, `InscriptionTransferee`, `EleveChangeDeClasse` | à câbler |
| `scolarite.classe.v1` | `ClasseCreee`, `ClasseFermee` | à câbler |
| `scolarite.annee-scolaire.v1` | `AnneeScolaireOuverte`, `AnneeScolaireCloturee` | à câbler |
| `scolarite.transfert.v1` | `TransfertDemande`, `TransfertConsenti`, `TransfertAccepte`, `TransfertDiffere`, `EleveLibere`, `DossierTransfere`, `EleveTransfere`, `EleveAccueilliParTransfert`, `TransfertAnnule` | à câbler |

Les valeurs d'en-tête `event-type` sont dans `ScolariteTypesEvenements`. « À câbler » : le contrat existe, le handler Application qui traduit l'événement de domaine et l'écrit dans l'outbox reste à écrire.

### Saga d'inscription (SC-04)

1. Scolarite : `InscriptionDemandee` (place réservée).
2. Finance : facture les frais d'inscription ; à paiement complet, publie `FraisInscriptionPayes` (contrat Finance à créer).
3. Scolarite : consomme `FraisInscriptionPayes`, appelle `Inscription.Valider` et publie `EleveInscrit` ou `EleveReinscrit`.

## Persistance (adaptation minimale)

- `eleves` (état civil en colonnes, photo), `eleves_pieces`, `eleves_tuteurs` : RLS ; les tables enfants n'ont pas de `tenant_id`, leur policy passe par la ligne parente (`EnableTenantRowLevelSecurityViaParent`).
- `identites_eleves`, `identites_eleves_ecoles`, `identites_eleves_empreintes` : niveau plateforme, SANS filtre tenant ni RLS.
- La création d'un élève (`POST /api/scolarite/v1/eleves`) crée l'identité plateforme, le dossier, et enregistre l'arrivée dans l'école ; la réponse renvoie l'identifiant plateforme.
- AnneeScolaire, Classe, Tuteur, Inscription et DemandeTransfert ne sont pas encore persistés.

## Hypothèses

- La place est réservée dès la demande d'inscription, pour ne pas sur-remplir une classe pendant l'attente du paiement.
- Une inscription peut être demandée pendant la préparation de l'année (pré-inscriptions) ; seule une année clôturée la refuse.
- Le lien tuteur-élève vit dans l'élève (un tuteur peut avoir plusieurs enfants, un enfant plusieurs tuteurs).
- Dans l'école d'accueil, l'élève transféré reçoit un NOUVEAU dossier et un nouveau matricule ; le dossier d'origine reste en lecture seule.
- Un numéro béninois à 8 chiffres est l'ancien format : il est complété en +229 01.

## Questions ouvertes

- Quel tenant mettre dans l'enveloppe des événements de transfert (école d'origine, d'accueil, ou un tenant « plateforme ») ? Hypothèse actuelle : l'école qui fait l'action.
- Comment la plateforme sait-elle que deux écoles sont du même groupe (notion de promoteur dans Administratif) ?
- Le consentement du parent passe-t-il par un OTP du service Identité ou par l'application parent ?
- Faut-il bloquer la libération en cas d'impayés, ou seulement autoriser le report (`Differer`) ? Le cahier interdit de transférer les impayés, pas de retenir l'élève.
- Les données existantes de développement : les élèves créés avant cette migration n'ont pas d'identité plateforme (`identite_eleve_id` vide). Recréer la base de démo.

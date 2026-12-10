# Domaine Identite

Code : `services/identite/src/Identite/Domain/`. Tests : `services/identite/tests/Identite.Tests/Domain/`. Événements publiés : `services/identite/src/Contracts/V1/`.

Exigences couvertes : ID-01 (école, groupe, paramètres), ID-02 (OTP SMS pour les parents, e-mail + mot de passe pour le personnel), ID-03 (plusieurs rôles dans plusieurs écoles). ID-04 (double authentification) est préparé par `RoleExtensions.ExigeDoubleAuthentification`.

Particularité : Identite est le service qui CRÉE les tenants. Ses agrégats sont de niveau plateforme (aucun n'implémente `ITenantOwned`) ; l'école d'un rôle est portée par la `Portee` de l'attribution.

## Glossaire

| Terme | Définition |
|---|---|
| Groupe scolaire | Écoles d'un même fondateur, consolidées dans son tableau de bord. |
| École | Établissement client ; son identifiant (`EcoleId`) est le tenant de toutes ses données. |
| Paramètres | Découpage de l'année (trimestres ou semestres), barème des notes (10, 20 ou 100), devise, logo. |
| Utilisateur | Personne qui se connecte ; une même personne peut cumuler plusieurs rôles. |
| Mode de connexion | Téléphone + OTP (parents, élèves) ou e-mail + mot de passe (personnel). |
| Rôle | L'un des 11 profils : fondateur, directeur, censeur, secrétaire, intendant, comptable, surveillant, enseignant, parent, élève, administrateur plateforme. |
| Portée | Plateforme, école, ou classe d'une école. |
| OTP | Code à usage unique envoyé par SMS. |
| Session | Connexion d'un appareil, prolongée par un jeton de rafraîchissement. |

## Agrégats et invariants

### Tenants

**GroupeScolaire** (`GroupeScolaireId`), VO `NomEcole`.

**Ecole** (`EcoleId`), VO `NomEcole`, `ParametresEcole`
- Nom de 3 à 150 caractères, espaces superflus retirés.
- Barème 10, 20 ou 100 ; devise ISO à 3 lettres (XOF par défaut) ; clé de logo sans espace ni `..`.
- Une école suspendue ne change plus ses paramètres ; la suspension exige un motif.

### Comptes et Autorisations

**Utilisateur** (`UtilisateurId`), entité **AttributionDeRole** (`AttributionDeRoleId`), VO `Telephone`, `Email`, `NomAffiche`, `MotDePasseHache`, `Portee`
- Créé avec téléphone (OTP) ou avec e-mail + mot de passe DÉJÀ haché ; un compte OTP n'a pas de mot de passe.
- Un rôle du personnel exige un compte e-mail ; parent et élève peuvent se connecter par OTP.
- L'administrateur plateforme a la portée plateforme ; tous les autres rôles ont une école.
- Seuls enseignant, surveillant et élève se limitent à une classe.
- Pas deux attributions en vigueur du même rôle sur la même portée ; un utilisateur bloqué ne reçoit aucun rôle.
- Un rôle retiré reste dans l'historique. Après un transfert, le rôle parent de l'ancienne école passe en lecture seule.

### Sessions

**DemandeOtp** (`DemandeOtpId`), VO `CodeOtpHache`
- 3 demandes au plus par numéro et par quart d'heure ; code valable 5 minutes ; 3 essais, puis blocage ; usage unique.
- Le code n'est connu que haché (SHA-256), comparé en temps constant.

**Session** (`SessionId`), VO `RefreshTokenHache`, `Appareil`
- Jeton de rafraîchissement à usage unique : chaque renouvellement le remplace et prolonge la session de 30 jours.
- Un ancien jeton présenté de nouveau révoque la session (vol présumé).

## Machines à états

```mermaid
stateDiagram-v2
    direction LR
    state "Ecole" as E {
        [*] --> Active : Creer
        Active --> Suspendue : Suspendre(motif)
        Suspendue --> Active : Reactiver
    }
```

```mermaid
stateDiagram-v2
    direction LR
    state "Utilisateur" as U {
        [*] --> Actif : CreerAvecTelephone / CreerAvecEmail
        Actif --> Bloque : Bloquer(motif)
        Bloque --> Actif : Debloquer
    }
    state "AttributionDeRole" as A {
        [*] --> Active : AttribuerRole
        Active --> LectureSeule : PasserEnLectureSeule (parent)
        Active --> Retiree : RetirerRole
        LectureSeule --> Retiree : RetirerRole
    }
```

```mermaid
stateDiagram-v2
    direction LR
    state "DemandeOtp" as O {
        [*] --> EnAttente : Demander
        EnAttente --> Validee : Verifier (bon code, avant 5 min)
        EnAttente --> Bloquee : Verifier (3e code faux)
    }
    state "Session" as S {
        [*] --> Active : Ouvrir
        Active --> Active : Renouveler (jeton courant)
        Active --> Revoquee : Revoquer / ancien jeton réutilisé
        Active --> Expiree : Renouveler après 30 jours
    }
```

## Événements

| Agrégat | Événements de domaine | Contrat V1 (topic) |
|---|---|---|
| Ecole | `EcoleCreee`, `ParametresEcoleModifies`, `EcoleSuspendue`, `EcoleReactivee` | `identite.ecole.v1` |
| Utilisateur | `UtilisateurCree`, `UtilisateurBloque`, `UtilisateurDebloque`, `RoleAttribue`, `RoleRetire` | `identite.utilisateur.v1` |
| DemandeOtp | `OtpDemande` | interne (envoi du SMS) |
| Session | `SessionRevoquee` | `identite.session.v1` |

Les contrats ne portent ni téléphone, ni e-mail, ni nom de personne.

## Hypothèses

- Un fondateur reçoit un rôle par école de son groupe (pas de portée « groupe »).
- Le hachage des mots de passe, des OTP et des jetons est fait par l'infrastructure ; le domaine ne voit que des empreintes.
- `OtpDemande` ne quitte pas le service : l'envoi du SMS passe par Communication via un événement applicatif à définir.

## Questions ouvertes

- Faut-il une portée « groupe scolaire » pour le fondateur, plutôt qu'un rôle par école ?
- Durées : validité OTP (5 min), session (30 jours glissants), limites anti-abus : à valider.
- ID-04 : quels facteurs pour la double authentification (OTP SMS, application TOTP) ?

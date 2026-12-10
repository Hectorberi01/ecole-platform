# Identité — couche Application

Conventions communes : voir `docs/application/README.md`.

## Commandes

| Cas d'usage | Qui | Notes |
|---|---|---|
| CreerEcole | admin plateforme, système (EcoleProvisionnee) | Idempotente, identifiant venu de Plateforme, paramètres par défaut. |
| ModifierParametresEcole | fondateur, directeur | École courante. |
| DemanderOtp | public | Même réponse pour un numéro inconnu ou bloqué (aucun SMS). Publie `OtpDemande` avec le code en clair. |
| VerifierOtp | public | Un essai raté est enregistré malgré l'échec ; blocage au 3e. |
| SeConnecterParMotDePasse | public | Même erreur pour e-mail inconnu et mauvais mot de passe. |
| RafraichirSession | public | Rotation du jeton ; un jeton rejoué révoque la session (enregistré). Choix de l'école via `EcoleId`. |
| RevoquerSession | tout utilisateur connecté | Seulement ses propres sessions. |
| AttribuerRole / RetirerRole | fondateur, directeur | École courante ; directeur et fondateur : réservés au fondateur ; jamais admin plateforme. |
| DebloquerUtilisateur | fondateur, directeur | L'utilisateur doit avoir un rôle dans l'école. |
| RattacherParent (interne) | système (TuteurRattache) | Compte retrouvé par téléphone ou créé, rôle Parent. |
| AttribuerRolePoste (interne) | système (PersonnelEmbauche) | Poste RH → rôle ; entretien, gardiennage : aucun rôle. Idempotente. |
| DetacherEnfant (interne) | système (EleveTransfere) | Plus d'enfant dans l'école → Parent en lecture seule. |

## Requêtes

| Requête | Qui |
|---|---|
| ObtenirMesContextes | tout utilisateur connecté, sans école |
| ListerUtilisateursEcole | fondateur, directeur, secrétaire (paginée, recherche, filtre par rôle) |

## Jeton d'accès

- Il vaut pour une école : `sub`, école, rôles de cette école, plus `admin-plateforme`.
- Une seule école : choisie à la connexion. Plusieurs : jeton sans école, l'app appelle ObtenirMesContextes puis RafraichirSession avec l'école.
- Parent en lecture seule : rôle `parent-historique`.
- École suspendue : refusée.

## Ports

`IUtilisateurRepository`, `IEcoleRepository`, `ISessionRepository`, `IDemandeOtpRepository`, `IHacheurSecret`, `IEmetteurJetons`, `ILecteurIdentite` (lecture SQL).

## Événements

- Publiés : contrats `Identite.Contracts.V1` (`IdentiteEvenements`), dont `OtpDemande` sur `identite.otp.v1`.
- Consommés (`IdentiteAbonnements`) : EcoleProvisionnee, TuteurRattache, PersonnelEmbauche, EleveTransfere.

## Hypothèses et questions ouvertes

- `TuteurRattache` porte désormais le nom et le téléphone du tuteur (nécessaires au compte parent).
- `OtpDemande` transporte le code en clair : topic à rétention courte, lu par Communication seulement.
- `PersonnelEmbauche` sans `UtilisateurId` : aucun compte créé (RH n'a pas d'e-mail). Invitation du personnel à concevoir.
- Pas de verrouillage après plusieurs mots de passe faux : à décider (ID-04).

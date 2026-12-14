# Finance — couche Application

## Commandes

| Cas d'usage | Qui | Notes |
|---|---|---|
| PublierGrilleTarifaire | fondateur, directeur, intendant | Frais et réductions d'un niveau, publiée d'un coup. |
| CreerEcheancier (interne) | InscriptionDemandee | Grille publiée du niveau, réductions automatiques (fratrie, personnel, bourse), dates des tranches de l'année. Idempotente. |
| AccorderReduction | fondateur, directeur | Montant et motif ; échéancier recalculé. |
| OuvrirCaisse / CloturerCaisse | caissier, intendant | Un poste n'a qu'une session ouverte ; écart enregistré à la clôture. |
| EncaisserEspeces | caissier, intendant | Hors ligne (rejouée : une seule fois). Caisse ouverte obligatoire. Reçu `REC-{poste}-{année}-{n}` avec jeton de vérification. |
| InitierPaiementMobileMoney | parent (ses enfants), caissier | Demande envoyée à la passerelle, frais selon le réglage de l'école. Au guichet : caisse ouverte, opérateur ouvert à la caisse, paiement rattaché à la session (hors espèces du tiroir) ; suivi par ObtenirPaiement. |
| ConfirmerPaiementMobileMoney | webhook (public, signature vérifiée par l'Api) | Idempotente ; reçu `REC-MM-…`, imputation. |
| AnnulerRecu | intendant, directeur, fondateur | Motif ; imputations retirées, encaissement sorti de la caisse. |
| DetecterEcheancesEnRetard | tâche quotidienne (système) | |
| EnregistrerDepense | intendant, comptable, direction, système (PaieValidee) | |
| RapprocherMobileMoney | comptable, intendant, système | Relevé de l'opérateur : paiements en attente confirmés, transactions inconnues listées. |
| AnnulerEcheancesFutures (interne) | EleveTransfere | Échéances après le départ annulées. |

## Requêtes

ObtenirSoldeEleve (personnel financier, secrétaire, parent), JournalDeCaisse, ImpayesParClasse, VerifierRecu (public, numéro et jeton du QR).

## Ports

Dépôts (`IGrilleTarifaireRepository`, `IEcheancierRepository`, `IPaiementRepository`, `ISessionCaisseRepository`, `IDepenseRepository`), `IGenerateurNumeroRecu`, `IPasserelleMobileMoney`, `IContexteScolaire` (niveau, situation de l'élève, dates des tranches), `ILecteurFinance`.

## Hypothèses et questions ouvertes

- Le parent ne voit le solde que de ses enfants : contrôle à brancher (lien parent-élève, comme dans Scolarité).
- Dépense de paie datée du jour de validation ; budget par catégorie non encore relié aux dépenses.
- Le webhook n'a pas d'école : l'infrastructure retrouve l'école par le paiement pour l'outbox.
- Les dates des tranches viennent d'un paramétrage par année (`IContexteScolaire`), à définir.

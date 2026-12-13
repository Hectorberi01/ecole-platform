# Administratif — couche Application

| Cas d'usage | Qui | Notes |
|---|---|---|
| DemanderDocument | parent, secrétaire, directeur | Certificat de scolarité, attestation, etc. |
| DelivrerDocument | secrétaire, directeur | Numéro séquentiel par type et année, PDF signé par QR, fichier stocké. Publie `DocumentDelivre`. |
| AnnulerDocument | directeur, fondateur | Motif obligatoire. La vérification publique affiche alors « annulé ». |
| DelivrerCertificatRadiation (interne) | EleveTransfere | Délivré d'office au départ de l'élève. |
| EmettreCarteEleve | secrétaire, directeur | Une carte par élève et par année scolaire. |
| OuvrirSessionExamen | directeur, secrétaire | CEP, BEPC ou BAC, avec date limite d'inscription. |
| InscrireCandidat / RetirerCandidat | directeur, secrétaire | Niveau contrôlé (CM2, Troisieme, Terminale) ; série obligatoire au BAC. |
| CloreListeCandidats | directeur, secrétaire | Les candidatures déposées deviennent inscrites. Publie `CandidatsInscrits`. |
| EnregistrerResultats | directeur, secrétaire | Seulement pour les inscrits. Publie `ResultatExamenEnregistre`. |
| ArchiverElement (interne) | événements entrants | Dossier d'archive par élève, conservé 50 ans. |

Requêtes : VerifierDocument (publique, numéro + jeton du QR), ListeCandidats.

Événements entrants :
- `EleveInscrit`, `EleveReinscrit`, `BulletinPublie`, `DecisionConseilPrise` → ajout au dossier d'archive.
- `EleveTransfere` → archive + certificat de radiation.

Ports : un dépôt par agrégat (`IDemandeDocumentRepository`, `IDocumentRepository`, `ICarteRepository`, `ISessionExamenRepository`, `ICandidatureRepository`, `IArchiveRepository`), `ISequenceDocuments` (numérotation sans trou), `IDonneesEleve` (nom, matricule… lus chez Scolarité), `ISignatureQr` (lien de vérification), `IGenerateurPdf`, `IStockageFichiers`.

Hypothèses :
- `EleveLibere` ne porte pas l'élève : le départ est déclenché par `EleveTransfere`.
- Le paiement des frais d'examen (`PaiementRecu`, ligne Examen) n'est pas relié : le domaine ne le porte pas encore.

# RH — couche Application

| Cas d'usage | Qui | Notes |
|---|---|---|
| EmbaucherEmploye | fondateur, directeur | Compte existant facultatif (Identite donne alors le rôle du poste). |
| SignerContrat / TerminerContrat | fondateur, directeur | Salaire mensuel ou taux horaire (vacataire), en XOF. |
| AffecterEnseignant / RetirerAffectation | direction, censeur | Donne (ou retire) la saisie des notes et l'appel. |
| ValiderFeuilleDHeures | direction, censeur | Valide ou rejette avec motif. |
| PreparerPaie | direction, comptable, intendant | Bulletins des employés actifs sous contrat (heures validées pour les vacataires). |
| ValiderPaie / MarquerPaiePayee | direction (/ comptable, intendant) | `PaieValidee` devient une dépense « Salaires » dans Finance. |
| AccorderAvance | direction, intendant | Dans la limite du plafond. |
| DemanderConge / DeciderConge | l'employé connecté / direction | |
| AjouterSeanceEffectuee (interne) | SeanceEffectuee | Idempotente par séance. |

Requêtes : MesHeures (enseignant), MonBulletinDePaie (PDF, employé connecté, paie validée), ListePersonnel (sans salaire).

Ports : dépôts (`IEmployeRepository`, `IContratRepository`, `IAffectationRepository`, `IFeuilleDHeuresRepository`, `IPeriodeDePaieRepository`, `ICongeRepository`), `IGenerateurPdf`, `ILecteurRh`.

Hypothèse : `SeanceEffectuee.EnseignantId` est l'identifiant d'employé (Vie scolaire le déduit du compte via les affectations).

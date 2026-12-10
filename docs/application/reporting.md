# Reporting — couche Application

Le service ne reçoit que des événements. Il tient des projections par école (`IProjectionStore`) et calcule les indicateurs à la lecture.

| Cas d'usage | Qui | Notes |
|---|---|---|
| TableauDeBordFondateur | fondateur, directeur | Effectifs, recouvrement, impayés, masse salariale, assiduité, moyennes. Montants en XOF, taux en %. |
| ComparerEcoles | fondateur | Indicateurs de chaque école du groupe (`IAnnuaireGroupes`). |
| StatistiquesMinistere | fondateur, directeur, secrétaire | Effectifs par niveau et sexe, mouvements. |
| PlanifierExport | fondateur, directeur, intendant, système | Impayés ou effectifs, Excel ou PDF. Le fichier est stocké ; la clé est renvoyée. |

Projections alimentées par : `PaiementRecu`, `RecuAnnule`, `EcheancierCree`, `EcheancesAnnulees`, `EcheanceEnRetard`, `EleveInscrit`, `EleveReinscrit`, `EleveChangeDeClasse`, `EleveTransfere`, `EleveAccueilliParTransfert`, `PaieValidee`, `AppelValide`, `BulletinPublie`.

Ports : `IProjectionStore`, `IGenerateurExcel`, `IGenerateurPdf`, `IStockageFichiers`, `IAnnuaireGroupes`.

Hypothèses :
- Les projections sont rejouables : chaque handler est idempotent via l'inbox.
- L'export planifié est déclenché par un appel système (planificateur) ; l'envoi du lien de téléchargement passe par Communication plus tard.

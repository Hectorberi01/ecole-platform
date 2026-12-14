import { useEffect, useState } from 'react';
import { ErreurApi } from '../erreurs';
import { useSession } from '../../../session/SessionContext';
import { chargerAdministratif } from './administratif';
import { chargerCommunication } from './communication';
import { chargerComptes } from './comptes';
import { chargerEvaluation } from './evaluation';
import { chargerFamille } from './famille';
import { chargerFinance } from './finance';
import { chargerParametres } from './parametres';
import { chargerTransfertsEcole } from './transferts';
import { chargerRh } from './rh';
import { chargerInscriptions, chargerScolarite } from './scolarite';
import { chargerVieScolaire } from './vieScolaire';

/** Rôles du personnel de l'école : ils lisent le référentiel et les élèves. */
const PERSONNEL = new Set(['fondateur', 'directeur', 'censeur', 'secretaire', 'caissier', 'comptable', 'enseignant', 'surveillant']);
/** Familles : leurs données partent des élèves du jeton. */
const FAMILLE = new Set(['parent', 'eleve']);
/** Rôles autorisés à lister les inscriptions (ListerInscriptionsQuery). */
const INSCRIPTIONS = new Set(['fondateur', 'directeur', 'censeur', 'secretaire', 'caissier', 'comptable']);
const ADMINISTRATIF = new Set(['fondateur', 'directeur', 'censeur', 'secretaire']);

/** Mode http : recharge les données des modules branchés quand l'école ou le rôle change. */
export function Synchronisation() {
  const { ecole, role } = useSession();
  const [erreur, setErreur] = useState<string | null>(null);

  useEffect(() => {
    if (!ecole || !role) return;
    if (FAMILLE.has(role)) {
      setErreur(null);
      chargerFamille(role)
        .then(() => chargerCommunication(role))
        .catch((e: unknown) => setErreur(e instanceof ErreurApi ? e.message : 'Passerelle injoignable.'));
      return;
    }
    if (!PERSONNEL.has(role)) return;
    setErreur(null);
    chargerScolarite()
      .then(() => Promise.all([INSCRIPTIONS.has(role) ? chargerInscriptions() : null, role === 'fondateur' || role === 'directeur' ? chargerComptes(ecole.id) : null, role === 'fondateur' || role === 'directeur' ? chargerParametres() : null, ['fondateur', 'directeur', 'secretaire'].includes(role) ? chargerTransfertsEcole() : null, chargerFinance(role), chargerRh(role), chargerCommunication(role)]))
      // Évaluation et Vie scolaire nomment les enseignants d'après les dossiers RH.
      .then(() => Promise.all([chargerEvaluation(role), chargerVieScolaire(role), ADMINISTRATIF.has(role) ? chargerAdministratif() : null]))
      .catch((e: unknown) => setErreur(e instanceof ErreurApi ? e.message : 'Passerelle injoignable.'));
  }, [ecole, role]);

  return erreur ? (
    <div className="banner-synchro" role="alert">
      Synchronisation impossible : {erreur}
    </div>
  ) : null;
}

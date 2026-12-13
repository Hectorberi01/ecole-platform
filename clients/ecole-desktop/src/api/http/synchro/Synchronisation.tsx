import { useEffect, useState } from 'react';
import { ErreurApi } from '../erreurs';
import { useSession } from '../../../session/SessionContext';
import { chargerCommunication } from './communication';
import { chargerEvaluation } from './evaluation';
import { chargerFinance } from './finance';
import { chargerRh } from './rh';
import { chargerInscriptions, chargerScolarite } from './scolarite';
import { chargerVieScolaire } from './vieScolaire';

/** Rôles du personnel de l'école : ils lisent le référentiel et les élèves. */
const PERSONNEL = new Set(['fondateur', 'directeur', 'censeur', 'secretaire', 'caissier', 'comptable', 'enseignant', 'surveillant']);
/** Rôles autorisés à lister les inscriptions (ListerInscriptionsQuery). */
const INSCRIPTIONS = new Set(['fondateur', 'directeur', 'censeur', 'secretaire', 'caissier', 'comptable']);

/** Mode http : recharge les données des modules branchés quand l'école ou le rôle change. */
export function Synchronisation() {
  const { ecole, role } = useSession();
  const [erreur, setErreur] = useState<string | null>(null);

  useEffect(() => {
    if (!ecole || !role || !PERSONNEL.has(role)) return;
    setErreur(null);
    chargerScolarite()
      .then(() => Promise.all([INSCRIPTIONS.has(role) ? chargerInscriptions() : null, chargerFinance(role), chargerRh(role), chargerCommunication(role)]))
      // Évaluation et Vie scolaire nomment les enseignants d'après les dossiers RH.
      .then(() => Promise.all([chargerEvaluation(role), chargerVieScolaire(role)]))
      .catch((e: unknown) => setErreur(e instanceof ErreurApi ? e.message : 'Passerelle injoignable.'));
  }, [ecole, role]);

  return erreur ? (
    <div className="banner-synchro" role="alert">
      Synchronisation impossible : {erreur}
    </div>
  ) : null;
}

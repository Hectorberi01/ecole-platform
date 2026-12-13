import { useEffect, useState } from 'react';
import { ErreurApi } from '../erreurs';
import { useSession } from '../../../session/SessionContext';
import { chargerScolarite } from './scolarite';

/** Rôles du personnel de l'école : ils lisent le référentiel et les élèves. */
const PERSONNEL = new Set(['fondateur', 'directeur', 'censeur', 'secretaire', 'caissier', 'comptable', 'enseignant', 'surveillant']);

/** Mode http : recharge les données des modules branchés quand l'école ou le rôle change. */
export function Synchronisation() {
  const { ecole, role } = useSession();
  const [erreur, setErreur] = useState<string | null>(null);

  useEffect(() => {
    if (!ecole || !role || !PERSONNEL.has(role)) return;
    setErreur(null);
    chargerScolarite().catch((e: unknown) => setErreur(e instanceof ErreurApi ? e.message : 'Passerelle injoignable.'));
  }, [ecole, role]);

  return erreur ? (
    <div className="banner-synchro" role="alert">
      Synchronisation impossible : {erreur}
    </div>
  ) : null;
}

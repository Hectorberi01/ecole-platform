import { useEffect } from 'react';
import { useStore } from '../../../demo/store';
import { useSession } from '../../../session/SessionContext';
import { reseau } from '../reseau';
import { enAttenteDuCaissier } from './caisseHorsLigne';
import { financeHttp } from './finance';

/** Mode http : envoie les encaissements hors ligne au démarrage et à chaque retour de la connexion. */
export function SynchroCaisse() {
  const { retours, joignable } = useStore(reseau);
  const { ecole } = useSession();
  useEffect(() => {
    if (joignable && ecole && enAttenteDuCaissier().length > 0) void financeHttp.synchroniserCaisse();
  }, [retours, joignable, ecole]);
  return null;
}

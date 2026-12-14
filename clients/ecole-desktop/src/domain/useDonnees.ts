import { useCallback, useEffect, useState } from 'react';
import { estErreurReseau, reseau } from '../api/http/reseau';
import { useStore } from '../demo/store';

export interface Etat<T> {
  donnees: T | null;
  erreur: string | null;
  /** L'erreur vient d'une coupure : l'écran se recharge seul au retour de la connexion. */
  horsLigne?: boolean;
  chargement: boolean;
  recharger: () => void;
}

/** Charge des données et recharge quand une dépendance change. */
export function useDonnees<T>(charger: () => Promise<T>, deps: unknown[]): Etat<T> {
  const [etat, setEtat] = useState<Omit<Etat<T>, 'recharger'>>({ donnees: null, erreur: null, chargement: true });
  const [version, setVersion] = useState(0);
  const recharger = useCallback(() => setVersion((v) => v + 1), []);
  const { retours } = useStore(reseau);

  useEffect(() => {
    let actif = true;
    setEtat((e) => ({ ...e, chargement: true, erreur: null }));
    charger()
      .then((donnees) => actif && setEtat({ donnees, erreur: null, chargement: false }))
      .catch((e: unknown) => actif && setEtat({ donnees: null, erreur: e instanceof Error ? e.message : String(e), horsLigne: estErreurReseau(e), chargement: false }));
    return () => {
      actif = false;
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [...deps, version, retours]);

  return { ...etat, recharger };
}

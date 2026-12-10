import { useEffect, useState } from 'react';

export interface Etat<T> {
  donnees: T | null;
  erreur: string | null;
  chargement: boolean;
}

/** Charge des données et recharge quand une dépendance change. */
export function useDonnees<T>(charger: () => Promise<T>, deps: unknown[]): Etat<T> {
  const [etat, setEtat] = useState<Etat<T>>({ donnees: null, erreur: null, chargement: true });

  useEffect(() => {
    let actif = true;
    setEtat((e) => ({ ...e, chargement: true, erreur: null }));
    charger()
      .then((donnees) => actif && setEtat({ donnees, erreur: null, chargement: false }))
      .catch((e: unknown) => actif && setEtat({ donnees: null, erreur: e instanceof Error ? e.message : String(e), chargement: false }));
    return () => {
      actif = false;
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, deps);

  return etat;
}

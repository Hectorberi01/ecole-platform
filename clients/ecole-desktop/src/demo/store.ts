import { useSyncExternalStore } from 'react';

export interface Store<T> {
  lire: () => T;
  modifier: (f: (etat: T) => T) => void;
  abonner: (rappel: () => void) => () => void;
}

/** Petit store en mémoire : les actions de démo modifient l'état pour toute la session. */
export function creerStore<T>(initial: T): Store<T> {
  let etat = initial;
  const abonnes = new Set<() => void>();
  return {
    lire: () => etat,
    modifier: (f) => {
      etat = f(etat);
      abonnes.forEach((a) => a());
    },
    abonner: (rappel) => {
      abonnes.add(rappel);
      return () => abonnes.delete(rappel);
    },
  };
}

export function useStore<T>(store: Store<T>): T {
  return useSyncExternalStore(store.abonner, store.lire);
}

let compteur = 1000;
export const nouvelId = (prefixe: string) => `${prefixe}-${++compteur}`;

import type { ReactNode } from 'react';
import { Chargement, Erreur } from '../components/ui';
import { useDonnees } from '../domain/useDonnees';

/** Charge les données d'un accueil puis délègue l'affichage. */
export function Charge<T>({ charger, cle, children }: { charger: () => Promise<T>; cle: string; children: (d: T) => ReactNode }) {
  const { donnees, erreur } = useDonnees(charger, [cle]);
  if (erreur) return <Erreur message={erreur} />;
  if (!donnees) return <Chargement />;
  return <div className="stack">{children(donnees)}</div>;
}

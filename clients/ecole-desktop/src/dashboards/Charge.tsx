import type { ReactNode } from 'react';
import { Chargement, Erreur } from '../components/ui';
import { useDonnees } from '../domain/useDonnees';

/** Charge les données d'un accueil puis délègue l'affichage ; « recharger » après une action. */
export function Charge<T>({ charger, cle, children }: { charger: () => Promise<T>; cle: string; children: (d: T, recharger: () => void) => ReactNode }) {
  const { donnees, erreur, horsLigne, recharger } = useDonnees(charger, [cle]);
  if (erreur) return <Erreur message={erreur} horsLigne={horsLigne} reessayer={recharger} />;
  if (!donnees) return <Chargement />;
  return <div className="stack">{children(donnees, recharger)}</div>;
}

import { useLocation, useNavigate } from 'react-router-dom';
import { Onglets } from '../../components/navigation';
import type { Ton } from '../../components/ui';
import type { StatutInscription } from '../../demo/scolarite';

/** Onglets qui naviguent entre des routes sœurs. */
export function OngletsRoutes({ onglets }: { onglets: Array<{ chemin: string; libelle: string }> }) {
  const { pathname } = useLocation();
  const naviguer = useNavigate();
  const actif = [...onglets].sort((a, b) => b.chemin.length - a.chemin.length).find((o) => pathname.startsWith(o.chemin))?.chemin ?? onglets[0].chemin;
  return <Onglets onglets={onglets.map((o) => ({ valeur: o.chemin, libelle: o.libelle }))} actif={actif} onChange={(c) => naviguer(c)} />;
}

export const STATUT_INSCRIPTION: Record<StatutInscription, { ton: Ton; libelle: string }> = {
  demandee: { ton: 'attention', libelle: 'Demandée — place réservée' },
  validee: { ton: 'bon', libelle: 'Validée' },
  annulee: { ton: 'critique', libelle: 'Annulée' },
  transferee: { ton: 'neutre', libelle: 'Transférée' },
};

export const TYPE_INSCRIPTION = { nouvelle: 'Nouvelle', reinscription: 'Réinscription', transfert: 'Transfert' } as const;

export function Initiales({ nom, grand }: { nom: string; grand?: boolean }) {
  const lettres = nom
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((p) => p[0])
    .join('')
    .toUpperCase();
  return (
    <span className={`avatar ${grand ? 'avatar-xl' : 'avatar-sm'}`} aria-hidden>
      {lettres}
    </span>
  );
}

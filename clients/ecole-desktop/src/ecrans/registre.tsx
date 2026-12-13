import type { ReactNode } from 'react';
import { ComparaisonEcoles } from '../dashboards/ComparaisonEcoles';
import { useSession } from '../session/SessionContext';
import { ROUTES_ADMINISTRATIF } from './administratif';
import { ROUTES_COMMUNICATION } from './communication';
import { ROUTES_COMPTE } from './compte';
import { ROUTES_COMPTES } from './comptes';
import { ROUTES_PAIEMENTS } from './paiements';
import { ROUTES_EVALUATION } from './evaluation';
import {
  AbsencesFamillePage,
  BulletinFamillePage,
  BulletinsFamillePage,
  DemanderTransfertParentPage,
  DevoirsPage,
  DocumentsFamillePage,
  EnfantsPage,
  FicheEnfantPage,
  NotesFamillePage,
  PaiementsPage,
  TransfertsFamillePage,
} from './famille';
import { ROUTES_FINANCE } from './finance';
import { ROUTES_PLATEFORME } from './plateforme';
import { ROUTES_RH } from './rh';
import { ROUTES_LOT_2_4 } from './scolarite';
import { ROUTES_VIE_SCOLAIRE } from './vieScolaire';

export interface Route {
  chemin: string;
  element: ReactNode;
}

/** Les rôles parent et élève voient une version « famille » des écrans partagés. */
function SelonFamille({ famille, personnel }: { famille: ReactNode; personnel: ReactNode }) {
  const { role } = useSession();
  return <>{role === 'parent' || role === 'eleve' ? famille : personnel}</>;
}

const VARIANTES_FAMILLE: Record<string, ReactNode> = {
  notes: <NotesFamillePage />,
  absences: <AbsencesFamillePage />,
  documents: <DocumentsFamillePage />,
};

const toutes: Route[] = [
  { chemin: 'comparer-ecoles', element: <ComparaisonEcoles /> },
  ...ROUTES_LOT_2_4,
  ...ROUTES_FINANCE,
  ...ROUTES_RH,
  ...ROUTES_EVALUATION,
  ...ROUTES_VIE_SCOLAIRE,
  ...ROUTES_ADMINISTRATIF,
  ...ROUTES_COMMUNICATION,
  ...ROUTES_PLATEFORME,
  ...ROUTES_COMPTE,
  ...ROUTES_COMPTES,
  ...ROUTES_PAIEMENTS,
  { chemin: 'paiements', element: <PaiementsPage /> },
  { chemin: 'devoirs', element: <DevoirsPage /> },
  { chemin: 'transfert', element: <TransfertsFamillePage /> },
  { chemin: 'transfert/nouveau', element: <DemanderTransfertParentPage /> },
  { chemin: 'bulletins', element: <BulletinsFamillePage /> },
  { chemin: 'bulletins/:eleveId', element: <BulletinFamillePage /> },
  { chemin: 'enfants', element: <EnfantsPage /> },
  { chemin: 'enfants/:id', element: <FicheEnfantPage /> },
];

/** Tous les écrans de la coque, hors tableau de bord (racine). */
export const ROUTES: Route[] = toutes.map((r) => (VARIANTES_FAMILLE[r.chemin] ? { ...r, element: <SelonFamille famille={VARIANTES_FAMILLE[r.chemin]} personnel={r.element} /> } : r));

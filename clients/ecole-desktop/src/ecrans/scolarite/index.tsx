import type { Route } from '../registre';
import { ClasseDetailPage, ClassesPage } from './classes';
import { CreerElevePage, ElevesPage, FicheElevePage, ModifierElevePage, ImportElevesPage } from './eleves';
import {
  DemanderInscriptionPage,
  DemanderTransfertPage,
  InscriptionDetailPage,
  InscriptionsPage,
  ReinscriptionsPage,
  TransfertDetailPage,
  TransfertsPage,
} from './inscriptions';
import { AnneesPage, OuvrirAnneePage, ParametresEcolePage } from './parametres';

export const ROUTES_LOT_2_4: Route[] = [
  { chemin: 'parametres', element: <ParametresEcolePage /> },
  { chemin: 'parametres/annees', element: <AnneesPage /> },
  { chemin: 'parametres/annees/ouvrir', element: <OuvrirAnneePage /> },
  { chemin: 'classes', element: <ClassesPage /> },
  { chemin: 'classes/:id', element: <ClasseDetailPage /> },
  { chemin: 'eleves', element: <ElevesPage /> },
  { chemin: 'eleves/nouveau', element: <CreerElevePage /> },
  { chemin: 'eleves/import', element: <ImportElevesPage /> },
  { chemin: 'eleves/:id', element: <FicheElevePage /> },
  { chemin: 'eleves/:id/modifier', element: <ModifierElevePage /> },
  { chemin: 'inscriptions', element: <InscriptionsPage /> },
  { chemin: 'inscriptions/nouvelle', element: <DemanderInscriptionPage /> },
  { chemin: 'inscriptions/reinscriptions', element: <ReinscriptionsPage /> },
  { chemin: 'inscriptions/:id', element: <InscriptionDetailPage /> },
  { chemin: 'conseils/reinscriptions', element: <ReinscriptionsPage retour="/conseils" /> },
  { chemin: 'transferts', element: <TransfertsPage /> },
  { chemin: 'transferts/nouveau', element: <DemanderTransfertPage /> },
  { chemin: 'transferts/:id', element: <TransfertDetailPage /> },
];

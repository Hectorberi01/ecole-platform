import type { Route } from '../registre';
import { CaissePage, JournalPage, RecuPage } from './caisse';
import { DepensesPage, EcheancierPage, FinancePage, ImpayesClassePage, ImpayesPage, RapprochementPage } from './comptabilite';
import { BudgetsPage, FournisseursPage, GrandLivrePage, SaisirEcriturePage } from './comptes';
import { GrillePage, GrillesPage } from './grilles';
import { MiseEnDemeurePage, RelancesPage } from './relances';

export const ROUTES_FINANCE: Route[] = [
  { chemin: 'grilles', element: <GrillesPage /> },
  { chemin: 'grilles/:id', element: <GrillePage retour="/grilles" /> },
  { chemin: 'caisse', element: <CaissePage /> },
  { chemin: 'caisse/recu/:numero', element: <RecuPage retour="/caisse" /> },
  { chemin: 'journal', element: <JournalPage /> },
  { chemin: 'journal/:numero', element: <RecuPage retour="/journal" /> },
  { chemin: 'impayes', element: <ImpayesPage /> },
  { chemin: 'impayes/eleve/:id', element: <EcheancierPage retour="/impayes" /> },
  { chemin: 'impayes/:classeId', element: <ImpayesClassePage retour="/impayes" baseEleve="/impayes/eleve" /> },
  { chemin: 'relances', element: <RelancesPage /> },
  { chemin: 'relances/:id/mise-en-demeure', element: <MiseEnDemeurePage /> },
  { chemin: 'depenses', element: <DepensesPage /> },
  { chemin: 'rapprochement', element: <RapprochementPage /> },
  { chemin: 'fournisseurs', element: <FournisseursPage /> },
  { chemin: 'budgets', element: <BudgetsPage /> },
  { chemin: 'grand-livre', element: <GrandLivrePage /> },
  { chemin: 'grand-livre/nouvelle', element: <SaisirEcriturePage /> },
  { chemin: 'finance', element: <FinancePage /> },
  { chemin: 'finance/impayes/:classeId', element: <ImpayesClassePage retour="/finance" baseEleve="/eleves" /> },
  { chemin: 'finance/grilles/:id', element: <GrillePage retour="/finance" /> },
  { chemin: 'finance/recu/:numero', element: <RecuPage retour="/finance" /> },
];

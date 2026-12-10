import { HashRouter, Navigate, Route, Routes } from 'react-router-dom';
import { TABLEAUX_DE_BORD } from './dashboards';
import { Garde } from './ecrans/acces';
import { ConnexionPage, SuspenduPage } from './ecrans/compte';
import { ROUTES } from './ecrans/registre';
import { EcranAVenir } from './pages/EcranAVenir';
import { SessionProvider, useSession } from './session/SessionContext';
import { ThemeProvider } from './session/Theme';
import { Shell } from './shell/Shell';
import { Chargement } from './components/ui';
import { Toasts } from './components/toast';

function TableauDeBord() {
  const { role, ecole } = useSession();
  if (!role) return <Chargement />;
  const Composant = TABLEAUX_DE_BORD[role];
  // key : remonte le tableau quand l'école ou le rôle change.
  return <Composant key={`${role}-${ecole?.id}`} />;
}

/** Coque accessible seulement une fois connecté, et pas pour une école suspendue. */
function Protege() {
  const { utilisateur, ecoleBloquee, role } = useSession();
  if (!utilisateur) return <Navigate to="/connexion" replace />;
  if (ecoleBloquee && role !== 'admin-plateforme') return <Navigate to="/suspendu" replace />;
  return <Shell />;
}

function Routage() {
  return (
    <Routes>
      <Route element={<Protege />}>
        <Route index element={<TableauDeBord />} />
        {ROUTES.map((r) => (
          <Route key={r.chemin} path={r.chemin} element={<Garde>{r.element}</Garde>} />
        ))}
        <Route path=":ecran" element={<EcranAVenir />} />
      </Route>
      <Route path="connexion" element={<ConnexionPage />} />
      <Route path="suspendu" element={<SuspenduPage />} />
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}

export function App() {
  return (
    <ThemeProvider>
      <SessionProvider>
        {/* HashRouter : fonctionne en file:// une fois l'app packagée. */}
        <HashRouter>
          <Routage />
        </HashRouter>
        <Toasts />
      </SessionProvider>
    </ThemeProvider>
  );
}

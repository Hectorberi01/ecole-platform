import { HashRouter, Navigate, Route, Routes } from 'react-router-dom';
import { TABLEAUX_DE_BORD } from './dashboards';
import { Garde } from './ecrans/acces';
import { ConnexionPage, SuspenduPage } from './ecrans/compte';
import { MotDePasseOubliePage } from './ecrans/compte/motDePasseOublie';
import { ROUTES } from './ecrans/registre';
import { PageIntrouvable } from './pages/PageIntrouvable';
import { SessionProvider, useSession } from './session/SessionContext';
import { ThemeProvider } from './session/Theme';
import { Shell } from './shell/Shell';
import { Chargement } from './components/ui';
import { Toasts } from './components/toast';
import { MODE_DEMO } from './api/client';
import { Synchronisation } from './api/http/synchro/Synchronisation';
import { SynchroCaisse } from './api/http/synchro/SynchroCaisse';
import { BandeauReseau } from './components/BandeauReseau';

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
  return (
    <>
      {!MODE_DEMO && <Synchronisation />}
      {!MODE_DEMO && <SynchroCaisse />}
      <Shell />
    </>
  );
}

function Routage() {
  return (
    <Routes>
      <Route element={<Protege />}>
        <Route index element={<TableauDeBord />} />
        {ROUTES.map((r) => (
          <Route key={r.chemin} path={r.chemin} element={<Garde>{r.element}</Garde>} />
        ))}
        <Route path="*" element={<PageIntrouvable />} />
      </Route>
      <Route path="connexion" element={<ConnexionPage />} />
      <Route path="mot-de-passe-oublie" element={<MotDePasseOubliePage />} />
      <Route path="suspendu" element={<SuspenduPage />} />
    </Routes>
  );
}

export function App() {
  return (
    <ThemeProvider>
      <SessionProvider>
        {/* HashRouter : l'app packagée est servie en fichiers statiques (ecole://app). */}
        <HashRouter>
          <Routage />
        </HashRouter>
        <Toasts />
        {!MODE_DEMO && <BandeauReseau />}
      </SessionProvider>
    </ThemeProvider>
  );
}

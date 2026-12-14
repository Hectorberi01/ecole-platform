import { NavLink, Outlet, useLocation, useNavigate } from 'react-router-dom';
import { ErreurEcran } from '../components/ErreurEcran';
import { MiseAJour } from './MiseAJour';
import { useEffect, useRef, useState } from 'react';
import { Bell, CloudUpload, GraduationCap, LogOut, Moon, ScanLine, Sun, UserRound } from 'lucide-react';
import { identite } from '../demo/identite';
import { useStore } from '../demo/store';
import { MODE_DEMO } from '../api/client';
import { ORDRE_ROLES, ROLES, type Role } from '../domain/roles';
import { useSession } from '../session/SessionContext';
import { useTheme } from '../session/Theme';

export function Shell() {
  const { utilisateur, ecole, role, rolesDisponibles, choisir, deconnecter } = useSession();
  const { mode, basculer } = useTheme();
  const naviguer = useNavigate();
  const { pathname } = useLocation();
  const { notifications, horsLigne } = useStore(identite);
  const [menu, setMenu] = useState(false);
  const principal = useRef<HTMLDivElement>(null);
  const barre = useRef<HTMLElement>(null);
  // Le contenu défile sous la barre translucide : il démarre sous sa hauteur réelle.
  useEffect(() => {
    const el = barre.current;
    if (!el || typeof ResizeObserver === 'undefined') return;
    const obs = new ResizeObserver(() => principal.current?.style.setProperty('--hauteur-barre', `${el.offsetHeight}px`));
    obs.observe(el);
    return () => obs.disconnect();
  }, [utilisateur, ecole, role]);
  const nonLues = notifications.filter((n) => !n.lue).length;
  const enAttente = horsLigne.filter((h) => h.statut !== 'envoyee').length;

  if (!utilisateur || !ecole || !role) return null;
  const definition = ROLES[role];

  // Changer d'école ou de rôle sans se déconnecter, retour au tableau de bord.
  const changer = (ecoleId: string, nouveauRole: Role) => {
    choisir(ecoleId, nouveauRole);
    naviguer('/');
  };

  return (
    <div className="shell">
      <aside className="sidebar">
        <div className="brand">
          <span className="brand-mark">
            <GraduationCap size={20} aria-hidden />
          </span>
          <div>
            <strong>École</strong>
            <span className="muted small">{definition.libelle}</span>
          </div>
        </div>
        <nav aria-label="Menu principal">
          {definition.menu.map((item) => (
            <NavLink key={item.path} to={`/${item.path}`} end className={({ isActive }) => (isActive ? 'nav-item active' : 'nav-item')}>
              <item.icon size={18} aria-hidden />
              <span>{item.label}</span>
            </NavLink>
          ))}
        </nav>
        {!definition.supports.includes('pc') && (
          <p className="sidebar-note small">Rôle prévu sur mobile : cette vue de bureau sert à l’assistance et aux démonstrations.</p>
        )}
      </aside>

      <div className="main" ref={principal}>
        <header className="appbar" ref={barre}>
          <div className="appbar-selects">
            <label className="select">
              <span className="small muted">École</span>
              <select value={ecole.id} onChange={(e) => changer(e.target.value, role)}>
                {utilisateur.rattachements.map((r) => (
                  <option key={r.ecole.id} value={r.ecole.id}>
                    {r.ecole.nom}
                  </option>
                ))}
              </select>
            </label>
            <label className="select">
              <span className="small muted">Rôle</span>
              <select value={role} onChange={(e) => changer(ecole.id, e.target.value as Role)}>
                {ORDRE_ROLES.filter((r) => rolesDisponibles.includes(r)).map((r) => (
                  <option key={r} value={r}>
                    {ROLES[r].libelle}
                  </option>
                ))}
              </select>
            </label>
          </div>
          <div className="appbar-actions">
            {MODE_DEMO && <span className="pill">Données de démonstration</span>}
            {enAttente > 0 && (
              <button className="pill pill-sync" onClick={() => naviguer('/synchronisation')} title="Actions en attente de synchronisation">
                <CloudUpload size={14} aria-hidden /> {enAttente} en attente
              </button>
            )}
            <button className="icon-btn icon-badge" aria-label={`Notifications, ${nonLues} non lues`} title="Notifications" onClick={() => naviguer('/notifications')}>
              <Bell size={18} />
              {nonLues > 0 && <span className="dot">{nonLues}</span>}
            </button>
            <button className="icon-btn" onClick={basculer} aria-label="Changer de thème" title={mode === 'clair' ? 'Thème sombre' : 'Thème clair'}>
              {mode === 'clair' ? <Moon size={18} /> : <Sun size={18} />}
            </button>
            <div className="menu-wrap">
              <button className="avatar avatar-btn" aria-label="Menu du compte" aria-expanded={menu} onClick={() => setMenu(!menu)}>
                {utilisateur.nom.slice(0, 1)}
              </button>
              {menu && (
                <div className="menu" role="menu" onMouseLeave={() => setMenu(false)}>
                  {(
                    [
                      ['/compte', 'Mon compte', UserRound],
                      ['/synchronisation', 'Synchronisation', CloudUpload],
                      ['/verifier', 'Vérifier un reçu ou un document', ScanLine],
                      ['/connexion', 'Se déconnecter', LogOut],
                    ] as const
                  ).map(([chemin, libelle, Icone]) => (
                    <button
                      key={chemin}
                      role="menuitem"
                      onClick={() => {
                        setMenu(false);
                        if (chemin === '/connexion') deconnecter();
                        naviguer(chemin);
                      }}
                    >
                      <Icone size={16} aria-hidden /> {libelle}
                    </button>
                  ))}
                </div>
              )}
            </div>
          </div>
        </header>
        <main className="content">
          <MiseAJour />
          <ErreurEcran cle={pathname}>
            {/* Une page par adresse : fondu à chaque changement. */}
            <div className="page" key={pathname}>
              <Outlet />
            </div>
          </ErreurEcran>
        </main>
      </div>
    </div>
  );
}

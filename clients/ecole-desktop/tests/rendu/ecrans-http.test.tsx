import { act, Component, type ReactNode } from 'react';
import { createRoot } from 'react-dom/client';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { beforeAll, describe, expect, it, vi } from 'vitest';

const session = vi.hoisted(() => ({ role: 'fondateur' }));

// Session http simulée : une école réelle, sans aucune donnée chargée.
vi.mock('../../src/session/SessionContext', async () => {
  const { creerApi } = await import('../../src/api/client');
  const api = creerApi();
  const ecole = { id: 'ecole-reelle', nom: 'École réelle', ville: '' };
  return {
    SessionProvider: ({ children }: { children: ReactNode }) => children,
    useSession: () => ({
      api,
      compte: { id: 'u1', nom: 'Utilisateur', telephone: '', poste: '', statut: 'actif', rattachements: [{ ecoleId: ecole.id, roles: [session.role] }], creePar: '', creeLe: '' },
      utilisateur: { nom: 'Utilisateur', rattachements: [{ ecole, roles: [session.role] }] },
      ecole,
      ecoleBloquee: false,
      role: session.role,
      rolesDisponibles: [session.role],
      choisir: () => undefined,
      connecter: () => undefined,
      deconnecter: () => undefined,
    }),
  };
});

const { MODE_DEMO } = await import('../../src/api/client');
const { viderDonneesDemo } = await import('../../src/api/http/synchro/viderDemo');
const { TABLEAUX_DE_BORD } = await import('../../src/dashboards');
const { autorise } = await import('../../src/ecrans/acces');
const { ROUTES } = await import('../../src/ecrans/registre');
const { ORDRE_ROLES } = await import('../../src/domain/roles');
const { ThemeProvider } = await import('../../src/session/Theme');

class Capture extends Component<{ surErreur: (e: Error) => void; children: ReactNode }, { erreur: boolean }> {
  state = { erreur: false };
  static getDerivedStateFromError() {
    return { erreur: true };
  }
  componentDidCatch(e: Error) {
    this.props.surErreur(e);
  }
  render() {
    return this.state.erreur ? null : this.props.children;
  }
}

/** Rend l'écran puis ouvre chacun de ses onglets ; renvoie la première erreur et l'onglet en cause. */
async function rendre(chemin: string, motif: string, element: ReactNode): Promise<string | null> {
  let erreur: string | null = null;
  const conteneur = document.createElement('div');
  const racine = createRoot(conteneur);
  await act(async () => {
    racine.render(
      <ThemeProvider>
        <Capture surErreur={(e) => (erreur = e.message)}>
          <MemoryRouter initialEntries={[chemin]}>
            <Routes>
              <Route path={motif} element={element} />
            </Routes>
          </MemoryRouter>
        </Capture>
      </ThemeProvider>,
    );
  });
  const libelles = [...conteneur.querySelectorAll<HTMLButtonElement>('[role="tab"]')].map((o) => o.textContent ?? '');
  for (const libelle of libelles) {
    if (erreur) break;
    const onglet = [...conteneur.querySelectorAll<HTMLButtonElement>('[role="tab"]')].find((o) => o.textContent === libelle);
    if (!onglet) continue;
    await act(async () => onglet.click());
    if (erreur) erreur = `onglet « ${libelle.replace(/\d+$/, '').trim()} » : ${erreur}`;
  }
  await act(async () => racine.unmount());
  return erreur;
}

beforeAll(() => {
  viderDonneesDemo();
  // Passerelle injoignable : les écrans qui appellent le serveur doivent l'afficher, pas planter.
  globalThis.fetch = vi.fn(async () => new Response(JSON.stringify({ title: 'Hors ligne' }), { status: 503, headers: { 'Content-Type': 'application/json' } }));
  vi.spyOn(console, 'error').mockImplementation(() => undefined);
  (globalThis as { IS_REACT_ACT_ENVIRONMENT?: boolean }).IS_REACT_ACT_ENVIRONMENT = true;
});

describe('Mode http, données vides', () => {
  it('est bien en mode http', () => {
    expect(MODE_DEMO).toBe(false);
  });

  it.each(ORDRE_ROLES)('aucun écran ne plante pour le rôle %s', async (role) => {
    session.role = role;
    const echecs: string[] = [];
    const Tableau = TABLEAUX_DE_BORD[role];
    const e = await rendre('/', '/', <Tableau />);
    if (e) echecs.push(`tableau de bord : ${e}`);
    for (const r of ROUTES.filter((x) => autorise(role, x.chemin))) {
      const chemin = `/${r.chemin.replace(/:\w+/g, 'inconnu')}`;
      const erreur = await rendre(chemin, `/${r.chemin}`, r.element);
      if (erreur) echecs.push(`${chemin} : ${erreur}`);
    }
    if (process.env.RENDU_JOURNAL) (await import('node:fs')).appendFileSync(process.env.RENDU_JOURNAL, echecs.map((x) => `${role}\t${x}\n`).join(''));
    expect(echecs, echecs.join('\n')).toEqual([]);
  });
});

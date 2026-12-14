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

// Réponses de la prod locale (Calavi), anonymisées par tests/rendu/anonymiser.mjs, rejouées sans réseau.
const { readFileSync, existsSync } = await import('node:fs');
const lire = (nom: string) => readFileSync(`tests/rendu/donnees/${nom}.json`, 'utf8');
const { chargerScolarite, chargerInscriptions } = await import('../../src/api/http/synchro/scolarite');
const { chargerFinance } = await import('../../src/api/http/synchro/finance');
const { chargerRh } = await import('../../src/api/http/synchro/rh');
const { chargerCommunication } = await import('../../src/api/http/synchro/communication');
const { chargerEvaluation } = await import('../../src/api/http/synchro/evaluation');
const { chargerVieScolaire } = await import('../../src/api/http/synchro/vieScolaire');
const { evaluation } = await import('../../src/demo/evaluation');
const { vieScolaire } = await import('../../src/demo/vieScolaire');
const { scolarite } = await import('../../src/demo/scolarite');
const { finance } = await import('../../src/demo/finance');
const { rh } = await import('../../src/demo/rh');

const FICHIERS: Array<[RegExp, string]> = [
  [/annees-scolaires$/, 'annees'],
  [/scolarite\/v1\/classes$/, 'classes'],
  [/scolarite\/v1\/inscriptions$/, 'inscriptions'],
  [/scolarite\/v1\/eleves\/[\w-]+$/, 'fiche'],
  [/grilles-tarifaires$/, 'grilles'],
  [/finance\/v1\/echeances$/, 'echeances'],
  [/finance\/v1\/recus$/, 'recus'],
  [/finance\/v1\/depenses$/, 'depenses'],
  [/caisses\/sessions\/courante$/, 'session'],
  [/personnel\/dossiers$/, 'dossiers'],
  [/rh\/v1\/conges$/, 'conges'],
  [/periodes-paie$/, 'periodes'],
  [/feuilles-heures$/, 'feuilles'],
  [/rh\/v1\/affectations$/, 'affectations'],
  [/communication\/v1\/modeles$/, 'modeles'],
  [/communication\/v1\/annonces$/, 'annonces'],
  [/communication\/v1\/rendez-vous$/, 'rendez-vous'],
  [/communication\/v1\/conversations$/, 'conversations'],
  [/plateforme\/v1\/consommation$/, 'consommation'],
  [/plans-evaluation$/, 'plans'],
  [/evaluation\/v1\/evaluations$/, 'evaluations'],
  [/demandes-modification$/, 'demandes'],
  [/bulletins\/etat$/, 'bulletins'],
  [/vie-scolaire\/v1\/creneaux$/, 'creneaux'],
  [/vie-scolaire\/v1\/cahier-de-textes$/, 'cahier'],
  [/evaluation\/v1\/conseils-de-classe$/, 'conseils'],
  [/evaluation\/v1\/classes\/[\w-]+\/periodes\/[\w-]+\/appreciations$/, 'appreciations'],
  [/vie-scolaire\/v1\/seances$/, 'seances'],
  [/vie-scolaire\/v1\/absences$/, 'absences'],
  [/vie-scolaire\/v1\/incidents$/, 'incidents'],
  [/vie-scolaire\/v1\/sanctions$/, 'sanctions'],
];

const appels: string[] = [];
async function repondre(entree: RequestInfo | URL, init?: RequestInit) {
  const url = new URL(String(entree), 'http://passerelle');
  appels.push(`${init?.method ?? 'GET'} ${url.pathname}`);
  if ((init?.method ?? 'GET') !== 'GET') return new Response('{}', { status: 200 });
  if (/scolarite\/v1\/eleves$/.test(url.pathname)) {
    const page = url.searchParams.get('page') ?? '1';
    const nom = existsSync(`tests/rendu/donnees/eleves-${page}.json`) ? `eleves-${page}` : 'eleves-4';
    return new Response(page > '4' ? '[]' : lire(nom), { status: 200, headers: { 'X-Total-Count': '631' } });
  }
  const trouve = FICHIERS.find(([motif]) => motif.test(url.pathname));
  return trouve ? new Response(lire(trouve[1]), { status: 200 }) : new Response(JSON.stringify({ title: 'Introuvable' }), { status: 404 });
}

const INSCRIPTIONS = new Set(['fondateur', 'directeur', 'censeur', 'secretaire', 'caissier', 'comptable']);
const PERSONNEL = new Set(['fondateur', 'directeur', 'censeur', 'secretaire', 'caissier', 'comptable', 'enseignant', 'surveillant']);

beforeAll(() => {
  Element.prototype.scrollIntoView = () => undefined;
  globalThis.fetch = vi.fn(repondre) as typeof fetch;
  vi.spyOn(console, 'error').mockImplementation(() => undefined);
  (globalThis as { IS_REACT_ACT_ENVIRONMENT?: boolean }).IS_REACT_ACT_ENVIRONMENT = true;
});

/** Identifiants réels pour les routes à paramètre. */
function cheminReel(chemin: string) {
  const sco = scolarite.lire();
  const fin = finance.lire();
  const r = rh.lire();
  const ids: Record<string, string | undefined> = {
    'eleves/:id': sco.eleves[0]?.id,
    'eleves/:id/modifier': sco.eleves[0]?.id,
    'classes/:id': sco.classes[0]?.id,
    'inscriptions/:id': sco.inscriptions[0]?.id,
    'caisse/recu/:numero': fin.recus[0]?.numero,
    'finance/recu/:numero': fin.recus[0]?.numero,
    'grilles/:id': fin.grilles[0]?.id,
    'finance/grilles/:id': fin.grilles[0]?.id,
    'impayes/:classeId': sco.classes[0]?.id,
    'finance/impayes/:classeId': sco.classes[0]?.id,
    'impayes/eleve/:id': sco.eleves[0]?.id,
    'personnel/:id': r.employes[0]?.id,
    'paie/:id': r.periodes[0]?.id,
    'notes/bulletins/:classeId': sco.classes[0]?.id,
    'conseils/:classeId': sco.classes[0]?.id,
    'notes/:id': evaluation.lire().evaluations[0]?.id,
    'appel/:id': vieScolaire.lire().seances[0]?.id,
  };
  return `/${chemin.replace(/:\w+/, ids[chemin] ?? 'inconnu').replace(/:\w+/g, 'inconnu')}`;
}

describe('Mode http, données de la prod locale (anonymisées)', () => {
  it('charge annonces, rendez-vous et conversations', async () => {
    const { communication } = await import('../../src/demo/communication');
    session.role = 'directeur';
    viderDonneesDemo();
    await chargerScolarite();
    await chargerCommunication('directeur');
    const c = communication.lire();
    expect(c.annonces.map((x) => x.public)).toEqual(['Une classe', 'Le personnel', 'Toute l’école']);
    expect(c.annonces[0]?.classe).toBe('Tle D');
    expect(c.rendezVous.map((x) => x.statut)).toEqual(['demande', 'refuse']);
    expect(c.conversations[0]?.nonLus).toBe(1);
  });

  it('est bien en mode http', () => {
    expect(MODE_DEMO).toBe(false);
  });

  it.each(ORDRE_ROLES)('aucun écran ne plante pour le rôle %s', async (role) => {
    session.role = role;
    viderDonneesDemo();
    if (PERSONNEL.has(role)) {
      await chargerScolarite();
      await Promise.all([INSCRIPTIONS.has(role) ? chargerInscriptions() : null, chargerFinance(role), chargerRh(role), chargerCommunication(role)]);
      await Promise.all([chargerEvaluation(role), chargerVieScolaire(role)]);
    }
    const echecs: string[] = [];
    const Tableau = TABLEAUX_DE_BORD[role];
    const e = await rendre('/', '/', <Tableau />);
    if (e) echecs.push(`tableau de bord : ${e}`);
    for (const r of ROUTES.filter((x) => autorise(role, x.chemin))) {
      const chemin = cheminReel(r.chemin);
      const erreur = await rendre(chemin, `/${r.chemin}`, r.element);
      if (erreur) echecs.push(`${chemin.replace(/[0-9a-f]{8}-[0-9a-f-]{27}/g, '{id}')} : ${erreur}`);
    }
    if (process.env.RENDU_JOURNAL) (await import('node:fs')).appendFileSync(process.env.RENDU_JOURNAL, echecs.map((x) => `${role}\t${x}\n`).join(''));
    expect(echecs, echecs.join('\n')).toEqual([]);
  });
});

import { act, Component, type ReactNode } from 'react';
import { createRoot } from 'react-dom/client';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { beforeAll, describe, expect, it, vi } from 'vitest';

const session = vi.hoisted(() => {
  // Jeton (non signé) d'un parent de trois enfants : seule la charge utile est lue par le client.
  const enfants = ['01a27146-59f5-7a91-8de1-bdc13467edd7', '01a27144-7ddb-7a4a-b432-cc1a2c56decd', '01a27143-7b82-79b7-96b6-f36f254255f9'];
  const jeton = (eleve: string | string[]) => `x.${btoa(JSON.stringify({ eleve })).replace(/=+$/, '')}.y`;
  const ouverte = (eleve: string | string[]) => ({ sessionId: 's', jetonAcces: jeton(eleve), accesExpireLe: '2099-01-01T00:00:00Z', jetonRafraichissement: 'r', sessionExpireLe: '2099-01-01T00:00:00Z', ecoleId: 'e', roles: [] });
  return { role: 'parent', enfants, ouverte };
});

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


const { readFileSync, existsSync } = await import('node:fs');
/** Prénoms (anonymisés) d'un enfant, d'après sa fiche. */
const prenomsDe = (id: string) => (JSON.parse(readFileSync(`tests/rendu/donnees/famille/fiche-${id}.json`, 'utf8')) as { prenoms: string }).prenoms;
const { chargerFamille, familleHttp } = await import('../../src/api/http/synchro/famille');
const { chargerCommunication } = await import('../../src/api/http/synchro/communication');
const { auth } = await import('../../src/api/http/authentification');
const { evaluation } = await import('../../src/demo/evaluation');
const { vieScolaire } = await import('../../src/demo/vieScolaire');
const { scolarite, ENFANTS_DEMO } = await import('../../src/demo/scolarite');
const { finance } = await import('../../src/demo/finance');
const { communication } = await import('../../src/demo/communication');
const { administratif } = await import('../../src/demo/administratif');

// Réponses de la prod locale (un parent de trois enfants, un élève), anonymisées par tests/rendu/anonymiser.mjs, rejouées sans réseau.
const dossier = () => (session.role === 'eleve' ? 'eleve' : 'famille');
const court = (id: string) => (session.role === 'eleve' ? '' : `-${id.slice(0, 8)}`);
const FICHIERS: Array<[RegExp, (m: RegExpMatchArray) => string]> = [
  [/annees-scolaires$/, () => 'annees'],
  [/scolarite\/v1\/classes$/, () => 'classes'],
  [/scolarite\/v1\/eleves\/([\w-]+)$/, (m) => (session.role === 'eleve' ? (m[1] === session.enfants[1] ? 'fiche' : 'autre') : `fiche-${m[1]}`)],
  [/plans-evaluation$/, () => 'plans'],
  [/evaluation\/v1\/eleves\/([\w-]+)\/notes$/, (m) => `notes${court(m[1])}`],
  [/evaluation\/v1\/eleves\/([\w-]+)\/bulletins\/[\w-]+$/, (m) => `bulletin${court(m[1])}`],
  [/vie-scolaire\/v1\/eleves\/([\w-]+)\/absences$/, (m) => `absences${court(m[1])}`],
  [/vie-scolaire\/v1\/devoirs$/, () => ''],
  [/emploi-du-temps$/, () => 'edt'],
  [/finance\/v1\/eleves\/([\w-]+)\/solde$/, (m) => `solde${court(m[1])}`],
  [/communication\/v1\/annonces$/, () => 'annonces'],
  [/communication\/v1\/rendez-vous$/, () => 'rendez-vous'],
  [/communication\/v1\/conversations$/, () => 'conversations'],
  [/finance\/v1\/eleves\/([\w-]+)\/recus$/, (m) => `recus${court(m[1])}`],
  [/administratif\/v1\/eleves\/([\w-]+)\/documents$/, (m) => `documents${court(m[1])}`],
  [/identite\/v1\/utilisateurs\/interlocuteurs$/, () => 'interlocuteurs'],
];

const appels: string[] = [];
async function repondre(entree: RequestInfo | URL, init?: RequestInit) {
  const url = new URL(String(entree), 'http://passerelle');
  const methode = init?.method ?? 'GET';
  appels.push(`${methode} ${url.pathname}${init?.body instanceof FormData ? ' (formulaire)' : ''}`);
  // Connexion par code SMS : le jeton porte les élèves du compte.
  if (url.pathname.endsWith('/auth/otp/verification')) return new Response(JSON.stringify(session.ouverte(session.role === 'eleve' ? session.enfants[1] : session.enfants)), { status: 200 });
  if (url.pathname.endsWith('/paiements/mobile-money')) return new Response(JSON.stringify('paiement-1'), { status: 202 });
  if (url.pathname.endsWith('/paiements/paiement-1')) return new Response(JSON.stringify({ statut: 'Confirme', numeroRecu: 'REC-MM-2026-000009' }), { status: 200 });
  if (methode !== 'GET') return new Response(null, { status: 204 });
  if (/scolarite\/v1\/transferts$/.test(url.pathname)) return new Response('[]', { status: 200 });
  if (url.pathname.endsWith('/finance/v1/moyens-paiement'))
    return new Response(JSON.stringify([{ operateur: 'Mtn', ouvertParents: true, ouvertCaisse: true, tauxFrais: 1.5, fraisAuParent: true }, { operateur: 'Moov', ouvertParents: false, ouvertCaisse: true, tauxFrais: 0, fraisAuParent: false }]), { status: 200 });
  if (/scolarite\/v1\/transferts\/ecoles$/.test(url.pathname)) return new Response(JSON.stringify([{ id: 'e-cotonou', nom: 'CS Les Lauriers Cotonou', memeGroupe: true }]), { status: 200 });
  const trouve = FICHIERS.map(([motif, nom]) => [url.pathname.match(motif), nom] as const).find(([m]) => m);
  let nom = trouve ? trouve[1](trouve[0]!) : '';
  if (/devoirs$/.test(url.pathname)) nom = `devoirs${court(url.searchParams.get('eleveId') ?? '')}`;
  if (/emploi-du-temps$/.test(url.pathname) && url.searchParams.get('classeId') !== JSON.parse(readFileSync('tests/rendu/donnees/eleve/edt.json', 'utf8')).classeId) nom = '';
  const fichier = `tests/rendu/donnees/${dossier()}/${nom}.json`;
  if (!nom || !existsSync(fichier)) return new Response(JSON.stringify({ title: 'Introuvable', status: 404 }), { status: 404 });
  const texte = readFileSync(fichier, 'utf8');
  const statut = (JSON.parse(texte) as { status?: number }).status;
  return new Response(texte, { status: typeof statut === 'number' ? statut : 200 });
}

beforeAll(() => {
  Element.prototype.scrollIntoView = () => undefined;
  globalThis.fetch = vi.fn(repondre) as typeof fetch;
  vi.spyOn(console, 'error').mockImplementation(() => undefined);
  (globalThis as { IS_REACT_ACT_ENVIRONMENT?: boolean }).IS_REACT_ACT_ENVIRONMENT = true;
});

async function charger(role: 'parent' | 'eleve') {
  session.role = role;
  await auth.verifierOtp('demande', 'code');
  viderDonneesDemo();
  await chargerFamille(role);
  await chargerCommunication(role);
}

/** Identifiants réels pour les routes à paramètre. */
function cheminReel(chemin: string) {
  const ids: Record<string, string | undefined> = { 'enfants/:id': ENFANTS_DEMO[0], 'bulletins/:eleveId': ENFANTS_DEMO[0] };
  return `/${chemin.replace(/:\w+/, ids[chemin] ?? 'inconnu').replace(/:\w+/g, 'inconnu')}`;
}

describe('Mode http, comptes famille (données anonymisées)', () => {
  it('est bien en mode http', () => {
    expect(MODE_DEMO).toBe(false);
  });

  it('le parent charge ses trois enfants, leurs notes, absences et soldes', async () => {
    await charger('parent');
    expect(ENFANTS_DEMO).toEqual(session.enfants);
    const sco = scolarite.lire();
    expect(sco.eleves.map((e) => e.prenoms).sort()).toEqual(session.enfants.map(prenomsDe).sort());
    expect(sco.eleves.every((e) => e.classeId)).toBe(true);
    expect(evaluation.lire().evaluations.length).toBeGreaterThan(40);
    expect(evaluation.lire().plans.length).toBeGreaterThan(0);
    expect(vieScolaire.lire().absences.length).toBeGreaterThan(0);
    expect(Object.keys(finance.lire().echeancesApi)).toHaveLength(3);
    expect(vieScolaire.lire().cours.length).toBe(23);
    expect(communication.lire().annonces.map((a) => a.titre)).toEqual(['Fêtes de fin d’année']);
    expect(finance.lire().recus.map((r) => r.numero)).toContain('REC-MM-2026-000001');
    expect(administratif.lire().registre.map((d) => d.type)).toEqual(['Certificat de scolarité']);
    expect(administratif.lire().registre[0].id).toBeTruthy();
    expect(evaluation.lire().bulletinsServeur[session.enfants[1]]?.rang).toBeGreaterThan(0);
    expect(communication.lire().rendezVous.map((r) => r.statut)).toEqual(['demande']);
  });

  it('le paiement Mobile Money suit le serveur jusqu’au reçu', async () => {
    await charger('parent');
    appels.length = 0;
    const r = await familleHttp.payer(session.enfants[0], 5000, 'mtn-momo', '+229 01 97 12 34 56');
    expect(r).toEqual({ reussi: true, recu: 'REC-MM-2026-000009' });
    expect(appels[0]).toBe('POST /api/finance/v1/paiements/mobile-money');
  });

  it('la demande de rendez-vous et de document partent au serveur', async () => {
    await charger('parent');
    appels.length = 0;
    const { communicationHttp } = await import('../../src/api/http/synchro/communication');
    const personnel = await communicationHttp.interlocuteurs();
    expect(personnel[0].role).toBe('directeur');
    await communicationHttp.demanderRdv(personnel[0].id, 'Point', '2026-12-16T15:00', session.enfants[1]);
    await familleHttp.demanderDocument(session.enfants[1], 'Certificat de scolarité');
    expect(appels.filter((a) => a.startsWith('POST'))).toEqual(['POST /api/communication/v1/rendez-vous', 'POST /api/administratif/v1/demandes-documents']);
  });

  it('le justificatif part en formulaire, une fois par séance manquée', async () => {
    await charger('parent');
    const absence = vieScolaire.lire().absences.find((a) => a.justification === 'non-justifiee')!;
    const seances = vieScolaire.lire().absenceIds[absence.id] ?? [absence.id];
    appels.length = 0;
    await familleHttp.justifierAbsence(absence.id, 'Maladie');
    expect(appels.filter((a) => a.startsWith('POST'))).toEqual(seances.map((id) => `POST /api/vie-scolaire/v1/absences/${id}/justificatifs (formulaire)`));
  });

  it('l’élève ne charge que lui-même, sans solde', async () => {
    await charger('eleve');
    expect(ENFANTS_DEMO).toEqual([session.enfants[1]]);
    expect(scolarite.lire().eleves.map((e) => e.prenoms)).toEqual([prenomsDe(session.enfants[1])]);
    expect(Object.keys(finance.lire().echeancesApi)).toHaveLength(0);
    expect(evaluation.lire().evaluations.length).toBeGreaterThan(0);
  });

  it('les écrans famille montrent les vraies données', async () => {
    await charger('parent');
    const texte = async (chemin: string, requete = '') => {
      const route = ROUTES.find((r) => r.chemin === chemin)!;
      const conteneur = document.createElement('div');
      const racine = createRoot(conteneur);
      await act(async () => racine.render(<ThemeProvider><MemoryRouter initialEntries={[`/${chemin}${requete}`]}><Routes><Route path={`/${chemin}`} element={route.element} /></Routes></MemoryRouter></ThemeProvider>));
      const t = conteneur.textContent ?? '';
      await act(async () => racine.unmount());
      return t;
    };
    expect(await texte('enfants')).toContain(prenomsDe(session.enfants[0]));
    expect(await texte('notes')).toContain('Moyenne générale');
    expect(await texte('absences')).toContain('Non justifiée');
    expect(await texte('paiements')).toContain('Reste à payer');
    expect(await texte('paiements')).toContain('REC-MM-2026-000001');
    expect(await texte('documents')).toContain('Certificat de scolarité');
    expect(await texte('bulletins', `?enfant=${session.enfants[1]}`)).toContain('Voir le bulletin');
  });

  it.each(['parent', 'eleve'] as const)('aucun écran ne plante pour le rôle %s', async (role) => {
    await charger(role);
    const echecs: string[] = [];
    const Tableau = TABLEAUX_DE_BORD[role];
    const e = await rendre('/', '/', <Tableau />);
    if (e) echecs.push(`tableau de bord : ${e}`);
    for (const r of ROUTES.filter((x) => autorise(role, x.chemin))) {
      const chemin = cheminReel(r.chemin);
      const erreur = await rendre(chemin, `/${r.chemin}`, r.element);
      if (erreur) echecs.push(`${chemin.replace(/[0-9a-f]{8}-[0-9a-f-]{27}/g, '{id}')} : ${erreur}`);
    }
    expect(echecs, echecs.join('\n')).toEqual([]);
  });
});

import { ErreurApi, lireErreur } from './erreurs';
import { appeler } from './reseau';

/** Session ouverte par Identité (connexion par e-mail ou OTP, puis choix de l'école). */
export interface SessionOuverte {
  sessionId: string;
  jetonAcces: string;
  accesExpireLe: string;
  jetonRafraichissement: string;
  sessionExpireLe: string;
  ecoleId: string | null;
  roles: string[];
}

/** Une école où l'utilisateur a des rôles (GET /api/identite/v1/moi/contextes). */
export interface Contexte {
  ecoleId: string;
  ecole: string;
  ecoleActive: boolean;
  roles: string[];
}

export interface Identifiant {
  id: string;
  nom: string;
}

const CLE = 'ecole.auth';
const CLE_APPAREIL = 'ecole.appareil';
const IDENTITE = '/api/identite/v1';

/** Vide : même origine (proxy de Vite en développement). */
export const BASE_URL = (import.meta.env.VITE_API_BASE_URL ?? '').replace(/\/$/, '');

let courante: SessionOuverte | null = lire();
let renouvellement: Promise<SessionOuverte | null> | null = null;
const abonnes = new Set<() => void>();

function lire(): SessionOuverte | null {
  try {
    const v = localStorage.getItem(CLE);
    return v ? (JSON.parse(v) as SessionOuverte) : null;
  } catch {
    return null;
  }
}

function memoriser(session: SessionOuverte | null) {
  courante = session;
  try {
    if (session) localStorage.setItem(CLE, JSON.stringify(session));
    else localStorage.removeItem(CLE);
  } catch {
    // Stockage indisponible : la session reste en mémoire.
  }
  abonnes.forEach((a) => a());
}

/** Élèves du jeton (claim « eleve ») : les enfants d'un parent, ou l'élève lui-même. Affichage seulement : le serveur contrôle la portée. */
export function elevesDuJeton(): string[] {
  const charge = courante?.jetonAcces.split('.')[1];
  if (!charge) return [];
  try {
    const json = JSON.parse(decodeURIComponent(escape(atob(charge.replace(/-/g, '+').replace(/_/g, '/'))))) as { eleve?: string | string[] };
    return json.eleve === undefined ? [] : Array.isArray(json.eleve) ? json.eleve : [json.eleve];
  } catch {
    return [];
  }
}

/** Identifiant stable du poste, lié aux sessions côté Identité. */
function appareil(): string {
  try {
    let id = localStorage.getItem(CLE_APPAREIL);
    if (!id) {
      id = crypto.randomUUID();
      localStorage.setItem(CLE_APPAREIL, id);
    }
    return id;
  } catch {
    return 'poste-ecole';
  }
}

async function poster<T>(chemin: string, corps: unknown): Promise<T> {
  const reponse = await appeler(`${BASE_URL}${IDENTITE}${chemin}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
    body: JSON.stringify(corps),
  });
  if (!reponse.ok) throw await lireErreur(reponse, chemin);
  const texte = await reponse.text();
  return (texte ? JSON.parse(texte) : undefined) as T;
}

export const auth = {
  session: () => courante,
  abonner(rappel: () => void) {
    abonnes.add(rappel);
    return () => abonnes.delete(rappel);
  },

  /** Contenu du jeton (sub, name) : affichage seulement, la vérification est faite par les services. */
  identifiant(): Identifiant | null {
    if (!courante) return null;
    try {
      const charge = JSON.parse(atob(courante.jetonAcces.split('.')[1].replace(/-/g, '+').replace(/_/g, '/'))) as { sub?: string; name?: string };
      return { id: charge.sub ?? '', nom: charge.name ?? '' };
    } catch {
      return null;
    }
  },

  async connexionEmail(email: string, motDePasse: string) {
    memoriser(await poster<SessionOuverte>('/auth/connexion', { email, motDePasse, appareilId: appareil(), appareilLibelle: 'Poste de travail' }));
  },

  demanderOtp: (telephone: string) => poster<{ demandeId: string; expireLe: string }>('/auth/otp', { telephone }),

  /** Mot de passe oublié : un code part par e-mail (la réponse ne dit pas si l'adresse a un compte). */
  demanderReinitialisation: (email: string) => poster<{ demandeId: string; expireLe: string }>('/auth/mot-de-passe/oubli', { email }),

  choisirNouveauMotDePasse: (demandeId: string, code: string, nouveauMotDePasse: string) =>
    poster<void>('/auth/mot-de-passe/nouveau', { demandeId, code, nouveauMotDePasse }),

  async verifierOtp(demandeId: string, code: string) {
    memoriser(await poster<SessionOuverte>('/auth/otp/verification', { demandeId, code, appareilId: appareil(), appareilLibelle: 'Poste de travail' }));
  },

  /** Nouveau jeton, placé dans l'école demandée (ou gardant l'école courante). */
  async renouveler(ecoleId?: string | null): Promise<SessionOuverte | null> {
    const actuelle = courante;
    if (!actuelle) return null;
    if (!renouvellement) {
      renouvellement = poster<SessionOuverte>('/auth/jetons/rafraichissement', {
        sessionId: actuelle.sessionId,
        jetonRafraichissement: actuelle.jetonRafraichissement,
        ecoleId: ecoleId === undefined ? actuelle.ecoleId : ecoleId,
      })
        .then((s) => {
          memoriser(s);
          return s;
        })
        .catch((e: unknown) => {
          if (e instanceof ErreurApi && (e.statut === 401 || e.statut === 403 || e.statut === 404)) memoriser(null);
          throw e;
        })
        .finally(() => {
          renouvellement = null;
        });
    }
    return renouvellement;
  },

  /** Jeton d'accès encore valable une minute au moins, renouvelé sinon. */
  async jeton(): Promise<string | null> {
    if (!courante) return null;
    if (new Date(courante.accesExpireLe).getTime() - Date.now() > 60_000) return courante.jetonAcces;
    return (await auth.renouveler())?.jetonAcces ?? null;
  },

  async deconnexion() {
    const actuelle = courante;
    memoriser(null);
    if (!actuelle) return;
    try {
      await fetch(`${BASE_URL}${IDENTITE}/sessions/${actuelle.sessionId}`, { method: 'DELETE', headers: { Authorization: `Bearer ${actuelle.jetonAcces}` } });
    } catch {
      // Hors ligne : la session expirera d'elle-même.
    }
  },
};

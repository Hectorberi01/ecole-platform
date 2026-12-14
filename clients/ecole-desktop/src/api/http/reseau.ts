import { ErreurApi } from './erreurs';
import { creerStore } from '../../demo/store';

/** Le serveur n'a pas répondu (réseau coupé, passerelle arrêtée) : statut 0, message lisible. */
export class ErreurReseau extends ErreurApi {
  constructor() {
    super(0, 'Pas de connexion au serveur. Vérifiez votre réseau : nouvelle tentative automatique.', 'reseau.injoignable');
  }
}

export const estErreurReseau = (e: unknown) => e instanceof ErreurReseau;

/**
 * État de la connexion : joignable, ou en panne avec la prochaine tentative.
 * retours : incrémenté à chaque retour de la connexion (les écrans en erreur se rechargent).
 */
export const reseau = creerStore({ joignable: true, prochaineTentative: null as number | null, retours: 0 });

const DELAIS = [3000, 5000, 10000, 20000, 30000];
let essai = 0;
let minuterie: number | undefined;
let sonde: (() => Promise<boolean>) | null = null;

function planifier() {
  window.clearTimeout(minuterie);
  const delai = DELAIS[Math.min(essai, DELAIS.length - 1)];
  reseau.modifier((s) => ({ ...s, prochaineTentative: Date.now() + delai }));
  minuterie = window.setTimeout(() => void verifier(), delai);
}

/** Interroge le serveur ; en cas d'échec, replanifie avec un délai croissant. */
export async function verifier() {
  window.clearTimeout(minuterie);
  const ok = navigator.onLine !== false && (await (sonde?.() ?? Promise.resolve(false)));
  if (ok) signalerRetour();
  else {
    essai++;
    planifier();
  }
}

export function signalerPanne() {
  if (!reseau.lire().joignable) return;
  essai = 0;
  reseau.modifier((s) => ({ ...s, joignable: false }));
  planifier();
}

export function signalerRetour() {
  if (reseau.lire().joignable) return;
  window.clearTimeout(minuterie);
  essai = 0;
  reseau.modifier((s) => ({ joignable: true, prochaineTentative: null, retours: s.retours + 1 }));
}

/** fetch suivi : une réponse (même en erreur) prouve que le serveur est joignable. */
export async function appeler(url: string, init: RequestInit): Promise<Response> {
  try {
    const reponse = await fetch(url, init);
    signalerRetour();
    return reponse;
  } catch (e) {
    if (e instanceof DOMException && e.name === 'AbortError') throw e;
    signalerPanne();
    throw new ErreurReseau();
  }
}

/** Branché au démarrage du mode http : ping de la passerelle et événements du système. */
export function surveillerReseau(baseUrl: string) {
  sonde = async () => {
    try {
      return (await fetch(`${baseUrl}/api/identite/v1/ping`, { cache: 'no-store' })).ok;
    } catch {
      return false;
    }
  };
  window.addEventListener('offline', signalerPanne);
  window.addEventListener('online', () => void verifier());
}

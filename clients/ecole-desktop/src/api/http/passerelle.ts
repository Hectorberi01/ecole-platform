import { auth, BASE_URL } from './authentification';
import { ErreurApi, lireErreur } from './erreurs';
import { appeler } from './reseau';

export interface OptionsAppel {
  /** Commandes rejouables (encaissement, saisie de notes, appel) : en-tête Idempotency-Key. */
  cleIdempotence?: string;
}

async function envoyer(methode: string, chemin: string, corps: unknown, options: OptionsAppel, renouvele = false): Promise<Response> {
  const headers: Record<string, string> = { Accept: 'application/json' };
  const jeton = await auth.jeton();
  if (jeton) headers.Authorization = `Bearer ${jeton}`;
  const formulaire = corps instanceof FormData;
  if (corps !== undefined && !formulaire) headers['Content-Type'] = 'application/json';
  if (options.cleIdempotence) headers['Idempotency-Key'] = options.cleIdempotence;

  const reponse = await appeler(`${BASE_URL}${chemin}`, { method: methode, headers, body: corps === undefined ? undefined : formulaire ? corps : JSON.stringify(corps) });
  if (reponse.status === 401 && !renouvele && auth.session()) {
    await auth.renouveler();
    return envoyer(methode, chemin, corps, options, true);
  }
  if (!reponse.ok) throw await lireErreur(reponse, chemin);
  return reponse;
}

async function json<T>(reponse: Response): Promise<T> {
  const texte = await reponse.text();
  return (texte ? JSON.parse(texte) : undefined) as T;
}

/** Appels authentifiés à la passerelle : jeton de l'école choisie, renouvelé au besoin. */
export const passerelle = {
  get: async <T>(chemin: string) => json<T>(await envoyer('GET', chemin, undefined, {})),
  post: async <T = void>(chemin: string, corps?: unknown, options: OptionsAppel = {}) => json<T>(await envoyer('POST', chemin, corps ?? {}, options)),
  /** Fichier (PDF) téléchargé avec le jeton. */
  fichier: async (chemin: string) => (await envoyer('GET', chemin, undefined, {})).blob(),
  /** Envoi multipart (pièce jointe). */
  formulaire: async <T = void>(chemin: string, corps: FormData) => json<T>(await envoyer('POST', chemin, corps, {})),
  put: async <T = void>(chemin: string, corps: unknown, options: OptionsAppel = {}) => json<T>(await envoyer('PUT', chemin, corps, options)),
  delete: async (chemin: string) => {
    await envoyer('DELETE', chemin, undefined, {});
  },

  /** Liste paginée : les éléments dans le corps, le total dans l'en-tête X-Total-Count. */
  async page<T>(chemin: string): Promise<{ elements: T[]; total: number }> {
    const reponse = await envoyer('GET', chemin, undefined, {});
    const elements = await json<T[]>(reponse);
    return { elements, total: Number(reponse.headers.get('X-Total-Count') ?? elements.length) };
  },
};

export { ErreurApi };

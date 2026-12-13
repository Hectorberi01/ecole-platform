/** Erreur renvoyée par la passerelle (ProblemDetails : title = message lisible, code = code métier). */
export class ErreurApi extends Error {
  constructor(
    readonly statut: number,
    message: string,
    readonly code?: string,
  ) {
    super(message);
  }
}

export async function lireErreur(reponse: Response, chemin: string): Promise<ErreurApi> {
  try {
    const p = (await reponse.json()) as { title?: string; detail?: string; code?: string };
    return new ErreurApi(reponse.status, p.detail ?? p.title ?? `Erreur ${reponse.status}`, p.code);
  } catch {
    return new ErreurApi(reponse.status, `Erreur ${reponse.status} sur ${chemin}`);
  }
}

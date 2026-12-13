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
  const texte = await reponse.text().catch(() => '');
  try {
    const p = JSON.parse(texte) as { title?: string; detail?: string; code?: string };
    if (p.detail || p.title) return new ErreurApi(reponse.status, p.detail ?? p.title!, p.code);
  } catch {
    // Corps non JSON (proxy, serveur intermédiaire) : affiché tel quel ci-dessous.
  }
  const extrait = texte.replace(/<[^>]+>/g, ' ').replace(/\s+/g, ' ').trim().slice(0, 160);
  return new ErreurApi(reponse.status, `Erreur ${reponse.status} sur ${chemin}${extrait ? ` : ${extrait}` : ''}`);
}

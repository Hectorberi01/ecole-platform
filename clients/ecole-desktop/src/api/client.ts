import type {
  AccueilCaissier,
  AccueilCenseur,
  AccueilComptable,
  AccueilEleve,
  AccueilEnseignant,
  AccueilParent,
  AccueilSecretaire,
  AccueilSurveillant,
  ComparaisonEcoles,
  IndicateursEcole,
  Periode,
  Utilisateur,
  VueAdminPlateforme,
} from './types';
import { DemoApi } from './demo';

export interface EcoleApi {
  moi(): Promise<Utilisateur>;
  tableauDeBord(ecoleIds: string[], periode: Periode): Promise<IndicateursEcole>;
  comparaisonEcoles(periode: Periode): Promise<ComparaisonEcoles>;
  accueilCenseur(ecoleId: string): Promise<AccueilCenseur>;
  accueilSecretaire(ecoleId: string): Promise<AccueilSecretaire>;
  accueilCaissier(ecoleId: string): Promise<AccueilCaissier>;
  accueilComptable(ecoleId: string): Promise<AccueilComptable>;
  accueilEnseignant(ecoleId: string): Promise<AccueilEnseignant>;
  accueilSurveillant(ecoleId: string): Promise<AccueilSurveillant>;
  accueilParent(): Promise<AccueilParent>;
  accueilEleve(): Promise<AccueilEleve>;
  vueAdminPlateforme(): Promise<VueAdminPlateforme>;
}

export class ApiError extends Error {
  constructor(
    readonly status: number,
    message: string,
  ) {
    super(message);
  }
}

/**
 * Appels à la passerelle. Reporting expose déjà tableau-de-bord et comparaison-ecoles ;
 * les routes "accueil" sont à créer côté services (une requête par rôle).
 */
export class HttpApi implements EcoleApi {
  constructor(
    private readonly baseUrl: string,
    private readonly jeton: () => string | null,
  ) {}

  private async get<T>(chemin: string, ecoleId?: string): Promise<T> {
    const headers: Record<string, string> = { Accept: 'application/json' };
    const jeton = this.jeton();
    if (jeton) headers.Authorization = `Bearer ${jeton}`;
    if (ecoleId) headers['X-Ecole-Id'] = ecoleId;

    const reponse = await fetch(`${this.baseUrl}${chemin}`, { headers });
    if (!reponse.ok) throw new ApiError(reponse.status, `${reponse.status} sur ${chemin}`);
    return (await reponse.json()) as T;
  }

  moi() {
    return this.get<Utilisateur>('/api/identite/v1/moi');
  }
  tableauDeBord(ecoleIds: string[], periode: Periode) {
    const qs = new URLSearchParams({ periode });
    ecoleIds.forEach((id) => qs.append('ecoleIds', id));
    return this.get<IndicateursEcole>(`/api/reporting/v1/tableau-de-bord?${qs}`, ecoleIds[0]);
  }
  comparaisonEcoles(periode: Periode) {
    return this.get<ComparaisonEcoles>(`/api/reporting/v1/comparaison-ecoles?periode=${periode}`);
  }
  accueilCenseur(ecoleId: string) {
    return this.get<AccueilCenseur>('/api/evaluations/v1/accueil/censeur', ecoleId);
  }
  accueilSecretaire(ecoleId: string) {
    return this.get<AccueilSecretaire>('/api/scolarite/v1/accueil/secretaire', ecoleId);
  }
  accueilCaissier(ecoleId: string) {
    return this.get<AccueilCaissier>('/api/finance/v1/accueil/caissier', ecoleId);
  }
  accueilComptable(ecoleId: string) {
    return this.get<AccueilComptable>('/api/finance/v1/accueil/comptable', ecoleId);
  }
  accueilEnseignant(ecoleId: string) {
    return this.get<AccueilEnseignant>('/api/pedagogie/v1/accueil/enseignant', ecoleId);
  }
  accueilSurveillant(ecoleId: string) {
    return this.get<AccueilSurveillant>('/api/vie-scolaire/v1/accueil/surveillant', ecoleId);
  }
  accueilParent() {
    return this.get<AccueilParent>('/api/scolarite/v1/accueil/parent');
  }
  accueilEleve() {
    return this.get<AccueilEleve>('/api/scolarite/v1/accueil/eleve');
  }
  vueAdminPlateforme() {
    return this.get<VueAdminPlateforme>('/api/abonnements/v1/vue-ensemble');
  }
}

export const MODE_DEMO = (import.meta.env.VITE_API_MODE ?? 'demo') === 'demo';

export function creerApi(jeton: () => string | null): EcoleApi {
  if (MODE_DEMO) return new DemoApi();
  return new HttpApi(import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:8080', jeton);
}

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
import { passerelle } from './http/passerelle';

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
  /** L'école vient du jeton (choisie à la connexion) : ecoleId sert seulement aux vues multi-écoles. */
  private get<T>(chemin: string, ecoleId?: string): Promise<T> {
    void ecoleId;
    return passerelle.get<T>(chemin);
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

/**
 * Tableaux de bord : calculés sur les stores, remplis par la démo ou, en mode http, par la synchronisation.
 * HttpApi prendra le relais quand les routes "accueil" existeront côté services.
 */
export function creerApi(): EcoleApi {
  return new DemoApi();
}

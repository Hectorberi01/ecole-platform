import { passerelle } from '../passerelle';
import type { ActionRelance, DossierRelance, Palier, ResultatAppel, SourceRelances, TypeAction } from '../../../demo/relances';

const BASE = '/api/finance/v1';

interface RelanceApi {
  dossierId: string;
  eleveId: string;
  palier: string;
  ouvertLe: string;
  enRetardDepuis: string;
  reste: number;
  promesseJusquau: string | null;
  derniereAction: string | null;
  derniereActionLe: string | null;
  dernierResultat: string | null;
  courrierRemis: boolean;
}

interface ActionApi {
  dossierId: string;
  le: string;
  type: string;
  palier: string;
  resultat: string | null;
  note: string | null;
  promesse: string | null;
  dossierClos: boolean;
}

const PALIERS: Record<string, Palier> = { Rappel: 'rappel', Relance: 'relance', Appel: 'appel', MiseEnDemeure: 'mise-en-demeure' };
const TYPES: Record<string, TypeAction> = { SmsAutomatique: 'sms-auto', SmsManuel: 'sms', Appel: 'appel', Courrier: 'courrier' };
const RESULTATS: Record<string, ResultatAppel> = { Joint: 'joint', PasDeReponse: 'pas-de-reponse', NumeroErrone: 'numero-errone' };
const RESULTATS_API: Record<ResultatAppel, string> = { joint: 'Joint', 'pas-de-reponse': 'PasDeReponse', 'numero-errone': 'NumeroErrone' };

const versDossier = (r: RelanceApi): DossierRelance => ({
  id: r.dossierId,
  eleveId: r.eleveId,
  palier: PALIERS[r.palier] ?? 'rappel',
  ouvertLe: r.ouvertLe,
  enRetardDepuis: r.enRetardDepuis,
  reste: r.reste,
  ...(r.promesseJusquau ? { promesseJusquau: r.promesseJusquau } : {}),
  courrierRemis: r.courrierRemis,
  ...(r.derniereAction && r.derniereActionLe
    ? { derniere: { type: TYPES[r.derniereAction] ?? 'sms-auto', le: r.derniereActionLe, ...(r.dernierResultat ? { resultat: RESULTATS[r.dernierResultat] } : {}) } }
    : {}),
});

const versAction = (a: ActionApi): ActionRelance => ({
  dossierId: a.dossierId,
  le: a.le,
  type: TYPES[a.type] ?? 'sms-auto',
  palier: PALIERS[a.palier] ?? 'rappel',
  ...(a.resultat ? { resultat: RESULTATS[a.resultat] } : {}),
  ...(a.note ? { note: a.note } : {}),
  ...(a.promesse ? { promesse: a.promesse } : {}),
  dossierClos: a.dossierClos,
});

/** Relances d'impayés du service Finance. */
export const relancesHttp: SourceRelances = {
  lister: async () => (await passerelle.get<RelanceApi[]>(`${BASE}/relances`)).map(versDossier),
  historique: async (eleveId) => (await passerelle.get<ActionApi[]>(`${BASE}/eleves/${eleveId}/relances`)).map(versAction),
  noterAppel: async (dossierId, resultat, note, promesse) => {
    await passerelle.post(`${BASE}/relances/${dossierId}/appels`, { resultat: RESULTATS_API[resultat], note: note.trim() || null, promesse: promesse ?? null });
  },
  noterCourrier: async (dossierId) => {
    await passerelle.post(`${BASE}/relances/${dossierId}/courrier`);
  },
  envoyerSms: async (dossierId) => {
    await passerelle.post(`${BASE}/relances/${dossierId}/sms`);
  },
};

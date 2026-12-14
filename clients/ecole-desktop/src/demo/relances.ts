import { AUJOURDHUI } from '../domain/format';
import { ErreurApi } from '../api/http/erreurs';
import { echeancier, finance, soldeEleve } from './finance';
import { scolarite } from './scolarite';
import { creerStore } from './store';

export type Palier = 'rappel' | 'relance' | 'appel' | 'mise-en-demeure';
export type TypeAction = 'sms-auto' | 'sms' | 'appel' | 'courrier';
export type ResultatAppel = 'joint' | 'pas-de-reponse' | 'numero-errone';

export interface DossierRelance {
  id: string;
  eleveId: string;
  palier: Palier;
  ouvertLe: string;
  enRetardDepuis: string;
  reste: number;
  promesseJusquau?: string;
  courrierRemis: boolean;
  derniere?: { type: TypeAction; le: string; resultat?: ResultatAppel };
}

export interface ActionRelance {
  dossierId: string;
  le: string;
  type: TypeAction;
  palier: Palier;
  resultat?: ResultatAppel;
  note?: string;
  promesse?: string;
  dossierClos?: boolean;
}

/** Lecture et écriture des relances : démo locale ou service Finance. */
export interface SourceRelances {
  lister(): Promise<DossierRelance[]>;
  historique(eleveId: string): Promise<ActionRelance[]>;
  noterAppel(dossierId: string, resultat: ResultatAppel, note: string, promesse?: string): Promise<void>;
  noterCourrier(dossierId: string): Promise<void>;
  envoyerSms(dossierId: string): Promise<void>;
}

export const PALIERS: Palier[] = ['rappel', 'relance', 'appel', 'mise-en-demeure'];
export const LIBELLE_PALIER: Record<Palier, string> = { rappel: 'SMS de rappel', relance: 'SMS de relance', appel: 'Appel à faire', 'mise-en-demeure': 'Mise en demeure' };
export const LIBELLE_ACTION: Record<TypeAction, string> = { 'sms-auto': 'SMS automatique', sms: 'SMS envoyé à la main', appel: 'Appel', courrier: 'Mise en demeure remise' };
export const LIBELLE_RESULTAT: Record<ResultatAppel, string> = { joint: 'Parent joint', 'pas-de-reponse': 'Pas de réponse', 'numero-errone': 'Numéro erroné' };
/** Jours depuis l'ouverture du dossier avant chaque palier (règle du service Finance). */
export const DELAIS: Record<Palier, number> = { rappel: 0, relance: 7, appel: 15, 'mise-en-demeure': 30 };

const JOUR = 86_400_000;
export const joursEntre = (de: string, a: string) => Math.round((Date.parse(a.slice(0, 10)) - Date.parse(de.slice(0, 10))) / JOUR);
const decaler = (iso: string, jours: number) => new Date(Date.parse(iso.slice(0, 10)) + jours * JOUR).toISOString().slice(0, 10);
const instant = (jour: string, heure = '08:00') => `${jour}T${heure}:00Z`;

interface SuiviDemo {
  id: string;
  palier: Palier;
  ouvertLe: string;
  promesseJusquau?: string;
  actions: ActionRelance[];
}

const suivis = creerStore<Record<string, SuiviDemo>>({});

/** Démo : profils variés, dérivés de l'ordre des élèves en retard. */
function amorcer(eleveId: string, rang: number): SuiviDemo {
  const id = `rel-${eleveId}`;
  const profils: Array<{ palier: Palier; ouvert: number }> = [
    { palier: 'appel', ouvert: 18 },
    { palier: 'mise-en-demeure', ouvert: 34 },
    { palier: 'relance', ouvert: 9 },
    { palier: 'appel', ouvert: 21 },
    { palier: 'rappel', ouvert: 2 },
  ];
  const { palier, ouvert } = profils[rang % profils.length];
  const ouvertLe = decaler(AUJOURDHUI, -ouvert);
  const actions: ActionRelance[] = [{ dossierId: id, le: instant(ouvertLe), type: 'sms-auto', palier: 'rappel' }];
  if (PALIERS.indexOf(palier) >= 1) actions.push({ dossierId: id, le: instant(decaler(ouvertLe, 7)), type: 'sms-auto', palier: 'relance' });
  if (PALIERS.indexOf(palier) >= 3) actions.push({ dossierId: id, le: instant(decaler(ouvertLe, 16), '10:20'), type: 'appel', palier: 'appel', resultat: 'pas-de-reponse', note: 'Messagerie, message laissé.' });
  const suivi: SuiviDemo = { id, palier, ouvertLe, actions };
  // Un parent sur sept a promis de payer.
  if (rang % 7 === 3) {
    suivi.promesseJusquau = decaler(AUJOURDHUI, 6);
    actions.push({ dossierId: id, le: instant(decaler(AUJOURDHUI, -1), '11:05'), type: 'appel', palier, resultat: 'joint', note: 'Le père paiera à la fin du mois.', promesse: suivi.promesseJusquau });
  }
  return suivi;
}

function suiviDe(dossierId: string) {
  const suivi = Object.values(suivis.lire()).find((s) => s.id === dossierId);
  if (!suivi) throw new ErreurApi(404, 'Ce dossier de relance n’existe pas.');
  const eleveId = dossierId.replace(/^rel-/, '');
  if (soldeEleve(eleveId).retard <= 0) throw new ErreurApi(409, 'L’impayé est réglé : le dossier de relance est clos.');
  return { suivi, eleveId };
}

const ajouter = (eleveId: string, action: ActionRelance, maj: Partial<SuiviDemo> = {}) =>
  suivis.modifier((s) => ({ ...s, [eleveId]: { ...s[eleveId], ...maj, actions: [...s[eleveId].actions, action] } }));

const maintenant = () => `${AUJOURDHUI}T${new Date().toISOString().slice(11, 19)}Z`;

export const relancesDemo: SourceRelances = {
  async lister() {
    const sco = scolarite.lire();
    const fin = finance.lire();
    const enRetard = sco.eleves.filter((e) => e.classeId && soldeEleve(e.id, fin).retard > 0);
    const manquants = enRetard.filter((e) => !suivis.lire()[e.id]);
    if (manquants.length) suivis.modifier((s) => ({ ...s, ...Object.fromEntries(manquants.map((e) => [e.id, amorcer(e.id, enRetard.indexOf(e))])) }));
    const tous = suivis.lire();
    return enRetard
      .map((e): DossierRelance => {
        const s = tous[e.id];
        const derniere = s.actions[s.actions.length - 1];
        const plusAncienne = echeancier(e.id, fin).find((t) => t.statut === 'en-retard');
        return {
          id: s.id,
          eleveId: e.id,
          palier: s.palier,
          ouvertLe: s.ouvertLe,
          enRetardDepuis: plusAncienne?.echeance ?? s.ouvertLe,
          reste: soldeEleve(e.id, fin).retard,
          promesseJusquau: s.promesseJusquau && s.promesseJusquau >= AUJOURDHUI ? s.promesseJusquau : undefined,
          courrierRemis: s.actions.some((a) => a.type === 'courrier'),
          derniere: { type: derniere.type, le: derniere.le, resultat: derniere.resultat },
        };
      })
      .sort((a, b) => PALIERS.indexOf(b.palier) - PALIERS.indexOf(a.palier) || a.enRetardDepuis.localeCompare(b.enRetardDepuis));
  },

  async historique(eleveId) {
    return [...(suivis.lire()[eleveId]?.actions ?? [])].reverse();
  },

  async noterAppel(dossierId, resultat, note, promesse) {
    const { suivi, eleveId } = suiviDe(dossierId);
    if (promesse && (resultat !== 'joint' || promesse <= AUJOURDHUI || joursEntre(AUJOURDHUI, promesse) > 60))
      throw new ErreurApi(400, 'Une promesse de paiement suit un appel abouti et tombe dans les 60 prochains jours.');
    ajouter(eleveId, { dossierId, le: maintenant(), type: 'appel', palier: suivi.palier, resultat, note: note.trim() || undefined, promesse }, promesse ? { promesseJusquau: promesse } : {});
  },

  async noterCourrier(dossierId) {
    const { suivi, eleveId } = suiviDe(dossierId);
    if (suivi.palier !== 'mise-en-demeure') throw new ErreurApi(409, 'La mise en demeure vient après l’appel : le dossier n’a pas encore atteint ce palier.');
    ajouter(eleveId, { dossierId, le: maintenant(), type: 'courrier', palier: suivi.palier });
  },

  async envoyerSms(dossierId) {
    const { suivi, eleveId } = suiviDe(dossierId);
    const dernierSms = [...suivi.actions].reverse().find((a) => a.type === 'sms' || a.type === 'sms-auto');
    if (dernierSms && Date.parse(maintenant()) - Date.parse(dernierSms.le) < 2 * JOUR) throw new ErreurApi(409, 'Un SMS est déjà parti il y a moins de 48 heures.');
    ajouter(eleveId, { dossierId, le: maintenant(), type: 'sms', palier: suivi.palier });
  },
};

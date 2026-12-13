import { AUJOURDHUI } from '../domain/format';
import { generateur } from './alea';
import { creerStore, nouvelId } from './store';

// 178. Journal des notifications envoyées aux familles et au personnel

export type Canal = 'sms' | 'push' | 'email';
export type StatutEnvoi = 'envoyee' | 'echouee' | 'abandonnee';

export const LIBELLE_CANAL: Record<Canal, string> = { sms: 'SMS', push: 'Notification', email: 'E-mail' };
export const OBJETS_ENVOI = ['Absence', 'Retard', 'Relance impayé', 'Annonce', 'Bulletin publié', 'Code de connexion', 'Séance annulée'] as const;
export type ObjetEnvoi = (typeof OBJETS_ENVOI)[number];

/** Au-delà, l'envoi est abandonné et l'école doit joindre la famille autrement. */
export const MAX_TENTATIVES = 3;

export interface Tentative {
  date: string;
  heure: string;
  ok: boolean;
  detail?: string;
}

export interface Envoi {
  id: string;
  canal: Canal;
  objet: ObjetEnvoi;
  destinataire: string;
  contact: string;
  texte: string;
  statut: StatutEnvoi;
  tentatives: Tentative[];
  /** Contact injoignable (numéro inexistant, appareil désinscrit) : chaque nouvelle tentative échoue. */
  injoignable?: boolean;
}

const r = generateur(178);
const NOMS = ['Fiacre Tossou', 'Rodrigue Agbo', 'Mariette Kpadonou', 'Hermann Djossou', 'Aïcha Zinsou', 'Pascal Houngbo', 'Bernadette Sossou', 'Gildas Ahouansou', 'Clarisse Dossa', 'Romain Adjovi'];
const ERREURS: Record<Canal, string[]> = {
  sms: ['Opérateur injoignable', 'Délai de remise dépassé'],
  push: ['Application non ouverte depuis 30 jours'],
  email: ['Boîte de réception pleine'],
};
const DEFINITIF: Record<Canal, string> = { sms: 'Numéro inexistant', push: 'Appareil désinscrit', email: 'Adresse inexistante' };
const TEXTES: Record<ObjetEnvoi, string> = {
  Absence: 'Votre enfant est absent ce matin. Merci de justifier l’absence dans l’application.',
  Retard: 'Votre enfant est arrivé en retard ce matin.',
  'Relance impayé': 'Une échéance de scolarité est en retard. Payez par Mobile Money depuis l’application.',
  Annonce: 'Réunion des parents samedi 13/12 à 9 h dans la cour.',
  'Bulletin publié': 'Le bulletin du 1er trimestre est disponible dans l’application.',
  'Code de connexion': 'Votre code de connexion : ******. Il expire dans 10 minutes.',
  'Séance annulée': 'Une séance de votre enfant est annulée aujourd’hui.',
};

const masquer = (tel: string) => `${tel.slice(0, 8)} •• •• ${tel.slice(-2)}`;
const contactDe = (canal: Canal, nom: string, i: number) =>
  canal === 'email' ? `${nom.split(' ')[0].toLowerCase()}.${i}@gmail.com` : canal === 'push' ? `Application (${nom.split(' ')[0]})` : masquer(`+229 01 97 ${String(10 + i).padStart(2, '0')} 4${i % 10} ${String(20 + i).padStart(2, '0')}`);

const seeds: Envoi[] = Array.from({ length: 48 }, (_, i) => {
  const canal: Canal = i % 7 === 3 ? 'email' : i % 5 === 1 ? 'push' : 'sms';
  const objet = OBJETS_ENVOI[i % 6];
  const nom = NOMS[i % NOMS.length];
  const jour = `2026-12-${String(10 - Math.floor(i / 8)).padStart(2, '0')}`;
  const h = `${String(7 + (i % 11)).padStart(2, '0')}:${String((i * 7) % 60).padStart(2, '0')}`;
  const tirage = r.nombre();
  const statut: StatutEnvoi = i === 4 || i === 19 ? 'abandonnee' : tirage < 0.14 || i === 2 ? 'echouee' : 'envoyee';
  const tentatives: Tentative[] =
    statut === 'abandonnee'
      ? Array.from({ length: MAX_TENTATIVES }, (_, k) => ({ date: jour, heure: `${h.slice(0, 3)}${String(Math.min(59, Number(h.slice(3)) + k * 5)).padStart(2, '0')}`, ok: false, detail: DEFINITIF[canal] }))
      : statut === 'echouee'
        ? [{ date: jour, heure: h, ok: false, detail: r.choisir(ERREURS[canal]) }]
        : tirage > 0.9
          ? [{ date: jour, heure: h, ok: false, detail: r.choisir(ERREURS[canal]) }, { date: jour, heure: h, ok: true }]
          : [{ date: jour, heure: h, ok: true }];
  return { id: `env${i + 1}`, canal, objet, destinataire: nom, contact: contactDe(canal, nom, i), texte: TEXTES[objet], statut, tentatives, injoignable: statut === 'abandonnee' || undefined };
});

export const envois = creerStore({ envois: seeds });

export const derniereTentative = (e: Envoi) => e.tentatives[e.tentatives.length - 1];

const heure = () => {
  const d = new Date();
  return `${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`;
};

export const actionsEnvois = {
  /** Envois partis à l'instant (appel validé, séance annulée…). */
  journaliser(liste: Array<Pick<Envoi, 'canal' | 'objet' | 'destinataire' | 'contact' | 'texte'>>) {
    const h = heure();
    const nouveaux: Envoi[] = liste.map((x) => ({ ...x, contact: x.canal === 'sms' && x.contact.startsWith('+229') ? masquer(x.contact) : x.contact, id: nouvelId('env'), statut: 'envoyee', tentatives: [{ date: AUJOURDHUI, heure: h, ok: true }] }));
    envois.modifier((s) => ({ ...s, envois: [...nouveaux, ...s.envois] }));
    return nouveaux.length;
  },
  /** Nouvelle tentative pour un envoi échoué ; abandon à la 3e tentative ratée. */
  relancer(id: string) {
    const e = envois.lire().envois.find((x) => x.id === id);
    if (!e || e.statut !== 'echouee') return null;
    const ok = !e.injoignable;
    const tentatives = [...e.tentatives, { date: AUJOURDHUI, heure: heure(), ok, detail: ok ? undefined : DEFINITIF[e.canal] }];
    const statut: StatutEnvoi = ok ? 'envoyee' : tentatives.length >= MAX_TENTATIVES ? 'abandonnee' : 'echouee';
    envois.modifier((s) => ({ ...s, envois: s.envois.map((x) => (x.id === id ? { ...x, tentatives, statut } : x)) }));
    return statut;
  },
};

// Un des échecs du jour vient d'un numéro qui n'existe plus : ses relances échoueront.
envois.modifier((s) => ({ ...s, envois: s.envois.map((x) => (x.id === 'env3' ? { ...x, injoignable: true, tentatives: x.tentatives.map((t) => ({ ...t, detail: DEFINITIF[x.canal] })) } : x)) }));

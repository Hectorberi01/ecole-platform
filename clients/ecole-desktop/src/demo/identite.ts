import { creerStore } from './store';

export interface ParametresEcole {
  nom: string;
  adresse: string;
  telephone: string;
  email: string;
  langue: 'fr' | 'fon' | 'en';
  arrondi: '0.01' | '0.25' | '0.5';
  decoupage: 'trimestres' | 'semestres';
  /** Data URL du logo (PNG ou JPG), imprimé sur les documents. */
  logo?: string;
}


export interface Notification {
  id: string;
  type: 'absence' | 'note' | 'bulletin' | 'echeance' | 'paiement' | 'transfert';
  texte: string;
  date: string;
  lue: boolean;
}

export interface SessionAppareil {
  id: string;
  appareil: string;
  lieu: string;
  derniere: string;
  courante: boolean;
}

export interface ActionHorsLigne {
  id: string;
  type: 'Appel' | 'Notes' | 'Encaissement';
  detail: string;
  date: string;
  statut: 'envoyee' | 'attente' | 'echec';
}

export const identite = creerStore({
  parametres: {
    nom: 'Complexe scolaire Les Lauriers — Abomey-Calavi',
    adresse: 'Quartier Tankpè, BP 2045 Abomey-Calavi',
    telephone: '+229 01 21 36 45 80',
    email: 'contact@leslauriers.bj',
    langue: 'fr',
    arrondi: '0.25',
    decoupage: 'trimestres',
  } as ParametresEcole,
  notifications: [
    { id: 'n1', type: 'paiement', texte: 'Paiement reçu : 60 000 FCFA pour Grâce Akakpo (REC-MM-2026-001377).', date: '10/12 09:27', lue: false },
    { id: 'n2', type: 'absence', texte: 'Rachidatou Bello (3e A) absente ce matin, parent non prévenu.', date: '10/12 08:15', lue: false },
    { id: 'n3', type: 'transfert', texte: 'Le dossier de Christelle Djossou a été reçu de CEG Godomey.', date: '09/12 16:40', lue: false },
    { id: 'n4', type: 'note', texte: 'Notes publiées : Devoir n°2 de Mathématiques, Tle D.', date: '09/12 11:02', lue: true },
    { id: 'n5', type: 'echeance', texte: '14 élèves de 3e A ont une échéance en retard.', date: '08/12 07:00', lue: true },
    { id: 'n6', type: 'bulletin', texte: 'Bulletins du 1er trimestre générés pour 6e A.', date: '07/12 18:20', lue: true },
  ] as Notification[],
  preferences: {
    langue: 'fr',
    canaux: {
      absence: { push: true, sms: true, email: false },
      note: { push: true, sms: false, email: false },
      bulletin: { push: true, sms: true, email: true },
      echeance: { push: true, sms: true, email: false },
      paiement: { push: true, sms: false, email: true },
      transfert: { push: true, sms: true, email: true },
    } as Record<Notification['type'], { push: boolean; sms: boolean; email: boolean }>,
  },
  sessions: [
    { id: 's1', appareil: 'Windows 11 · Poste secrétariat', lieu: 'Abomey-Calavi', derniere: 'Maintenant', courante: true },
    { id: 's2', appareil: 'Samsung Galaxy A15 · Android', lieu: 'Abomey-Calavi', derniere: '10/12 07:52', courante: false },
    { id: 's3', appareil: 'Windows 10 · Poste caisse', lieu: 'Abomey-Calavi', derniere: '06/12 17:31', courante: false },
  ] as SessionAppareil[],
  horsLigne: [
    { id: 'h1', type: 'Appel', detail: '4e B · Mathématiques · 10:00', date: '10/12 10:04', statut: 'attente' },
    { id: 'h2', type: 'Notes', detail: '3e A · Devoir n°2 · 12 notes', date: '10/12 09:50', statut: 'attente' },
    { id: 'h3', type: 'Encaissement', detail: 'REC-2026-004219 · 25 000 FCFA', date: '10/12 09:47', statut: 'echec' },
    { id: 'h4', type: 'Appel', detail: '3e A · Mathématiques · 07:30', date: '10/12 07:41', statut: 'envoyee' },
  ] as ActionHorsLigne[],
});

export const actionsIdentite = {
  enregistrerParametres(p: ParametresEcole) {
    identite.modifier((s) => ({ ...s, parametres: p }));
  },
  marquerLues() {
    identite.modifier((s) => ({ ...s, notifications: s.notifications.map((n) => ({ ...n, lue: true })) }));
  },
  basculerCanal(type: Notification['type'], canal: 'push' | 'sms' | 'email') {
    identite.modifier((s) => ({
      ...s,
      preferences: { ...s.preferences, canaux: { ...s.preferences.canaux, [type]: { ...s.preferences.canaux[type], [canal]: !s.preferences.canaux[type][canal] } } },
    }));
  },
  changerLangue(langue: string) {
    identite.modifier((s) => ({ ...s, preferences: { ...s.preferences, langue } }));
  },
  revoquerSession(id: string) {
    identite.modifier((s) => ({ ...s, sessions: s.sessions.filter((x) => x.id !== id) }));
  },
  synchroniser() {
    identite.modifier((s) => ({ ...s, horsLigne: s.horsLigne.map((h) => ({ ...h, statut: 'envoyee' })) }));
  },
};

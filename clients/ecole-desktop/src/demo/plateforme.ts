import { AUJOURDHUI } from '../domain/format';
import { creerStore, nouvelId } from './store';

export type StatutEcole = 'prospect' | 'essai' | 'active' | 'suspendue' | 'resiliee';

export interface EcoleCliente {
  id: string;
  nom: string;
  ville: string;
  contact: string;
  telephone: string;
  statut: StatutEcole;
  eleves: number;
  finAbonnement?: string;
  prixParEleve: number;
  smsRestants: number;
}

export interface FactureSaas {
  numero: string;
  ecoleId: string;
  periode: string;
  effectif: number;
  prix: number;
  echeance: string;
  statut: 'emise' | 'payee' | 'en-retard';
}

export interface Ticket {
  id: string;
  numero: string;
  ecoleId: string;
  sujet: string;
  description: string;
  priorite: 'basse' | 'normale' | 'haute';
  statut: 'ouvert' | 'en-cours' | 'resolu';
  ouvertLe: string;
  echanges: Array<{ de: 'ecole' | 'support'; texte: string; date: string }>;
  acces?: { jusqua: number; duree: string };
}

export interface ExportPlanifie {
  id: string;
  type: 'Impayés' | 'Effectifs';
  format: 'Excel' | 'PDF';
  date: string;
  statut: 'en-cours' | 'pret';
}

const ecoles: EcoleCliente[] = [
  { id: 'e-calavi', nom: 'CS Les Lauriers Calavi', ville: 'Abomey-Calavi', contact: 'Fondateur', telephone: '+229 01 21 36 45 80', statut: 'active', eleves: 612, finAbonnement: '2027-08-31', prixParEleve: 500, smsRestants: 3_420 },
  { id: 'e-cotonou', nom: 'CS Les Lauriers Cotonou', ville: 'Cotonou', contact: 'Fondateur', telephone: '+229 01 21 30 11 02', statut: 'active', eleves: 1_012, finAbonnement: '2027-08-31', prixParEleve: 500, smsRestants: 5_100 },
  { id: 'e-porto', nom: 'CS Les Lauriers Porto-Novo', ville: 'Porto-Novo', contact: 'Fondateur', telephone: '+229 01 20 22 45 67', statut: 'active', eleves: 523, finAbonnement: '2027-08-31', prixParEleve: 500, smsRestants: 820 },
  { id: 'ec4', nom: 'Collège Saint-Michel', ville: 'Cotonou', contact: 'Père Agossou', telephone: '+229 01 97 45 23 10', statut: 'active', eleves: 1_340, finAbonnement: '2027-06-30', prixParEleve: 450, smsRestants: 140 },
  { id: 'ec5', nom: 'EPP Le Phare', ville: 'Ouidah', contact: 'Mme Fagla', telephone: '+229 01 66 12 90 44', statut: 'active', eleves: 284, finAbonnement: '2027-01-31', prixParEleve: 500, smsRestants: 950 },
  { id: 'ec6', nom: 'CS Excellence', ville: 'Parakou', contact: 'M. Bio', telephone: '+229 01 96 30 21 77', statut: 'essai', eleves: 410, finAbonnement: '2026-12-14', prixParEleve: 500, smsRestants: 200 },
  { id: 'ec7', nom: 'Complexe La Grâce', ville: 'Bohicon', contact: 'M. Houngbo', telephone: '+229 01 61 44 02 19', statut: 'essai', eleves: 355, finAbonnement: '2026-12-19', prixParEleve: 500, smsRestants: 200 },
  { id: 'ec8', nom: 'CS La Rosée', ville: 'Abomey-Calavi', contact: 'Mme Dansou', telephone: '+229 01 90 18 55 03', statut: 'prospect', eleves: 0, prixParEleve: 500, smsRestants: 0 },
  { id: 'ec9', nom: 'CEG Godomey', ville: 'Abomey-Calavi', contact: 'Le proviseur', telephone: '+229 01 94 22 71 60', statut: 'prospect', eleves: 0, prixParEleve: 400, smsRestants: 0 },
  { id: 'ec10', nom: 'École Les Petits Génies', ville: 'Cotonou', contact: 'Mme Kiki', telephone: '+229 01 97 08 33 21', statut: 'suspendue', eleves: 190, finAbonnement: '2026-10-31', prixParEleve: 500, smsRestants: 0 },
  { id: 'ec11', nom: 'CS Bethel', ville: 'Lokossa', contact: 'M. Azonhiho', telephone: '+229 01 61 70 12 34', statut: 'resiliee', eleves: 0, finAbonnement: '2026-07-31', prixParEleve: 500, smsRestants: 0 },
];

const factures: FactureSaas[] = ecoles
  .filter((e) => e.statut === 'active' || e.statut === 'suspendue')
  .flatMap((e, i) => [
    { numero: `FAC-SAAS-2026-11-${String(i + 1).padStart(3, '0')}`, ecoleId: e.id, periode: 'Novembre 2026', effectif: e.eleves, prix: e.prixParEleve, echeance: '2026-11-30', statut: e.statut === 'suspendue' || i === 3 ? 'en-retard' : 'payee' },
    { numero: `FAC-SAAS-2026-12-${String(i + 1).padStart(3, '0')}`, ecoleId: e.id, periode: 'Décembre 2026', effectif: e.eleves, prix: e.prixParEleve, echeance: '2026-12-31', statut: 'emise' },
  ] as FactureSaas[]);

export const plateforme = creerStore({
  ecoles,
  factures,
  tickets: [
    {
      id: 'tk1',
      numero: 'T-0192',
      ecoleId: 'e-porto',
      sujet: 'Bulletins : moyenne non arrondie',
      description: 'La moyenne générale s’affiche avec 4 décimales sur les bulletins de 3e A.',
      priorite: 'haute',
      statut: 'ouvert',
      ouvertLe: '2026-12-10',
      echanges: [{ de: 'ecole', texte: 'La moyenne générale s’affiche avec 4 décimales sur les bulletins de 3e A. Capture jointe.', date: '10/12 08:12' }],
      acces: { jusqua: Date.now() + 2 * 3600_000, duree: '2 h' },
    },
    {
      id: 'tk2',
      numero: 'T-0190',
      ecoleId: 'ec4',
      sujet: 'SMS non reçus par les parents',
      description: 'Les SMS d’absence ne partent plus depuis hier.',
      priorite: 'normale',
      statut: 'en-cours',
      ouvertLe: '2026-12-09',
      echanges: [
        { de: 'ecole', texte: 'Les SMS d’absence ne partent plus depuis hier.', date: '09/12 10:02' },
        { de: 'support', texte: 'Votre quota SMS est presque épuisé (140 restants). Un pack peut être ajouté.', date: '09/12 11:15' },
      ],
    },
    {
      id: 'tk3',
      numero: 'T-0187',
      ecoleId: 'e-calavi',
      sujet: 'Ajouter un second caissier',
      description: 'Comment donner le rôle caissier à une deuxième personne ?',
      priorite: 'basse',
      statut: 'ouvert',
      ouvertLe: '2026-12-07',
      echanges: [{ de: 'ecole', texte: 'Comment donner le rôle caissier à une deuxième personne ?', date: '07/12 15:40' }],
    },
    {
      id: 'tk4',
      numero: 'T-0175',
      ecoleId: 'e-calavi',
      sujet: 'Import Excel des élèves',
      description: 'Six lignes rejetées à l’import.',
      priorite: 'normale',
      statut: 'resolu',
      ouvertLe: '2026-11-20',
      echanges: [
        { de: 'ecole', texte: 'Six lignes rejetées à l’import.', date: '20/11 09:00' },
        { de: 'support', texte: 'Les dates au format 31/02 sont invalides ; le rapport d’erreurs liste les lignes à corriger.', date: '20/11 10:30' },
      ],
    },
  ] as Ticket[],
  exports: [
    { id: 'x1', type: 'Impayés', format: 'Excel', date: '2026-12-08', statut: 'pret' },
    { id: 'x2', type: 'Effectifs', format: 'PDF', date: '2026-12-01', statut: 'pret' },
  ] as ExportPlanifie[],
});

export const ECOLE_COURANTE_ID = 'e-calavi';

export const actionsPlateforme = {
  creerEcole(e: Pick<EcoleCliente, 'nom' | 'ville' | 'contact' | 'telephone'>) {
    const id = nouvelId('ec');
    plateforme.modifier((s) => ({ ...s, ecoles: [{ ...e, id, statut: 'prospect', eleves: 0, prixParEleve: 500, smsRestants: 0 }, ...s.ecoles] }));
    return id;
  },
  changerStatut(id: string, statut: StatutEcole, finAbonnement?: string) {
    plateforme.modifier((s) => ({ ...s, ecoles: s.ecoles.map((e) => (e.id === id ? { ...e, statut, finAbonnement: finAbonnement ?? e.finAbonnement, smsRestants: statut === 'essai' ? 200 : e.smsRestants } : e)) }));
  },
  acheterSms(id: string, nombre: number) {
    plateforme.modifier((s) => ({ ...s, ecoles: s.ecoles.map((e) => (e.id === id ? { ...e, smsRestants: e.smsRestants + nombre } : e)) }));
  },
  emettreFactures() {
    plateforme.modifier((s) => {
      const nouvelles = s.ecoles
        .filter((e) => e.statut === 'active')
        .map((e, i) => ({ numero: `FAC-SAAS-2027-01-${String(i + 1).padStart(3, '0')}`, ecoleId: e.id, periode: 'Janvier 2027', effectif: e.eleves, prix: e.prixParEleve, echeance: '2027-01-31', statut: 'emise' as const }))
        .filter((f) => !s.factures.some((x) => x.numero === f.numero));
      return { ...s, factures: [...nouvelles, ...s.factures] };
    });
  },
  enregistrerPaiement(numero: string) {
    plateforme.modifier((s) => ({ ...s, factures: s.factures.map((f) => (f.numero === numero ? { ...f, statut: 'payee' } : f)) }));
  },
  ouvrirTicket(t: Pick<Ticket, 'sujet' | 'description' | 'priorite'>) {
    const n = plateforme.lire().tickets.length + 190;
    plateforme.modifier((s) => ({
      ...s,
      tickets: [{ ...t, id: nouvelId('tk'), numero: `T-0${n + 3}`, ecoleId: ECOLE_COURANTE_ID, statut: 'ouvert', ouvertLe: AUJOURDHUI, echanges: [{ de: 'ecole', texte: t.description, date: '10/12' }] }, ...s.tickets],
    }));
  },
  repondre(id: string, de: 'ecole' | 'support', texte: string) {
    plateforme.modifier((s) => ({ ...s, tickets: s.tickets.map((t) => (t.id === id ? { ...t, statut: de === 'support' ? 'en-cours' : t.statut, echanges: [...t.echanges, { de, texte, date: '10/12' }] } : t)) }));
  },
  accorderAcces(id: string, minutes: number, duree: string) {
    plateforme.modifier((s) => ({ ...s, tickets: s.tickets.map((t) => (t.id === id ? { ...t, acces: { jusqua: Date.now() + minutes * 60_000, duree } } : t)) }));
  },
  revoquerAcces(id: string) {
    plateforme.modifier((s) => ({ ...s, tickets: s.tickets.map((t) => (t.id === id ? { ...t, acces: undefined } : t)) }));
  },
  resoudre(id: string) {
    plateforme.modifier((s) => ({ ...s, tickets: s.tickets.map((t) => (t.id === id ? { ...t, statut: 'resolu', acces: undefined } : t)) }));
  },
  planifierExport(type: ExportPlanifie['type'], format: ExportPlanifie['format']) {
    const id = nouvelId('x');
    plateforme.modifier((s) => ({ ...s, exports: [{ id, type, format, date: AUJOURDHUI, statut: 'en-cours' }, ...s.exports] }));
    setTimeout(() => plateforme.modifier((s) => ({ ...s, exports: s.exports.map((x) => (x.id === id ? { ...x, statut: 'pret' } : x)) })), 2500);
  },
};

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
  /** Offre souscrite ; le prix par élève est figé à la souscription. */
  offreId?: string;
  smsRestants: number;
  resiliation?: { date: string; motif: string };
  historique?: Array<{ date: string; texte: string }>;
}

export interface LigneFacture {
  libelle: string;
  quantite: number;
  prixUnitaire: number;
}

export type ModeReglement = 'virement' | 'mobile-money' | 'cheque' | 'especes';
export const LIBELLE_REGLEMENT: Record<ModeReglement, string> = { virement: 'Virement', 'mobile-money': 'Mobile Money', cheque: 'Chèque', especes: 'Espèces' };

export interface PaiementSaas {
  id: string;
  date: string;
  montant: number;
  mode: ModeReglement;
  reference: string;
}

export interface AvoirSaas {
  numero: string;
  date: string;
  montant: number;
  motif: string;
}

/** Une facture émise est figée : seuls les paiements et les avoirs la font évoluer. */
export interface FactureSaas {
  numero: string;
  ecoleId: string;
  periode: string;
  echeance: string;
  etat: 'brouillon' | 'emise';
  emiseLe?: string;
  lignes: LigneFacture[];
  paiements: PaiementSaas[];
  avoirs: AvoirSaas[];
}

export type StatutFactureSaas = 'brouillon' | 'emise' | 'partielle' | 'en-retard' | 'soldee';

export const montantFacture = (f: FactureSaas) => f.lignes.reduce((s, l) => s + l.quantite * l.prixUnitaire, 0);
export const totalPaye = (f: FactureSaas) => f.paiements.reduce((s, p) => s + p.montant, 0);
export const totalAvoirs = (f: FactureSaas) => f.avoirs.reduce((s, a) => s + a.montant, 0);
export const resteDu = (f: FactureSaas) => Math.max(0, montantFacture(f) - totalPaye(f) - totalAvoirs(f));

export function statutFacture(f: FactureSaas): StatutFactureSaas {
  if (f.etat === 'brouillon') return 'brouillon';
  if (resteDu(f) === 0) return 'soldee';
  if (f.echeance < AUJOURDHUI) return 'en-retard';
  return totalPaye(f) + totalAvoirs(f) > 0 ? 'partielle' : 'emise';
}

const ligneAbonnement = (periode: string, effectif: number, prix: number): LigneFacture => ({ libelle: `Abonnement ${periode} — élèves inscrits au 1er du mois`, quantite: effectif, prixUnitaire: prix });

export interface Ticket {
  id: string;
  numero: string;
  ecoleId: string;
  sujet: string;
  description: string;
  priorite: 'basse' | 'normale' | 'haute';
  /** Résolu se rouvre si l'école répond ; fermé est définitif. */
  statut: 'ouvert' | 'pris-en-charge' | 'resolu' | 'ferme';
  fermeLe?: string;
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

// 181. Offres SaaS
export const MODULES_OFFRE = ['Scolarité', 'Finance et caisse', 'Notes et bulletins', 'Vie scolaire', 'Paie et personnel', 'Paiement Mobile Money', 'Application parents', 'Pilotage multi-écoles'] as const;
export type ModuleOffre = (typeof MODULES_OFFRE)[number];

export interface Offre {
  id: string;
  nom: string;
  prixParEleve: number;
  /** SMS inclus par élève et par mois. */
  smsParEleve: number;
  modules: ModuleOffre[];
  statut: 'active' | 'archivee';
}

const offres: Offre[] = [
  { id: 'o-essentiel', nom: 'Essentiel', prixParEleve: 350, smsParEleve: 2, modules: ['Scolarité', 'Finance et caisse', 'Notes et bulletins', 'Application parents'], statut: 'active' },
  { id: 'o-etablissement', nom: 'Établissement', prixParEleve: 500, smsParEleve: 5, modules: MODULES_OFFRE.filter((m) => m !== 'Pilotage multi-écoles'), statut: 'active' },
  { id: 'o-groupe', nom: 'Groupe scolaire', prixParEleve: 450, smsParEleve: 5, modules: [...MODULES_OFFRE], statut: 'active' },
  { id: 'o-pilote', nom: 'Pilote 2025', prixParEleve: 400, smsParEleve: 3, modules: ['Scolarité', 'Finance et caisse', 'Notes et bulletins'], statut: 'archivee' },
];

// Collège Saint-Michel garde un prix négocié (450) sur l'offre Établissement.
const OFFRE_ECOLE: Record<string, string> = { ec9: 'o-pilote' };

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
  { id: 'ec11', nom: 'CS Bethel', ville: 'Lokossa', contact: 'M. Azonhiho', telephone: '+229 01 61 70 12 34', statut: 'resiliee', eleves: 0, finAbonnement: '2026-07-31', prixParEleve: 500, smsRestants: 0, resiliation: { date: '2026-07-31', motif: 'Fermeture de l’établissement.' } },
];
for (const e of ecoles) e.offreId = OFFRE_ECOLE[e.id] ?? 'o-etablissement';


const factures: FactureSaas[] = ecoles
  .filter((e) => e.statut === 'active' || e.statut === 'suspendue')
  .flatMap((e, i): FactureSaas[] => {
    const nov: FactureSaas = {
      numero: `FAC-SAAS-2026-11-${String(i + 1).padStart(3, '0')}`,
      ecoleId: e.id,
      periode: 'Novembre 2026',
      echeance: '2026-11-30',
      etat: 'emise',
      emiseLe: '2026-11-01',
      lignes: [ligneAbonnement('Novembre 2026', e.eleves, e.prixParEleve)],
      paiements: [],
      avoirs: [],
    };
    const impayee = e.statut === 'suspendue' || i === 3;
    if (!impayee) nov.paiements.push({ id: `p-nov-${i}`, date: '2026-11-24', montant: montantFacture(nov), mode: 'virement', reference: `VIR-2611-${300 + i}` });
    const dec: FactureSaas = {
      numero: `FAC-SAAS-2026-12-${String(i + 1).padStart(3, '0')}`,
      ecoleId: e.id,
      periode: 'Décembre 2026',
      echeance: '2026-12-31',
      etat: 'emise',
      emiseLe: '2026-12-01',
      lignes: [ligneAbonnement('Décembre 2026', e.eleves, e.prixParEleve)],
      paiements: [],
      avoirs: [],
    };
    return [nov, dec];
  });
// Un acompte et un avoir pour la démonstration.
factures.find((f) => f.numero === 'FAC-SAAS-2026-12-001')!.paiements.push({ id: 'p-dec-0', date: '2026-12-05', montant: 150_000, mode: 'mobile-money', reference: 'MM-881204' });
factures.find((f) => f.numero === 'FAC-SAAS-2026-11-004')!.avoirs.push({ numero: 'AV-SAAS-2026-001', date: '2026-12-02', montant: 60_300, motif: 'Panne SMS du 9 au 12 novembre : remise de 10 %.' });
let numAvoir = 1;

export const plateforme = creerStore({
  offres,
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
      statut: 'pris-en-charge',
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

function noterEcole(id: string, texte: string) {
  plateforme.modifier((s) => ({ ...s, ecoles: s.ecoles.map((e) => (e.id === id ? { ...e, historique: [{ date: AUJOURDHUI, texte }, ...(e.historique ?? [])] } : e)) }));
}

/** Un an après la fin actuelle (ou après aujourd'hui si elle est passée). */
export function finRenouvellement(finActuelle?: string) {
  const base = finActuelle && finActuelle > AUJOURDHUI ? finActuelle : AUJOURDHUI;
  const [a, m, j] = base.split('-').map(Number);
  const d = new Date(Date.UTC(a + 1, m - 1, j));
  // 29 février → 28 février l'année suivante
  if (d.getUTCMonth() !== m - 1) d.setUTCDate(0);
  return d.toISOString().slice(0, 10);
}

export type EtatPlateforme = ReturnType<typeof plateforme.lire>;
export const offreDe = (e: EcoleCliente, etat: EtatPlateforme = plateforme.lire()) => etat.offres.find((o) => o.id === e.offreId);

export function erreurOffre(o: Pick<Offre, 'nom' | 'prixParEleve' | 'smsParEleve' | 'modules'> & { id?: string }, existantes: Offre[]) {
  if (o.nom.trim().length < 3) return 'Le nom de l’offre est obligatoire (3 caractères au moins).';
  if (existantes.some((x) => x.id !== o.id && x.nom.trim().toLowerCase() === o.nom.trim().toLowerCase())) return 'Une offre porte déjà ce nom.';
  if (!(o.prixParEleve >= 100 && o.prixParEleve <= 5000) || o.prixParEleve % 25 !== 0) return 'Prix par élève : entre 100 et 5 000 FCFA, par pas de 25.';
  if (!Number.isInteger(o.smsParEleve) || o.smsParEleve < 0 || o.smsParEleve > 50) return 'SMS inclus : un nombre entier entre 0 et 50.';
  if (o.modules.length === 0) return 'Cochez au moins un module.';
  return null;
}

export const actionsPlateforme = {
  creerOffre(o: Pick<Offre, 'nom' | 'prixParEleve' | 'smsParEleve' | 'modules'>) {
    if (erreurOffre(o, plateforme.lire().offres)) return null;
    const id = nouvelId('o');
    plateforme.modifier((s) => ({ ...s, offres: [...s.offres, { ...o, nom: o.nom.trim(), id, statut: 'active' }] }));
    return id;
  },
  /** Le nouveau prix vaut pour les prochaines souscriptions : les écoles déjà abonnées gardent le leur. */
  modifierOffre(o: Pick<Offre, 'id' | 'nom' | 'prixParEleve' | 'smsParEleve' | 'modules'>) {
    if (erreurOffre(o, plateforme.lire().offres)) return false;
    plateforme.modifier((s) => ({ ...s, offres: s.offres.map((x) => (x.id === o.id ? { ...x, ...o, nom: o.nom.trim() } : x)) }));
    return true;
  },
  /** Une offre archivée n'est plus proposée ; les écoles qui l'ont la gardent. */
  archiverOffre(id: string, archivee: boolean) {
    plateforme.modifier((s) => ({ ...s, offres: s.offres.map((x) => (x.id === id ? { ...x, statut: archivee ? 'archivee' : 'active' } : x)) }));
  },
  /** Passage à une offre active, au prix actuel de cette offre, dès la prochaine facture. */
  changerOffre(ecoleId: string, offreId: string) {
    const s0 = plateforme.lire();
    const e = s0.ecoles.find((x) => x.id === ecoleId);
    const o = s0.offres.find((x) => x.id === offreId);
    if (!e || !o || o.statut !== 'active' || e.statut === 'resiliee' || e.offreId === offreId) return false;
    plateforme.modifier((s) => ({ ...s, ecoles: s.ecoles.map((x) => (x.id === ecoleId ? { ...x, offreId, prixParEleve: o.prixParEleve } : x)) }));
    noterEcole(ecoleId, `Offre « ${o.nom} » à ${o.prixParEleve} FCFA par élève et par mois, dès la prochaine facture.`);
    return true;
  },
  creerEcole(e: Pick<EcoleCliente, 'nom' | 'ville' | 'contact' | 'telephone'>) {
    const id = nouvelId('ec');
    // Nouvelle école : offre Établissement à son prix du jour.
    const o = plateforme.lire().offres.find((x) => x.id === 'o-etablissement');
    plateforme.modifier((s) => ({ ...s, ecoles: [{ ...e, id, statut: 'prospect', eleves: 0, offreId: o?.id, prixParEleve: o?.prixParEleve ?? 500, smsRestants: 0 }, ...s.ecoles] }));
    return id;
  },
  changerStatut(id: string, statut: StatutEcole, finAbonnement?: string, motif?: string) {
    const e0 = plateforme.lire().ecoles.find((e) => e.id === id);
    if (!e0 || e0.statut === 'resiliee') return;
    plateforme.modifier((s) => ({ ...s, ecoles: s.ecoles.map((e) => (e.id === id ? { ...e, statut, finAbonnement: finAbonnement ?? e.finAbonnement, smsRestants: statut === 'essai' ? 200 : e.smsRestants } : e)) }));
    const texte = { prospect: 'Repassée en prospect', essai: 'Essai démarré', active: 'Abonnement activé', suspendue: 'Suspendue', resiliee: 'Résiliée' }[statut];
    noterEcole(id, `${texte}${finAbonnement ? ` jusqu’au ${finAbonnement.split('-').reverse().join('/')}` : ''}${motif ? ` : ${motif}` : '.'}`);
  },
  /** Période suivante d'un an, au prix actuel par élève. */
  renouveler(id: string) {
    const e = plateforme.lire().ecoles.find((x) => x.id === id);
    if (!e || e.statut !== 'active') return null;
    const fin = finRenouvellement(e.finAbonnement);
    plateforme.modifier((s) => ({ ...s, ecoles: s.ecoles.map((x) => (x.id === id ? { ...x, finAbonnement: fin } : x)) }));
    noterEcole(id, `Abonnement renouvelé jusqu’au ${fin.split('-').reverse().join('/')} à ${e.prixParEleve} FCFA par élève et par mois.`);
    return fin;
  },
  /** Définitive : plus de connexion, plus de facture ; les factures émises restent dues. */
  resilier(id: string, motif: string) {
    plateforme.modifier((s) => ({ ...s, ecoles: s.ecoles.map((x) => (x.id === id && x.statut !== 'resiliee' ? { ...x, statut: 'resiliee', resiliation: { date: AUJOURDHUI, motif } } : x)) }));
    plateforme.modifier((s) => ({ ...s, factures: s.factures.filter((f) => !(f.ecoleId === id && f.etat === 'brouillon')) }));
    noterEcole(id, `Résiliée : ${motif}`);
  },
  acheterSms(id: string, nombre: number) {
    plateforme.modifier((s) => ({ ...s, ecoles: s.ecoles.map((e) => (e.id === id ? { ...e, smsRestants: e.smsRestants + nombre } : e)) }));
  },
  /** Brouillons de janvier pour les écoles actives qui n'en ont pas encore. */
  preparerFactures() {
    const s0 = plateforme.lire();
    const nouvelles: FactureSaas[] = s0.ecoles
      .filter((e) => e.statut === 'active' && !s0.factures.some((f) => f.ecoleId === e.id && f.periode === 'Janvier 2027'))
      .map((e) => ({ numero: `BROUILLON-${e.id}-2027-01`, ecoleId: e.id, periode: 'Janvier 2027', echeance: '2027-01-31', etat: 'brouillon', lignes: [ligneAbonnement('Janvier 2027', e.eleves, e.prixParEleve)], paiements: [], avoirs: [] }));
    plateforme.modifier((s) => ({ ...s, factures: [...nouvelles, ...s.factures] }));
    return nouvelles.length;
  },
  majLignes(numero: string, lignes: LigneFacture[]) {
    plateforme.modifier((s) => ({ ...s, factures: s.factures.map((f) => (f.numero === numero && f.etat === 'brouillon' ? { ...f, lignes } : f)) }));
  },
  supprimerBrouillon(numero: string) {
    plateforme.modifier((s) => ({ ...s, factures: s.factures.filter((f) => !(f.numero === numero && f.etat === 'brouillon')) }));
  },
  /** Numéro définitif attribué à l'émission, à la suite des factures de la période. */
  emettre(numero: string) {
    const s0 = plateforme.lire();
    const f = s0.factures.find((x) => x.numero === numero && x.etat === 'brouillon');
    if (!f) return numero;
    const [mois, annee] = f.periode === 'Janvier 2027' ? ['01', '2027'] : [AUJOURDHUI.slice(5, 7), AUJOURDHUI.slice(0, 4)];
    const prefixe = `FAC-SAAS-${annee}-${mois}-`;
    const rang = s0.factures.filter((x) => x.numero.startsWith(prefixe)).length + 1;
    const definitif = `${prefixe}${String(rang).padStart(3, '0')}`;
    plateforme.modifier((s) => ({ ...s, factures: s.factures.map((x) => (x.numero === numero ? { ...x, numero: definitif, etat: 'emise', emiseLe: AUJOURDHUI } : x)) }));
    return definitif;
  },
  emettreBrouillons() {
    const brouillons = plateforme.lire().factures.filter((f) => f.etat === 'brouillon');
    for (const f of brouillons) actionsPlateforme.emettre(f.numero);
    return brouillons.length;
  },
  enregistrerPaiement(numero: string, p: Omit<PaiementSaas, 'id'>) {
    const f = plateforme.lire().factures.find((x) => x.numero === numero);
    if (!f || f.etat !== 'emise' || p.montant <= 0 || p.montant > resteDu(f)) return false;
    plateforme.modifier((s) => ({ ...s, factures: s.factures.map((x) => (x.numero === numero ? { ...x, paiements: [...x.paiements, { ...p, id: nouvelId('ps') }] } : x)) }));
    return true;
  },
  /** L'avoir réduit le reste dû ; il ne dépasse jamais ce reste. */
  emettreAvoir(numero: string, montant: number, motif: string) {
    const f = plateforme.lire().factures.find((x) => x.numero === numero);
    if (!f || f.etat !== 'emise' || montant <= 0 || montant > resteDu(f)) return null;
    const avoir = { numero: `AV-SAAS-2026-${String(++numAvoir).padStart(3, '0')}`, date: AUJOURDHUI, montant, motif };
    plateforme.modifier((s) => ({ ...s, factures: s.factures.map((x) => (x.numero === numero ? { ...x, avoirs: [...x.avoirs, avoir] } : x)) }));
    return avoir.numero;
  },
  ouvrirTicket(t: Pick<Ticket, 'sujet' | 'description' | 'priorite'>) {
    const n = plateforme.lire().tickets.length + 190;
    plateforme.modifier((s) => ({
      ...s,
      tickets: [{ ...t, id: nouvelId('tk'), numero: `T-0${n + 3}`, ecoleId: ECOLE_COURANTE_ID, statut: 'ouvert', ouvertLe: AUJOURDHUI, echanges: [{ de: 'ecole', texte: t.description, date: '10/12' }] }, ...s.tickets],
    }));
  },
  repondre(id: string, de: 'ecole' | 'support', texte: string) {
    const statutApres = (t: Ticket): Ticket['statut'] => (de === 'support' ? (t.statut === 'ouvert' ? 'pris-en-charge' : t.statut) : t.statut === 'resolu' ? 'ouvert' : t.statut);
    plateforme.modifier((s) => ({
      ...s,
      tickets: s.tickets.map((t) => (t.id === id && t.statut !== 'ferme' ? { ...t, statut: statutApres(t), echanges: [...t.echanges, { de, texte, date: '10/12' }] } : t)),
    }));
  },
  prendreEnCharge(id: string) {
    plateforme.modifier((s) => ({ ...s, tickets: s.tickets.map((t) => (t.id === id && t.statut === 'ouvert' ? { ...t, statut: 'pris-en-charge' } : t)) }));
  },
  fermer(id: string) {
    plateforme.modifier((s) => ({ ...s, tickets: s.tickets.map((t) => (t.id === id ? { ...t, statut: 'ferme', fermeLe: AUJOURDHUI, acces: undefined } : t)) }));
  },
  accorderAcces(id: string, minutes: number, duree: string) {
    plateforme.modifier((s) => ({ ...s, tickets: s.tickets.map((t) => (t.id === id ? { ...t, acces: { jusqua: Date.now() + minutes * 60_000, duree } } : t)) }));
  },
  revoquerAcces(id: string) {
    plateforme.modifier((s) => ({ ...s, tickets: s.tickets.map((t) => (t.id === id ? { ...t, acces: undefined } : t)) }));
  },
  resoudre(id: string) {
    plateforme.modifier((s) => ({ ...s, tickets: s.tickets.map((t) => (t.id === id && t.statut !== 'ferme' ? { ...t, statut: 'resolu', acces: undefined } : t)) }));
  },
  planifierExport(type: ExportPlanifie['type'], format: ExportPlanifie['format']) {
    const id = nouvelId('x');
    plateforme.modifier((s) => ({ ...s, exports: [{ id, type, format, date: AUJOURDHUI, statut: 'en-cours' }, ...s.exports] }));
    setTimeout(() => plateforme.modifier((s) => ({ ...s, exports: s.exports.map((x) => (x.id === id ? { ...x, statut: 'pret' } : x)) })), 2500);
  },
};

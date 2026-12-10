import { AUJOURDHUI } from '../domain/format';
import { generateur } from './alea';
import { scolarite, type Niveau } from './scolarite';
import { creerStore, nouvelId } from './store';

export type ModePaiement = 'especes' | 'mtn-momo' | 'moov-money' | 'celtiis-cash';

export interface LigneFrais {
  libelle: string;
  montant: number;
  echeance: string;
  obligatoire: boolean;
}

export interface Grille {
  id: string;
  libelle: string;
  niveaux: Niveau[];
  statut: 'brouillon' | 'publiee';
  lignes: LigneFrais[];
  reductions: { fratrie: number; personnel: number; bourse: number };
}

export interface Tranche {
  libelle: string;
  echeance: string;
  montant: number;
  paye: number;
  statut: 'a-venir' | 'payee' | 'en-retard' | 'annulee';
}

export interface Imputation {
  tranche: string;
  montant: number;
}

export interface Recu {
  numero: string;
  date: string;
  heure: string;
  eleveId: string;
  montant: number;
  mode: ModePaiement;
  imputations: Imputation[];
  caissier: string;
  annule?: string;
}

export interface Depense {
  id: string;
  date: string;
  categorie: string;
  libelle: string;
  montant: number;
  auteur: string;
  origine?: 'Paie';
  justificatif?: string;
}

export interface Reduction {
  eleveId: string;
  montant: number;
  motif: string;
}

export const CATEGORIES_DEPENSES = ['Salaires (paie)', 'Fournitures', 'Entretien', 'Électricité et eau', 'Transport', 'Communication', 'Divers'];

const MATERNELLE: Niveau[] = ['Maternelle'];
const PRIMAIRE: Niveau[] = ['CI', 'CP', 'CE1', 'CE2', 'CM1', 'CM2'];

function grille(id: string, libelle: string, niveaux: Niveau[], scolariteAnnuelle: number, examen = 0): Grille {
  const t = (p: number) => Math.round((scolariteAnnuelle * p) / 1000) * 1000;
  return {
    id,
    libelle,
    niveaux,
    statut: 'publiee',
    lignes: [
      { libelle: 'Frais d’inscription', montant: 25_000, echeance: '2026-09-14', obligatoire: true },
      { libelle: 'Scolarité — tranche 1', montant: t(0.4), echeance: '2026-10-15', obligatoire: true },
      { libelle: 'Scolarité — tranche 2', montant: t(0.3), echeance: '2027-01-15', obligatoire: true },
      { libelle: 'Scolarité — tranche 3', montant: scolariteAnnuelle - t(0.4) - t(0.3), echeance: '2027-04-15', obligatoire: true },
      { libelle: 'Tenue scolaire', montant: 15_000, echeance: '2026-09-14', obligatoire: false },
      { libelle: 'Cantine (trimestre)', montant: 45_000, echeance: '2026-09-14', obligatoire: false },
      ...(examen ? [{ libelle: 'Frais d’examen', montant: examen, echeance: '2027-02-15', obligatoire: true }] : []),
    ],
    reductions: { fratrie: 10, personnel: 50, bourse: 0 },
  };
}

const grilles: Grille[] = [
  grille('g1', 'Maternelle', MATERNELLE, 120_000),
  grille('g2', 'Primaire', PRIMAIRE, 150_000),
  grille('g3', 'Collège (6e–4e)', ['6e', '5e', '4e'], 180_000),
  grille('g4', 'Classe d’examen BEPC (3e)', ['3e'], 180_000, 15_000),
  grille('g5', 'Lycée (2nde–1ère)', ['2nde', '1ère'], 210_000),
  grille('g6', 'Classe d’examen BAC (Tle)', ['Tle'], 210_000, 25_000),
  { ...grille('g7', 'Primaire 2027-2028 (projet)', PRIMAIRE, 160_000), statut: 'brouillon' },
];

// Montant déjà payé par élève (démo), en FCFA.
const r = generateur(31);
const payes: Record<string, number> = {};
for (const e of scolarite.lire().eleves) {
  const x = r.nombre();
  payes[e.id] = x < 0.68 ? -1 : x < 0.88 ? r.entier(3, 8) * 10_000 : 25_000;
}

const MODES: ModePaiement[] = ['especes', 'especes', 'mtn-momo', 'moov-money', 'celtiis-cash'];
const recus: Recu[] = [];
let numRecu = 4200;
let numMM = 1360;
const elevesClasses = scolarite.lire().eleves.filter((e) => e.classeId);
for (let i = 0; i < 26; i++) {
  const e = elevesClasses[(i * 37) % elevesClasses.length];
  const mode = r.choisir(MODES);
  const montant = r.entier(2, 9) * 5_000;
  const numero = mode === 'especes' ? `REC-P01-2026-${String(++numRecu).padStart(6, '0')}` : `REC-MM-2026-${String(++numMM).padStart(6, '0')}`;
  const jour = i < 9 ? AUJOURDHUI : `2026-12-0${9 - Math.floor((i - 9) / 6)}`;
  recus.push({
    numero,
    date: jour,
    heure: `${String(7 + Math.floor(i / 3) % 10).padStart(2, '0')}:${String((i * 13) % 60).padStart(2, '0')}`,
    eleveId: e.id,
    montant,
    mode,
    imputations: [{ tranche: 'Scolarité — tranche 1', montant }],
    caissier: 'Prisca Agossou',
  });
}

export const finance = creerStore({
  grilles,
  payes,
  reductions: [{ eleveId: 'e12', montant: 18_000, motif: 'Fratrie (2e enfant)' }] as Reduction[],
  recus,
  caisse: { ouverte: true, poste: 'Caisse principale (P01)', fond: 50_000, ouverteA: '07:45' } as { ouverte: boolean; poste: string; fond: number; ouverteA: string },
  depenses: [
    { id: 'd1', date: '2026-12-09', categorie: 'Fournitures', libelle: 'Rames de papier et craies', montant: 184_000, auteur: 'Comptable', justificatif: 'facture-1209.pdf' },
    { id: 'd2', date: '2026-12-08', categorie: 'Électricité et eau', libelle: 'Facture SBEE novembre', montant: 412_500, auteur: 'Comptable', justificatif: 'sbee-nov.pdf' },
    { id: 'd3', date: '2026-12-05', categorie: 'Entretien', libelle: 'Réparation pompe à eau', montant: 95_000, auteur: 'Intendant' },
    { id: 'd4', date: '2026-12-04', categorie: 'Transport', libelle: 'Carburant bus scolaire', montant: 120_000, auteur: 'Intendant' },
    { id: 'd5', date: '2026-11-30', categorie: 'Salaires (paie)', libelle: 'Paie de novembre 2026', montant: 14_720_000, auteur: 'Comptable', origine: 'Paie' },
    { id: 'd6', date: '2026-11-27', categorie: 'Communication', libelle: 'Recharge SMS et internet', montant: 65_000, auteur: 'Comptable' },
    { id: 'd7', date: '2026-11-20', categorie: 'Fournitures', libelle: 'Matériel de laboratoire', montant: 310_000, auteur: 'Comptable' },
    { id: 'd8', date: '2026-11-14', categorie: 'Entretien', libelle: 'Peinture salles B', montant: 450_000, auteur: 'Intendant' },
    { id: 'd9', date: '2026-11-08', categorie: 'Divers', libelle: 'Réception parents d’élèves', montant: 85_000, auteur: 'Comptable' },
    { id: 'd10', date: '2026-10-31', categorie: 'Salaires (paie)', libelle: 'Paie d’octobre 2026', montant: 14_650_000, auteur: 'Comptable', origine: 'Paie' },
  ] as Depense[],
});

export type EtatFinance = ReturnType<typeof finance.lire>;

export function grilleDe(niveau: Niveau | undefined, etat: EtatFinance = finance.lire()) {
  return etat.grilles.find((g) => g.statut === 'publiee' && niveau && g.niveaux.includes(niveau));
}

/** Échéancier d'un élève : tranches obligatoires de sa grille, paiements imputés dans l'ordre. */
export function echeancier(eleveId: string, etat: EtatFinance = finance.lire()): Tranche[] {
  const s = scolarite.lire();
  const e = s.eleves.find((x) => x.id === eleveId);
  const niveau = s.classes.find((c) => c.id === e?.classeId)?.niveau;
  const g = grilleDe(niveau, etat);
  if (!g) return [];
  const lignes = g.lignes.filter((l) => l.obligatoire);
  const reduction = etat.reductions.filter((x) => x.eleveId === eleveId).reduce((t, x) => t + x.montant, 0);
  const encaisse = etat.recus.filter((x) => x.eleveId === eleveId && !x.annule).reduce((t, x) => t + x.montant, 0);
  const base = etat.payes[eleveId];
  const dus = lignes.filter((l) => l.echeance <= AUJOURDHUI).reduce((t, l) => t + l.montant, 0);
  let dispo = (base === -1 || base === undefined ? dus : base) + encaisse;
  let resteReduction = reduction;
  return lignes.map((l) => {
    let montant = l.montant;
    // La réduction s'applique sur les dernières tranches de scolarité.
    if (l.libelle.includes('tranche 3') && resteReduction > 0) {
      const r2 = Math.min(resteReduction, montant);
      montant -= r2;
      resteReduction -= r2;
    }
    const paye = Math.min(montant, dispo);
    dispo -= paye;
    const statut: Tranche['statut'] = paye >= montant ? 'payee' : l.echeance < AUJOURDHUI ? 'en-retard' : 'a-venir';
    return { libelle: l.libelle, echeance: l.echeance, montant, paye, statut };
  });
}

export function soldeEleve(eleveId: string, etat?: EtatFinance) {
  const t = echeancier(eleveId, etat);
  const total = t.reduce((s, x) => s + x.montant, 0);
  const paye = t.reduce((s, x) => s + x.paye, 0);
  const retard = t.filter((x) => x.statut === 'en-retard').reduce((s, x) => s + x.montant - x.paye, 0);
  return { total, paye, reste: total - paye, retard };
}

export function impayesParClasse(etat?: EtatFinance) {
  const s = scolarite.lire();
  return s.classes
    .map((c) => {
      const eleves = s.eleves.filter((e) => e.classeId === c.id).map((e) => ({ eleve: e, ...soldeEleve(e.id, etat) }));
      const enRetard = eleves.filter((x) => x.retard > 0);
      return { classe: c, enRetard, montant: enRetard.reduce((t, x) => t + x.retard, 0) };
    })
    .filter((x) => x.enRetard.length > 0)
    .sort((a, b) => b.montant - a.montant);
}

/** Impute un montant sur les tranches non soldées, dans l'ordre. */
function imputer(eleveId: string, montant: number): Imputation[] {
  const res: Imputation[] = [];
  let reste = montant;
  for (const t of echeancier(eleveId)) {
    const du = t.montant - t.paye;
    if (du <= 0 || reste <= 0) continue;
    const m = Math.min(du, reste);
    res.push({ tranche: t.libelle, montant: m });
    reste -= m;
  }
  if (reste > 0) res.push({ tranche: 'Avance sur échéances futures', montant: reste });
  return res;
}

const heure = () => {
  const d = new Date();
  return `${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`;
};

export const actionsFinance = {
  publierGrille(g: Grille) {
    finance.modifier((s) => ({ ...s, grilles: s.grilles.map((x) => (x.id === g.id ? { ...g, statut: 'publiee' } : x)) }));
  },
  enregistrerGrille(g: Grille) {
    finance.modifier((s) => ({ ...s, grilles: s.grilles.map((x) => (x.id === g.id ? g : x)) }));
  },
  accorderReduction(eleveId: string, montant: number, motif: string) {
    finance.modifier((s) => ({ ...s, reductions: [...s.reductions, { eleveId, montant, motif }] }));
  },
  ouvrirCaisse(poste: string, fond: number) {
    finance.modifier((s) => ({ ...s, caisse: { ouverte: true, poste, fond, ouverteA: heure() } }));
  },
  cloturerCaisse() {
    finance.modifier((s) => ({ ...s, caisse: { ...s.caisse, ouverte: false } }));
  },
  encaisser(eleveId: string, montant: number, mode: ModePaiement): Recu {
    const s = finance.lire();
    const mm = mode !== 'especes';
    const n = s.recus.filter((x) => (mm ? x.mode !== 'especes' : x.mode === 'especes')).length + (mm ? 1361 : 4201);
    const recu: Recu = {
      numero: mm ? `REC-MM-2026-${String(n).padStart(6, '0')}` : `REC-P01-2026-${String(n).padStart(6, '0')}`,
      date: AUJOURDHUI,
      heure: heure(),
      eleveId,
      montant,
      mode,
      imputations: imputer(eleveId, montant),
      caissier: 'Prisca Agossou',
    };
    finance.modifier((x) => ({ ...x, recus: [recu, ...x.recus] }));
    return recu;
  },
  annulerRecu(numero: string, motif: string) {
    finance.modifier((s) => ({ ...s, recus: s.recus.map((x) => (x.numero === numero ? { ...x, annule: motif } : x)) }));
  },
  enregistrerDepense(d: Omit<Depense, 'id'>) {
    finance.modifier((s) => ({ ...s, depenses: [{ ...d, id: nouvelId('d') }, ...s.depenses] }));
  },
};

export const LIBELLE_MODE: Record<ModePaiement, string> = {
  especes: 'Espèces',
  'mtn-momo': 'MTN MoMo',
  'moov-money': 'Moov Money',
  'celtiis-cash': 'Celtiis Cash',
};

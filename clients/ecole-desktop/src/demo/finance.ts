import { AUJOURDHUI } from '../domain/format';
import { generateur } from './alea';
import { scolarite, type Niveau } from './scolarite';
import { creerStore, nouvelId } from './store';

/** Mode http : les échéances viennent de Finance au lieu d'être calculées depuis les grilles. */
const MODE_HTTP = (import.meta.env.VITE_API_MODE ?? 'demo') !== 'demo';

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
  /** Caisse hors ligne : reçu provisoire, remplacé par le reçu définitif à la synchronisation. */
  provisoire?: boolean;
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
  fournisseurId?: string;
}

export interface Fournisseur {
  id: string;
  nom: string;
  telephone: string;
  categorie: string;
  ifu?: string;
}

export interface LigneEcriture {
  compte: string;
  debit: number;
  credit: number;
}

export type Journal = 'CA' | 'MM' | 'BQ' | 'OD';

export interface Ecriture {
  id: string;
  numero: string;
  date: string;
  journal: Journal;
  libelle: string;
  lignes: LigneEcriture[];
  /** Écriture générée depuis un reçu ou une dépense : on annule la pièce d'origine, pas l'écriture. */
  auto?: boolean;
  contrePasseDe?: string;
}

export interface Reduction {
  eleveId: string;
  montant: number;
  motif: string;
}

export const CATEGORIES_DEPENSES = ['Salaires (paie)', 'Fournitures', 'Entretien', 'Électricité et eau', 'Loyer', 'Alimentation', 'Équipement', 'Transport', 'Communication', 'Divers'];

export const LIBELLE_JOURNAL: Record<Journal, string> = { CA: 'Caisse', MM: 'Mobile Money', BQ: 'Banque', OD: 'Opérations diverses' };

// Extrait du plan comptable SYSCOHADA révisé utilisé par l'école.
export const PLAN_COMPTABLE: Array<{ numero: string; libelle: string }> = [
  { numero: '101', libelle: 'Capital social' },
  { numero: '2441', libelle: 'Matériel de bureau' },
  { numero: '2841', libelle: 'Amortissements du matériel' },
  { numero: '401', libelle: 'Fournisseurs' },
  { numero: '411', libelle: 'Clients (familles)' },
  { numero: '421', libelle: 'Personnel, rémunérations dues' },
  { numero: '4711', libelle: 'Débiteurs et créditeurs divers' },
  { numero: '521', libelle: 'Banques' },
  { numero: '5211', libelle: 'Mobile Money (comptes opérateurs)' },
  { numero: '571', libelle: 'Caisse' },
  { numero: '6052', libelle: 'Eau et électricité' },
  { numero: '6055', libelle: 'Fournitures de bureau' },
  { numero: '618', libelle: 'Autres frais de transport' },
  { numero: '624', libelle: 'Entretien, réparations' },
  { numero: '628', libelle: 'Frais de télécommunications' },
  { numero: '638', libelle: 'Autres charges externes' },
  { numero: '661', libelle: 'Rémunérations du personnel' },
  { numero: '681', libelle: 'Dotations aux amortissements' },
  { numero: '706', libelle: 'Services vendus (scolarité)' },
  { numero: '7071', libelle: 'Ventes annexes (tenues, cantine)' },
  { numero: '71', libelle: 'Subventions d’exploitation' },
];

export const libelleCompte = (numero: string) => PLAN_COMPTABLE.find((c) => c.numero === numero)?.libelle ?? '';

const COMPTE_CATEGORIE: Record<string, string> = {
  'Salaires (paie)': '661',
  Fournitures: '6055',
  Entretien: '624',
  'Électricité et eau': '6052',
  Transport: '618',
  Communication: '628',
  Divers: '638',
};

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

const FOURNISSEUR_DEPENSE: Record<string, string> = { d1: 'fo1', d2: 'fo2', d3: 'fo4', d4: 'fo3', d7: 'fo1', d8: 'fo4' };

export const finance = creerStore({
  grilles,
  payes,
  reductions: [{ eleveId: 'e12', montant: 18_000, motif: 'Fratrie (2e enfant)' }] as Reduction[],
  recus,
  caisse: { ouverte: true, poste: 'Caisse principale (P01)', fond: 50_000, ouverteA: '07:45' } as { ouverte: boolean; poste: string; fond: number; ouverteA: string; sessionId?: string },
  // Mode http : échéances calculées par Finance, et échéancier de chaque élève (pour encaisser).
  echeancesApi: {} as Record<string, Tranche[]>,
  // Échéances telles que lues sur le serveur, avant les encaissements hors ligne en attente.
  echeancesBase: {} as Record<string, Tranche[]>,
  echeanciers: {} as Record<string, string>,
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
  ].map((d) => ({ ...d, fournisseurId: FOURNISSEUR_DEPENSE[d.id] })) as Depense[],
  fournisseurs: [
    { id: 'fo1', nom: 'Librairie Notre-Dame', telephone: '+229 01 97 12 34 56', categorie: 'Fournitures', ifu: '3201912345678' },
    { id: 'fo2', nom: 'SBEE', telephone: '+229 01 21 31 21 45', categorie: 'Électricité et eau', ifu: '3200000012345' },
    { id: 'fo3', nom: 'Station Jonquet Calavi', telephone: '+229 01 66 40 22 18', categorie: 'Transport' },
    { id: 'fo4', nom: 'Ets Houngbo et Fils', telephone: '+229 01 95 08 77 31', categorie: 'Entretien' },
  ] as Fournisseur[],
  // Plafonds annuels 2026-2027 par catégorie de dépense.
  budgets: {
    'Salaires (paie)': 180_000_000,
    Fournitures: 1_500_000,
    Entretien: 500_000,
    'Électricité et eau': 2_400_000,
    Transport: 900_000,
    Communication: 300_000,
    Divers: 400_000,
  } as Record<string, number>,
  // Frais facultatifs choisis par élève (libellés des lignes de sa grille).
  fraisChoisis: Object.fromEntries(
    elevesClasses
      .filter((e) => payes[e.id] === -1)
      .slice(5, 25)
      .map((e, i) => [e.id, i % 3 === 0 ? ['Tenue scolaire', 'Cantine (trimestre)'] : i % 3 === 1 ? ['Cantine (trimestre)'] : ['Tenue scolaire']]),
  ) as Record<string, string[]>,
  // Écritures saisies à la main (journal OD). Les autres sont générées depuis les reçus et les dépenses.
  ecritures: [
    { id: 'ec1', numero: 'OD-2026-0001', date: '2026-09-01', journal: 'OD', libelle: 'Subvention de l’État — 1er versement', lignes: [{ compte: '521', debit: 2_000_000, credit: 0 }, { compte: '71', debit: 0, credit: 2_000_000 }] },
    { id: 'ec2', numero: 'OD-2026-0002', date: '2026-11-30', journal: 'OD', libelle: 'Dotation aux amortissements — novembre', lignes: [{ compte: '681', debit: 85_000, credit: 0 }, { compte: '2841', debit: 0, credit: 85_000 }] },
    { id: 'ec3', numero: 'OD-2026-0003', date: '2026-12-06', journal: 'OD', libelle: 'Versement de la caisse en banque', lignes: [{ compte: '521', debit: 500_000, credit: 0 }, { compte: '571', debit: 0, credit: 500_000 }] },
  ] as Ecriture[],
});

export type EtatFinance = ReturnType<typeof finance.lire>;

export function grilleDe(niveau: Niveau | undefined, etat: EtatFinance = finance.lire()) {
  return etat.grilles.find((g) => g.statut === 'publiee' && niveau && g.niveaux.includes(niveau));
}

const estScolarite = (l: LigneFrais) => l.libelle.startsWith('Scolarité');

/** Échéancier d'un élève : tranches obligatoires et frais facultatifs choisis, paiements imputés dans l'ordre des échéances. */
export function echeancier(eleveId: string, etat: EtatFinance = finance.lire()): Tranche[] {
  if (MODE_HTTP) return etat.echeancesApi[eleveId] ?? [];
  const s = scolarite.lire();
  const e = s.eleves.find((x) => x.id === eleveId);
  const niveau = s.classes.find((c) => c.id === e?.classeId)?.niveau;
  const g = grilleDe(niveau, etat);
  if (!g) return [];
  const choisis = etat.fraisChoisis[eleveId] ?? [];
  const lignes = g.lignes.filter((l) => l.obligatoire || choisis.includes(l.libelle)).sort((a, b) => a.echeance.localeCompare(b.echeance));
  const reduction = etat.reductions.filter((x) => x.eleveId === eleveId).reduce((t, x) => t + x.montant, 0);
  // La réduction s'impute sur les dernières tranches de scolarité.
  const montants = lignes.map((l) => l.montant);
  let resteReduction = reduction;
  for (let i = lignes.length - 1; i >= 0 && resteReduction > 0; i--) {
    if (!estScolarite(lignes[i])) continue;
    const r2 = Math.min(resteReduction, montants[i]);
    montants[i] -= r2;
    resteReduction -= r2;
  }
  const encaisse = etat.recus.filter((x) => x.eleveId === eleveId && !x.annule).reduce((t, x) => t + x.montant, 0);
  const base = etat.payes[eleveId];
  const dus = lignes.filter((l) => l.echeance <= AUJOURDHUI).reduce((t, l) => t + l.montant, 0);
  let dispo = (base === -1 || base === undefined ? dus : base) + encaisse;
  return lignes.map((l, i) => {
    const montant = montants[i];
    const paye = Math.min(montant, dispo);
    dispo -= paye;
    const statut: Tranche['statut'] = paye >= montant ? 'payee' : l.echeance < AUJOURDHUI ? 'en-retard' : 'a-venir';
    return { libelle: l.libelle, echeance: l.echeance, montant, paye, statut };
  });
}

export const fraisFacultatifs = (g: Grille) => g.lignes.filter((l) => !l.obligatoire);
export const scolariteAnnuelle = (g: Grille) => g.lignes.filter(estScolarite).reduce((t, l) => t + l.montant, 0);

export type MotifReduction = keyof Grille['reductions'];
export const LIBELLE_REDUCTION: Record<MotifReduction, string> = { fratrie: 'Fratrie', personnel: 'Enfant du personnel', bourse: 'Bourse' };

/** Réductions non cumulables : seule la plus forte s'applique, sur la scolarité. */
export function reductionRetenue(g: Grille, motifs: MotifReduction[]) {
  const base = scolariteAnnuelle(g);
  const candidates = motifs
    .map((motif) => ({ motif, taux: g.reductions[motif], montant: Math.round((base * g.reductions[motif]) / 100 / 500) * 500 }))
    .filter((c) => c.montant > 0)
    .sort((a, b) => b.montant - a.montant);
  return candidates[0] ?? null;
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

export const DEBUT_ANNEE = '2026-09-01';

/** Consommation de chaque budget sur l'année scolaire en cours. */
export function budgetsParCategorie(etat: EtatFinance = finance.lire()) {
  return CATEGORIES_DEPENSES.map((categorie) => {
    const plafond = etat.budgets[categorie] ?? 0;
    const consomme = etat.depenses.filter((d) => d.categorie === categorie && d.date >= DEBUT_ANNEE).reduce((t, d) => t + d.montant, 0);
    return { categorie, plafond, consomme, depasse: plafond > 0 && consomme > plafond };
  });
}

export const normaliserTelephone = (t: string) => t.replace(/[\s.-]/g, '');

export function erreurFournisseur(f: { nom: string; telephone: string; categorie: string }, existants: Fournisseur[]) {
  if (f.nom.trim().length < 2) return 'Le nom est obligatoire.';
  if (existants.some((x) => x.nom.trim().toLowerCase() === f.nom.trim().toLowerCase())) return 'Ce fournisseur existe déjà.';
  if (!/^(\+229)?01\d{8}$/.test(normaliserTelephone(f.telephone))) return 'Numéro béninois attendu : 01 suivi de 8 chiffres.';
  if (!f.categorie) return 'Choisissez une catégorie.';
  return null;
}

const totalDebit = (l: LigneEcriture[]) => l.reduce((t, x) => t + x.debit, 0);
const totalCredit = (l: LigneEcriture[]) => l.reduce((t, x) => t + x.credit, 0);
export const totauxEcriture = (l: LigneEcriture[]) => ({ debit: totalDebit(l), credit: totalCredit(l) });

/** Contrôle d'une écriture saisie : au moins deux lignes, comptes connus, total débit = total crédit. */
export function erreurEcriture(e: { date: string; libelle: string; lignes: LigneEcriture[] }) {
  if (!e.date) return 'La date est obligatoire.';
  if (e.libelle.trim().length < 3) return 'Le libellé est obligatoire.';
  const lignes = e.lignes.filter((l) => l.compte || l.debit || l.credit);
  if (lignes.length < 2) return 'Une écriture compte au moins deux lignes.';
  for (const l of lignes) {
    if (!PLAN_COMPTABLE.some((c) => c.numero === l.compte)) return 'Chaque ligne doit avoir un compte du plan.';
    if (l.debit < 0 || l.credit < 0) return 'Les montants sont positifs.';
    if ((l.debit > 0) === (l.credit > 0)) return 'Chaque ligne porte soit un débit, soit un crédit.';
  }
  const t = totauxEcriture(lignes);
  if (t.debit !== t.credit) return `Écriture déséquilibrée : débit ${t.debit} ≠ crédit ${t.credit}.`;
  return null;
}

/** Toutes les écritures : saisies à la main, et générées depuis les reçus et les dépenses. */
export function toutesEcritures(etat: EtatFinance = finance.lire()): Ecriture[] {
  const eleves = scolarite.lire().eleves;
  const auto: Ecriture[] = [];
  for (const r of etat.recus) {
    const tresorerie = r.mode === 'especes' ? '571' : '5211';
    const matricule = eleves.find((e) => e.id === r.eleveId)?.matricule ?? '';
    const journal: Journal = r.mode === 'especes' ? 'CA' : 'MM';
    auto.push({ id: `r-${r.numero}`, numero: r.numero, date: r.date, journal, libelle: `Encaissement scolarité ${matricule}`, auto: true, lignes: [{ compte: tresorerie, debit: r.montant, credit: 0 }, { compte: '706', debit: 0, credit: r.montant }] });
    if (r.annule) {
      auto.push({ id: `ra-${r.numero}`, numero: `${r.numero}-A`, date: r.date, journal, libelle: `Annulation du reçu ${r.numero}`, auto: true, contrePasseDe: `r-${r.numero}`, lignes: [{ compte: tresorerie, debit: 0, credit: r.montant }, { compte: '706', debit: r.montant, credit: 0 }] });
    }
  }
  for (const d of etat.depenses) {
    const fournisseur = etat.fournisseurs.find((f) => f.id === d.fournisseurId)?.nom;
    auto.push({ id: `d-${d.id}`, numero: `BQ-${d.date.slice(0, 4)}-${d.id.toUpperCase()}`, date: d.date, journal: 'BQ', libelle: fournisseur ? `${d.libelle} — ${fournisseur}` : d.libelle, auto: true, lignes: [{ compte: COMPTE_CATEGORIE[d.categorie] ?? '638', debit: d.montant, credit: 0 }, { compte: '521', debit: 0, credit: d.montant }] });
  }
  return [...etat.ecritures, ...auto].sort((a, b) => b.date.localeCompare(a.date) || b.numero.localeCompare(a.numero));
}

export function contrePasseePar(id: string, etat: EtatFinance = finance.lire()) {
  return etat.ecritures.find((e) => e.contrePasseDe === id);
}

/** Une écriture saisie se contre-passe une seule fois ; une écriture générée s'annule depuis sa pièce. */
export function peutContrePasser(e: Ecriture, etat: EtatFinance = finance.lire()) {
  return !e.auto && !e.contrePasseDe && !contrePasseePar(e.id, etat);
}

const prochainNumeroOD = (etat: EtatFinance) => `OD-2026-${String(etat.ecritures.length + 1).padStart(4, '0')}`;

export const actionsFinance = {
  publierGrille(g: Grille) {
    finance.modifier((s) => ({ ...s, grilles: s.grilles.map((x) => (x.id === g.id ? { ...g, statut: 'publiee' } : x)) }));
  },
  /** Nouvelle grille en brouillon, avec les frais habituels à 0 FCFA. */
  creerGrille(libelle: string, niveaux: Niveau[]) {
    const id = nouvelId('g');
    const lignes: LigneFrais[] = [
      { libelle: 'Frais d’inscription', montant: 0, echeance: '2026-09-14', obligatoire: true },
      { libelle: 'Scolarité — 1re tranche', montant: 0, echeance: '2026-10-15', obligatoire: true },
      { libelle: 'Scolarité — 2e tranche', montant: 0, echeance: '2027-01-15', obligatoire: true },
      { libelle: 'Scolarité — 3e tranche', montant: 0, echeance: '2027-04-15', obligatoire: true },
    ];
    finance.modifier((s) => ({ ...s, grilles: [...s.grilles, { id, libelle, niveaux, statut: 'brouillon', lignes, reductions: { fratrie: 10, personnel: 50, bourse: 0 } }] }));
    return id;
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
  choisirFrais(eleveId: string, libelles: string[]) {
    finance.modifier((s) => ({ ...s, fraisChoisis: { ...s.fraisChoisis, [eleveId]: libelles } }));
  },
  /** Choix faits à l'inscription : frais facultatifs, et la réduction la plus forte si l'élève n'en a pas déjà. */
  fixerFraisInscription(eleveId: string, grille: Grille, choisis: string[], motifs: MotifReduction[]) {
    actionsFinance.choisirFrais(eleveId, choisis);
    if (finance.lire().reductions.some((r) => r.eleveId === eleveId)) return null;
    const retenue = reductionRetenue(grille, motifs);
    if (retenue) actionsFinance.accorderReduction(eleveId, retenue.montant, `${LIBELLE_REDUCTION[retenue.motif]} (${retenue.taux} %)`);
    return retenue;
  },
  ajouterFournisseur(f: Omit<Fournisseur, 'id'>) {
    const s = finance.lire();
    if (erreurFournisseur(f, s.fournisseurs)) return null;
    const id = nouvelId('fo');
    finance.modifier((x) => ({ ...x, fournisseurs: [...x.fournisseurs, { ...f, id, nom: f.nom.trim() }] }));
    return id;
  },
  fixerBudget(categorie: string, plafond: number) {
    if (plafond < 0) return;
    finance.modifier((s) => ({ ...s, budgets: { ...s.budgets, [categorie]: plafond } }));
  },
  /** Enregistre une écriture équilibrée ; renvoie son numéro, ou null si elle est invalide. */
  saisirEcriture(e: { date: string; libelle: string; lignes: LigneEcriture[] }) {
    if (erreurEcriture(e)) return null;
    const s = finance.lire();
    const numero = prochainNumeroOD(s);
    const lignes = e.lignes.filter((l) => l.compte || l.debit || l.credit);
    finance.modifier((x) => ({ ...x, ecritures: [...x.ecritures, { id: nouvelId('ec'), numero, date: e.date, journal: 'OD', libelle: e.libelle.trim(), lignes }] }));
    return numero;
  },
  /** Passe l'écriture inverse (débits et crédits échangés) à la date donnée. */
  contrePasser(id: string, date: string) {
    const s = finance.lire();
    const e = s.ecritures.find((x) => x.id === id);
    if (!e || !peutContrePasser(e, s) || date < e.date) return null;
    const numero = prochainNumeroOD(s);
    const inverse: Ecriture = {
      id: nouvelId('ec'),
      numero,
      date,
      journal: 'OD',
      libelle: `Contre-passation de ${e.numero}`,
      contrePasseDe: e.id,
      lignes: e.lignes.map((l) => ({ compte: l.compte, debit: l.credit, credit: l.debit })),
    };
    finance.modifier((x) => ({ ...x, ecritures: [...x.ecritures, inverse] }));
    return numero;
  },
};

export const LIBELLE_MODE: Record<ModePaiement, string> = {
  especes: 'Espèces',
  'mtn-momo': 'MTN MoMo',
  'moov-money': 'Moov Money',
  'celtiis-cash': 'Celtiis Cash',
};

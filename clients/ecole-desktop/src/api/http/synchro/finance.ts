import { notifier } from '../../../components/toast';
import { ErreurApi } from '../erreurs';
import { passerelle } from '../passerelle';
import { estErreurReseau, reseau } from '../reseau';
import { appliquerAttente, mettreEnAttente, rejouer } from './caisseHorsLigne';
import { finance, type Depense, type Grille, type LigneFrais, type ModePaiement, type Recu, type Tranche } from '../../../demo/finance';
import { scolarite, type AnneeScolaire } from '../../../demo/scolarite';
import { fraisInscriptionPayes, NIVEAUX, NIVEAUX_API } from './scolarite';

const BASE = '/api/finance/v1';

interface GrilleApi {
  id: string;
  anneeScolaireId: string;
  niveau: string;
  publiee: boolean;
  frais: Array<{ type: string; libelle: string; montant: number; nombreEcheances: number; obligatoire: boolean }>;
  reductions: Array<{ type: 'Fratrie' | 'EnfantDuPersonnel' | 'Bourse'; taux: number }>;
}

interface EcheanceApi {
  eleveId: string;
  echeancierId: string;
  libelle: string;
  montant: number;
  paye: number;
  dateLimite: string;
  statut: 'AVenir' | 'EnRetard' | 'Payee';
}

export interface RecuApi {
  numero: string;
  emisLe: string;
  eleveId: string;
  montant: number;
  mode: 'Especes' | 'MobileMoney';
  operateur: 'Mtn' | 'Moov' | 'Celtiis' | null;
  poste: string | null;
  motifAnnulation: string | null;
  imputations: Array<{ echeance: string; montant: number }>;
}

interface SessionApi {
  id: string;
  poste: string;
  fondInitial: number;
  ouverteLe: string;
}

interface DepenseApi {
  id: string;
  date: string;
  categorie: string;
  libelle: string;
  montant: number;
  justificatif: string | null;
  fournisseurId: string | null;
}

export const STATUTS_ECHEANCE: Record<string, Tranche['statut']> = { AVenir: 'a-venir', EnRetard: 'en-retard', Payee: 'payee' };
const OPERATEURS: Record<string, ModePaiement> = { Mtn: 'mtn-momo', Moov: 'moov-money', Celtiis: 'celtiis-cash' };
const POSTES: Record<string, string> = { P01: 'Caisse principale (P01)', P02: 'Caisse annexe (P02)' };
const CATEGORIES: Record<string, string> = {
  Fournitures: 'Fournitures',
  Entretien: 'Entretien',
  Energie: 'Électricité et eau',
  Loyer: 'Loyer',
  Transport: 'Transport',
  Alimentation: 'Alimentation',
  Equipement: 'Équipement',
  Communication: 'Communication',
  Salaires: 'Salaires (paie)',
  Autre: 'Divers',
};
const CATEGORIES_API = Object.fromEntries(Object.entries(CATEGORIES).map(([api, libelle]) => [libelle, api]));
const REDUCTIONS = { Fratrie: 'fratrie', EnfantDuPersonnel: 'personnel', Bourse: 'bourse' } as const;

const deuxChiffres = (n: number) => String(n).padStart(2, '0');
const dateLocale = (d: Date) => `${d.getFullYear()}-${deuxChiffres(d.getMonth() + 1)}-${deuxChiffres(d.getDate())}`;
const heureLocale = (d: Date) => `${deuxChiffres(d.getHours())}:${deuxChiffres(d.getMinutes())}`;
const anneeOuverte = () => scolarite.lire().annees.find((a) => a.statut === 'ouverte');

/** Un frais en N échéances devient N lignes « — tranche k », dues au début de chaque période. */
function versLignes(f: GrilleApi['frais'][number], annee?: AnneeScolaire): LigneFrais[] {
  const debut = (i: number) => annee?.periodes[i]?.debut ?? annee?.debut ?? '';
  if (f.nombreEcheances <= 1) return [{ libelle: f.libelle, montant: f.montant, echeance: f.type === 'Inscription' ? (annee?.debut ?? '') : debut(0), obligatoire: f.obligatoire }];
  const part = Math.floor(f.montant / f.nombreEcheances);
  return Array.from({ length: f.nombreEcheances }, (_, i) => ({
    libelle: `${f.libelle} — tranche ${i + 1}`,
    montant: i === f.nombreEcheances - 1 ? f.montant - part * i : part,
    echeance: debut(i),
    obligatoire: f.obligatoire,
  }));
}

const versGrille = (g: GrilleApi, annee?: AnneeScolaire): Grille => {
  const niveau = NIVEAUX[g.niveau] ?? 'CI';
  const reductions = { fratrie: 0, personnel: 0, bourse: 0 };
  for (const r of g.reductions) reductions[REDUCTIONS[r.type]] = r.taux;
  return { id: g.id, libelle: `Grille ${niveau}`, niveaux: [niveau], statut: g.publiee ? 'publiee' : 'brouillon', lignes: g.frais.flatMap((f) => versLignes(f, annee)), reductions };
};

const typeFrais = (libelle: string) => {
  const l = libelle.toLowerCase();
  if (l.includes('inscription')) return 'Inscription';
  if (l.startsWith('scolarit')) return 'Scolarite';
  if (l.includes('cantine')) return 'Cantine';
  if (l.includes('transport')) return 'Transport';
  if (l.includes('tenue')) return 'Tenue';
  if (l.includes('fourniture')) return 'Fournitures';
  if (l.includes('examen')) return 'Examen';
  return 'Autre';
};

/** Inverse de versLignes : les tranches d'un même frais redeviennent un frais en N échéances. */
function versFrais(g: Grille) {
  const frais = new Map<string, { type: string; libelle: string; montant: number; nombreEcheances: number; obligatoire: boolean }>();
  for (const l of g.lignes) {
    const libelle = l.libelle.replace(/\s+—\s+(tranche \d+|\d+(re|e) tranche)$/i, '').trim();
    const f = frais.get(libelle) ?? { type: typeFrais(libelle), libelle, montant: 0, nombreEcheances: 0, obligatoire: l.obligatoire };
    f.montant += l.montant;
    f.nombreEcheances += 1;
    frais.set(libelle, f);
  }
  const reductions = [
    { type: 'Fratrie', taux: g.reductions.fratrie, fraisConcernes: ['Scolarite'], rangMinimal: 2 },
    { type: 'EnfantDuPersonnel', taux: g.reductions.personnel, fraisConcernes: ['Scolarite'], rangMinimal: 1 },
    { type: 'Bourse', taux: g.reductions.bourse, fraisConcernes: ['Scolarite'], rangMinimal: 1 },
  ].filter((r) => r.taux > 0);
  return { frais: [...frais.values()], reductions };
}

export const versRecu = (r: RecuApi): Recu => {
  const emis = new Date(r.emisLe);
  return {
    numero: r.numero,
    date: dateLocale(emis),
    heure: heureLocale(emis),
    eleveId: r.eleveId,
    montant: r.montant,
    mode: r.mode === 'Especes' ? 'especes' : (OPERATEURS[r.operateur ?? ''] ?? 'mtn-momo'),
    imputations: r.imputations.map((i) => ({ tranche: i.echeance, montant: i.montant })),
    caissier: r.poste ? (POSTES[r.poste] ?? `Poste ${r.poste}`) : 'Mobile Money',
    ...(r.motifAnnulation ? { annule: r.motifAnnulation } : {}),
  };
};

const versDepense = (d: DepenseApi): Depense => ({
  id: d.id,
  date: d.date,
  categorie: CATEGORIES[d.categorie] ?? 'Divers',
  libelle: d.libelle,
  montant: d.montant,
  auteur: 'Comptable',
  ...(d.justificatif ? { justificatif: d.justificatif } : {}),
  ...(d.fournisseurId ? { fournisseurId: d.fournisseurId } : {}),
  ...(d.categorie === 'Salaires' ? { origine: 'Paie' } : {}),
});

async function chargerGrilles() {
  const annee = anneeOuverte();
  const grilles = await passerelle.get<GrilleApi[]>(`${BASE}/grilles-tarifaires${annee ? `?anneeId=${annee.id}` : ''}`);
  finance.modifier((f) => ({ ...f, grilles: grilles.map((g) => versGrille(g, annee)) }));
}

async function chargerEcheances() {
  const echeances = await passerelle.get<EcheanceApi[]>(`${BASE}/echeances`);
  const parEleve: Record<string, Tranche[]> = {};
  const echeanciers: Record<string, string> = {};
  for (const e of echeances) {
    (parEleve[e.eleveId] ??= []).push({ libelle: e.libelle, echeance: e.dateLimite, montant: e.montant, paye: e.paye, statut: STATUTS_ECHEANCE[e.statut] ?? 'a-venir' });
    echeanciers[e.eleveId] ??= e.echeancierId;
  }
  finance.modifier((f) => ({ ...f, echeancesBase: parEleve, echeancesApi: parEleve, echeanciers }));
  appliquerAttente();
  scolarite.modifier((s) => ({ ...s, inscriptions: s.inscriptions.map((i) => ({ ...i, fraisPayes: fraisInscriptionPayes(i.eleveId) })) }));
}

async function chargerRecus() {
  const debut = anneeOuverte()?.debut;
  const recus = await passerelle.get<RecuApi[]>(`${BASE}/recus${debut ? `?depuis=${debut}` : ''}`);
  finance.modifier((f) => ({ ...f, recus: recus.map(versRecu) }));
  appliquerAttente();
}

async function chargerCaisse() {
  try {
    const s = await passerelle.get<SessionApi>(`${BASE}/caisses/sessions/courante`);
    const ouverte = new Date(s.ouverteLe);
    finance.modifier((f) => ({ ...f, caisse: { ouverte: true, poste: POSTES[s.poste] ?? `Poste ${s.poste}`, fond: s.fondInitial, ouverteA: heureLocale(ouverte), sessionId: s.id } }));
  } catch (e) {
    if (!(e instanceof ErreurApi && e.statut === 404)) throw e;
    finance.modifier((f) => ({ ...f, caisse: { ouverte: false, poste: '', fond: 0, ouverteA: '' } }));
  }
}

async function chargerDepenses() {
  const depenses = await passerelle.get<DepenseApi[]>(`${BASE}/depenses`);
  finance.modifier((f) => ({ ...f, depenses: depenses.map(versDepense) }));
}

/** Lectures autorisées par rôle (attributs [Autoriser] des requêtes Finance). */
const LECTURES: Record<string, Array<() => Promise<void>>> = {
  caissier: [chargerGrilles, chargerEcheances, chargerRecus, chargerCaisse],
  comptable: [chargerGrilles, chargerEcheances, chargerRecus, chargerDepenses],
  directeur: [chargerGrilles, chargerEcheances, chargerRecus, chargerDepenses],
  fondateur: [chargerGrilles, chargerEcheances, chargerRecus, chargerDepenses],
  secretaire: [chargerGrilles, chargerEcheances],
};

/** À appeler après chargerScolarite : les grilles datent leurs tranches avec l'année ouverte. */
export async function chargerFinance(role: string) {
  await Promise.all((LECTURES[role] ?? []).map((lire) => lire()));
}

/** Libellé de frais sans le suffixe de tranche ajouté par versLignes. */
export const fraisDeLaLigne = (libelle: string) => libelle.split(' — tranche')[0];

/** Frais facultatifs déjà facturés à l'élève : les tranches du serveur portent le libellé du frais. */
export const facultatifsFactures = (eleveId: string, libelles: string[]) => {
  const tranches = finance.lire().echeancesApi[eleveId] ?? [];
  return libelles.filter((l) => {
    const base = fraisDeLaLigne(l);
    return tranches.some((t) => t.libelle === base || t.libelle.startsWith(`${base} (`));
  });
};

const echeancierDe = (eleveId: string) => {
  const id = finance.lire().echeanciers[eleveId];
  if (!id) throw new ErreurApi(404, 'Aucun échéancier pour cet élève : son inscription n’est pas encore validée.');
  return id;
};

const posteDe = (libelle: string) => /\((\w+)\)/.exec(libelle)?.[1] ?? libelle;

/** Écritures Finance sur la passerelle ; les données touchées sont relues après chaque écriture. */
export const financeHttp = {
  async ouvrirCaisse(poste: string, fond: number) {
    await passerelle.post(`${BASE}/caisses/sessions`, { poste: posteDe(poste), fondInitial: fond });
    await chargerCaisse();
  },

  async cloturerCaisse(montantCompte: number) {
    const session = finance.lire().caisse.sessionId;
    if (!session) throw new ErreurApi(404, 'Aucune session de caisse ouverte.');
    await passerelle.post(`${BASE}/caisses/sessions/${session}/cloture`, { montantCompte });
    await chargerCaisse();
  },

  /**
   * Espèces sur la session ouverte. Sans connexion, l'encaissement part en file avec un reçu provisoire ;
   * la clé est créée avant l'envoi pour qu'un envoi coupé en route ne soit pas compté deux fois au rejeu.
   */
  async encaisser(eleveId: string, montant: number): Promise<{ numero: string; provisoire: boolean }> {
    const saisie = { cle: crypto.randomUUID(), saisieLe: new Date().toISOString(), eleveId, echeancierId: echeancierDe(eleveId), montant, poste: posteDe(finance.lire().caisse.poste) };
    if (!reseau.lire().joignable) return { numero: mettreEnAttente(saisie), provisoire: true };
    try {
      const recu = await passerelle.post<{ numeroRecu: string }>(
        `${BASE}/encaissements/especes`,
        { saisieLe: saisie.saisieLe, echeancierId: saisie.echeancierId, montant },
        { cleIdempotence: saisie.cle },
      );
      await Promise.all([chargerRecus(), chargerEcheances()]);
      return { numero: recu.numeroRecu, provisoire: false };
    } catch (e) {
      if (estErreurReseau(e)) return { numero: mettreEnAttente(saisie), provisoire: true };
      throw e;
    }
  },

  /** Rejoue les encaissements hors ligne du caissier, puis relit reçus et soldes. */
  async synchroniserCaisse() {
    const bilan = await rejouer();
    if (bilan.reussis.length > 0) {
      await Promise.all([chargerRecus(), chargerEcheances()]).catch(() => undefined);
      const n = bilan.reussis.length;
      notifier(`${n} encaissement${n > 1 ? 's' : ''} hors ligne synchronisé${n > 1 ? 's' : ''} : reçus définitifs émis.`);
    }
    if (bilan.echecs > 0) notifier(`${bilan.echecs} encaissement${bilan.echecs > 1 ? 's' : ''} refusé${bilan.echecs > 1 ? 's' : ''} par le serveur : voir la caisse.`, 'critique');
    return bilan;
  },

  /** Mobile Money au guichet : demande envoyée au téléphone du payeur, suivie jusqu'à l'issue (simulateur local : 3 s). */
  async encaisserMobileMoney(eleveId: string, montant: number, operateur: ModePaiement, numero: string): Promise<{ reussi: boolean; recu: string | null }> {
    const api: Partial<Record<ModePaiement, string>> = { 'mtn-momo': 'Mtn', 'moov-money': 'Moov', 'celtiis-cash': 'Celtiis' };
    const id = await passerelle.post<string>(`${BASE}/paiements/mobile-money`, { echeancierId: echeancierDe(eleveId), montant, operateur: api[operateur] ?? 'Mtn', numeroPayeur: numero });
    for (let essai = 0; essai < 60; essai++) {
      await new Promise((r) => setTimeout(r, 1500));
      const p = await passerelle.get<{ statut: string; numeroRecu: string | null }>(`${BASE}/paiements/${id}`);
      if (p.statut === 'Initie') continue;
      await Promise.all([chargerRecus(), chargerEcheances()]);
      return { reussi: p.statut === 'Confirme', recu: p.numeroRecu };
    }
    return { reussi: false, recu: null };
  },

  async annulerRecu(numero: string, motif: string) {
    await passerelle.post(`${BASE}/recus/${encodeURIComponent(numero)}/annulation`, { motif });
    await Promise.all([chargerRecus(), chargerEcheances()]);
  },

  async enregistrerDepense(d: Omit<Depense, 'id'>) {
    await passerelle.post(`${BASE}/depenses`, { categorie: CATEGORIES_API[d.categorie] ?? 'Autre', libelle: d.libelle, montant: d.montant, date: d.date, justificatif: d.justificatif ?? null });
    await chargerDepenses();
  },

  /** Une grille Finance par niveau : le brouillon est remplacé pour chacun des niveaux de la grille. */
  async enregistrerGrille(g: Grille, publier = false) {
    const annee = anneeOuverte();
    if (!annee) throw new ErreurApi(409, 'Aucune année scolaire ouverte.');
    const corps = versFrais(g);
    for (const niveau of g.niveaux) {
      const chemin = `${BASE}/grilles-tarifaires/${annee.id}/${NIVEAUX_API[niveau]}`;
      await passerelle.put(chemin, corps);
      if (publier) await passerelle.post(`${chemin}/publication`);
    }
    await chargerGrilles();
  },

  /** Libellés des lignes facultatives choisies ; le serveur ajoute ou annule les tranches. */
  async choisirFrais(eleveId: string, libelles: string[]) {
    const classeId = scolarite.lire().eleves.find((e) => e.id === eleveId)?.classeId;
    if (!classeId) throw new ErreurApi(409, 'L’élève n’a pas de classe.');
    const types = [...new Set(libelles.map((l) => typeFrais(fraisDeLaLigne(l))))];
    await passerelle.put(`${BASE}/echeanciers/${echeancierDe(eleveId)}/frais-facultatifs`, { classeId, types });
    await chargerEcheances();
  },

  async accorderReduction(eleveId: string, montant: number, motif: string) {
    await passerelle.post(`${BASE}/echeanciers/${echeancierDe(eleveId)}/reductions`, { type: 'Scolarite', montant, motif });
    await chargerEcheances();
  },
};

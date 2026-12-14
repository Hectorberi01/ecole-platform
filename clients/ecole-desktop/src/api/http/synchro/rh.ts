import { AUJOURDHUI } from '../../../domain/format';
import { ErreurApi } from '../erreurs';
import { passerelle } from '../passerelle';
import { rh, type Avance, type Bulletin, type Conge, type Contrat, type Employe, type FeuilleHeures, type PeriodePaie } from '../../../demo/rh';
import { scolarite } from '../../../demo/scolarite';

const BASE = '/api/rh/v1';

interface DossierApi {
  id: string;
  nom: string;
  prenoms: string;
  postes: string[];
  dateEmbauche: string;
  dateSortie: string | null;
  actif: boolean;
  utilisateurId: string | null;
  contrats: Array<{ id: string; type: 'Titulaire' | 'Cdd' | 'Vacataire'; salaireMensuel: number | null; tauxHoraire: number | null; debut: string; fin: string | null; enCours: boolean }>;
}

interface CongeApi {
  id: string;
  employeId: string;
  type: string;
  debut: string;
  fin: string;
  statut: 'Demande' | 'Accorde' | 'Refuse' | 'Annule';
}

interface PeriodeApi {
  id: string;
  annee: number;
  mois: number;
  statut: 'Brouillon' | 'Validee' | 'Payee';
  bulletins: Array<{
    employeId: string;
    salaireBase: number;
    primes: Array<{ libelle: string; montant: number; id: string | null }>;
    retenues: Array<{ libelle: string; montant: number; id: string | null }>;
    avances: Array<{ montant: number; versee: string }>;
    net: number;
  }>;
}

export interface MaFeuilleApi {
  annee: number;
  mois: number;
  statut: 'Vide' | 'Brouillon' | 'Soumise' | 'Validee';
  totalMinutes: number;
  lignes: Array<{ date: string; classeId: string; minutes: number }>;
  motifRejet: string | null;
}

interface FeuilleApi {
  id: string;
  employeId: string;
  annee: number;
  mois: number;
  statut: 'Brouillon' | 'Soumise' | 'Validee';
  motifRejet: string | null;
  lignes: Array<{ date: string; classeId: string; minutes: number }>;
}

interface AffectationApi {
  id: string;
  employeId: string;
  classeId: string;
  matiere: string;
}

const POSTES: Record<string, string> = {
  Enseignant: 'Enseignant',
  Direction: 'Directeur',
  Censorat: 'Censeur',
  Secretariat: 'Secrétaire',
  Intendance: 'Intendant',
  Comptabilite: 'Comptable',
  Caisse: 'Caissier',
  Surveillance: 'Surveillant',
  Entretien: 'Entretien',
  Gardiennage: 'Gardiennage',
  Autre: 'Chauffeur',
};
const POSTES_API = Object.fromEntries(Object.entries(POSTES).map(([api, libelle]) => [libelle, api]));
const TYPES_CONGE: Record<string, Conge['type']> = { Annuel: 'Congé annuel', Maladie: 'Maladie', Maternite: 'Événement familial', Paternite: 'Événement familial', Exceptionnel: 'Événement familial', SansSolde: 'Sans solde' };
const TYPES_CONGE_API: Record<Conge['type'], string> = { 'Congé annuel': 'Annuel', Maladie: 'Maladie', 'Événement familial': 'Exceptionnel', 'Sans solde': 'SansSolde' };
const STATUTS_CONGE: Record<CongeApi['statut'], Conge['statut']> = { Demande: 'demande', Accorde: 'accepte', Refuse: 'refuse', Annule: 'refuse' };
const STATUTS_PAIE: Record<PeriodeApi['statut'], PeriodePaie['statut']> = { Brouillon: 'preparee', Validee: 'validee', Payee: 'payee' };
/** Codes matière communs aux services (voir l'outil d'amorçage) et libellés du client. */
const MATIERES: Record<string, string> = {
  MATH: 'Mathématiques',
  FRA: 'Français',
  ANG: 'Anglais',
  SVT: 'SVT',
  PCT: 'Physique-Chimie',
  HG: 'Histoire-Géographie',
  EPS: 'EPS',
  POLYVALENT: 'Toutes matières',
};
export const matiereDe = (code: string) => MATIERES[code] ?? code;
export const codeMatiere = (libelle: string) =>
  Object.entries(MATIERES).find(([, l]) => l === libelle)?.[0] ??
  libelle
    .normalize('NFD')
    .replace(/[̀-ͯ]/g, '')
    .replace(/[^A-Za-z0-9-]/g, '')
    .toUpperCase();

const MOIS = ['Janvier', 'Février', 'Mars', 'Avril', 'Mai', 'Juin', 'Juillet', 'Août', 'Septembre', 'Octobre', 'Novembre', 'Décembre'];
const cleMois = (annee: number, mois: number) => `${annee}-${String(mois).padStart(2, '0')}`;
const libelleMois = (cle: string) => `${MOIS[Number(cle.slice(5, 7)) - 1]} ${cle.slice(0, 4)}`;

const versContrat = (c: DossierApi['contrats'][number]): Contrat => ({
  id: c.id,
  type: c.type === 'Vacataire' ? 'vacataire' : 'mensuel',
  salaire: c.salaireMensuel ?? c.tauxHoraire ?? 0,
  debut: c.debut,
  ...(c.fin ? { fin: c.fin } : {}),
});

const versEmploye = (d: DossierApi): Employe => ({
  id: d.id,
  nom: `${d.prenoms} ${d.nom}`,
  poste: POSTES[d.postes[0] ?? ''] ?? 'Enseignant',
  telephone: '',
  statut: d.actif ? 'actif' : 'sorti',
  embauche: d.dateEmbauche,
  contrats: d.contrats.map(versContrat),
  ...(d.utilisateurId ? { compte: d.utilisateurId } : {}),
  ...(d.dateSortie ? { sortie: { date: d.dateSortie, motif: 'Sortie enregistrée' } } : {}),
});

const versBulletin = (b: PeriodeApi['bulletins'][number]): Bulletin => ({
  employeId: b.employeId,
  brut: b.salaireBase,
  avances: b.avances.reduce((t, a) => t + a.montant, 0),
  elements: [
    ...b.primes.map((x, i) => ({ id: x.id ?? `prime-${i}`, type: 'prime' as const, libelle: x.libelle, montant: x.montant })),
    ...b.retenues.map((x, i) => ({ id: x.id ?? `retenue-${i}`, type: 'retenue' as const, libelle: x.libelle, montant: x.montant })),
  ],
  net: b.net,
});

const versFeuille = (f: FeuilleApi): FeuilleHeures => {
  const classes = scolarite.lire().classes;
  const rejetee = f.statut === 'Brouillon' && !!f.motifRejet;
  return {
    id: f.id,
    employeId: f.employeId,
    mois: cleMois(f.annee, f.mois),
    seances: f.lignes.map((l) => ({ date: l.date, classe: classes.find((c) => c.id === l.classeId)?.nom ?? '—', matiere: '', heures: l.minutes / 60 })),
    statut: rejetee ? 'rejetee' : f.statut === 'Soumise' ? 'a-valider' : f.statut === 'Validee' ? 'validee' : 'brouillon',
    ...(f.motifRejet ? { motif: f.motifRejet } : {}),
  };
};

async function chargerPersonnel() {
  const dossiers = await passerelle.get<DossierApi[]>(`${BASE}/personnel/dossiers`);
  rh.modifier((s) => ({ ...s, employes: dossiers.map(versEmploye) }));
}

async function chargerConges() {
  const conges = await passerelle.get<CongeApi[]>(`${BASE}/conges`);
  rh.modifier((s) => ({ ...s, conges: conges.map((c) => ({ id: c.id, employeId: c.employeId, type: TYPES_CONGE[c.type] ?? 'Congé annuel', debut: c.debut, fin: c.fin, motif: '', statut: STATUTS_CONGE[c.statut] })) }));
}

/** Périodes et avances (les avances sont portées par les bulletins) ; le mois en cours s'affiche « à préparer » tant qu'il n'existe pas. */
async function chargerPaie() {
  const periodes = await passerelle.get<PeriodeApi[]>(`${BASE}/periodes-paie`);
  const liste: PeriodePaie[] = periodes.map((p) => {
    const mois = cleMois(p.annee, p.mois);
    return { id: mois, mois, libelle: libelleMois(mois), statut: STATUTS_PAIE[p.statut], bulletins: p.bulletins.map(versBulletin) };
  });
  const courant = AUJOURDHUI.slice(0, 7);
  if (!liste.some((p) => p.mois === courant)) liste.unshift({ id: courant, mois: courant, libelle: libelleMois(courant), statut: 'a-preparer', bulletins: [] });
  const avances: Avance[] = periodes.flatMap((p) =>
    p.bulletins.flatMap((b) => b.avances.map((a, i) => ({ id: `${p.id}-${b.employeId}-${i}`, employeId: b.employeId, montant: a.montant, date: a.versee, restant: p.statut === 'Payee' ? 0 : a.montant }))),
  );
  rh.modifier((s) => ({ ...s, periodes: liste, avances }));
}

async function chargerFeuilles() {
  const feuilles = await passerelle.get<FeuilleApi[]>(`${BASE}/feuilles-heures`);
  rh.modifier((s) => ({ ...s, feuilles: feuilles.map(versFeuille) }));
}

async function chargerAffectations() {
  const annee = scolarite.lire().annees.find((a) => a.statut === 'ouverte');
  const liste = await passerelle.get<AffectationApi[]>(`${BASE}/affectations${annee ? `?anneeId=${annee.id}` : ''}`);
  const affectations: Record<string, Record<string, string | null>> = {};
  const affectationIds: Record<string, string> = {};
  for (const a of liste) {
    const matiere = matiereDe(a.matiere);
    (affectations[a.classeId] ??= {})[matiere] = a.employeId;
    affectationIds[`${a.classeId}|${matiere}`] = a.id;
  }
  rh.modifier((s) => ({ ...s, affectations, affectationIds }));
}

/** Employé RH d'un compte (les enseignants sont désignés par leur compte dans Évaluation et Vie scolaire). */
export const employeDuCompte = (utilisateurId: string) => rh.lire().employes.find((e) => e.compte === utilisateurId)?.id ?? utilisateurId;
export const compteDeLEmploye = (employeId: string) => rh.lire().employes.find((e) => e.id === employeId)?.compte ?? employeId;

/** Lectures autorisées par rôle (attributs [Autoriser] des requêtes RH). */
const LECTURES: Record<string, Array<() => Promise<void>>> = {
  directeur: [chargerPersonnel, chargerConges, chargerPaie, chargerFeuilles, chargerAffectations],
  fondateur: [chargerPersonnel, chargerConges, chargerPaie, chargerFeuilles, chargerAffectations],
  comptable: [chargerPersonnel, chargerPaie, chargerFeuilles],
  censeur: [chargerFeuilles, chargerAffectations],
};

/** À appeler après chargerScolarite : feuilles et affectations nomment les classes. */
export async function chargerRh(role: string) {
  await Promise.all((LECTURES[role] ?? []).map((lire) => lire()));
}

const corpsContrat = (c: Omit<Contrat, 'id'>) =>
  c.type === 'vacataire'
    ? { type: 'Vacataire', debut: c.debut, fin: c.fin ?? null, salaireMensuel: null, tauxHoraire: c.salaire }
    : { type: c.fin ? 'Cdd' : 'Titulaire', debut: c.debut, fin: c.fin ?? null, salaireMensuel: c.salaire, tauxHoraire: null };

const decouper = (nomComplet: string) => {
  const mots = nomComplet.trim().split(/\s+/);
  return mots.length < 2 ? { prenoms: nomComplet.trim(), nom: nomComplet.trim() } : { prenoms: mots.slice(0, -1).join(' '), nom: mots[mots.length - 1] };
};

const periodePreparee = () => {
  const p = rh.lire().periodes.find((x) => x.statut === 'preparee');
  if (!p) throw new ErreurApi(409, 'Aucune paie préparée : préparez la paie du mois avant d’accorder une avance.');
  return p;
};

/** Écritures RH sur la passerelle ; les données touchées sont relues après chaque écriture. */
export const rhHttp = {
  async embaucher(e: { nom: string; poste: string }, contrat: Omit<Contrat, 'id'>) {
    const id = await passerelle.post<string>(`${BASE}/employes`, { ...decouper(e.nom), poste: POSTES_API[e.poste] ?? 'Autre', dateEmbauche: contrat.debut });
    await passerelle.post(`${BASE}/employes/${id}/contrats`, corpsContrat(contrat));
    await chargerPersonnel();
    return id;
  },

  async signerContrat(employeId: string, contrat: Omit<Contrat, 'id'>) {
    await passerelle.post(`${BASE}/employes/${employeId}/contrats`, corpsContrat(contrat));
    await chargerPersonnel();
  },

  async enregistrerSortie(employeId: string, date: string) {
    await passerelle.post(`${BASE}/employes/${employeId}/sortie`, { dateSortie: date });
    await Promise.all([chargerPersonnel(), chargerAffectations()]);
  },

  async affecter(classeId: string, matiere: string, employeId: string | null) {
    const existante = rh.lire().affectationIds[`${classeId}|${matiere}`];
    if (existante) await passerelle.delete(`${BASE}/affectations/${existante}`);
    if (employeId) {
      const annee = scolarite.lire().annees.find((a) => a.statut === 'ouverte');
      if (!annee) throw new ErreurApi(409, 'Aucune année scolaire ouverte.');
      await passerelle.post(`${BASE}/affectations`, { employeId, classeId, matiere: codeMatiere(matiere), anneeScolaireId: annee.id });
    }
    await chargerAffectations();
  },

  async deciderFeuille(id: string, statut: 'validee' | 'rejetee', motif?: string) {
    await passerelle.post(`${BASE}/feuilles-heures/${id}/validation`, { valide: statut === 'validee', motifRejet: motif ?? null });
    await chargerFeuilles();
  },

  async preparerPaie(mois: string) {
    await passerelle.post(`${BASE}/periodes-paie`, { annee: Number(mois.slice(0, 4)), mois: Number(mois.slice(5, 7)) });
    await chargerPaie();
  },

  async changerStatutPaie(mois: string, statut: 'validee' | 'payee') {
    await passerelle.post(`${BASE}/periodes-paie/${mois}/${statut === 'validee' ? 'validation' : 'paiement'}`);
    await chargerPaie();
  },

  async ajouterElement(mois: string, employeId: string, el: { type: 'prime' | 'retenue'; libelle: string; montant: number }) {
    await passerelle.post(`${BASE}/periodes-paie/${mois}/bulletins/${employeId}/elements`, { prime: el.type === 'prime', libelle: el.libelle.trim(), montant: el.montant });
    await chargerPaie();
  },

  async retirerElement(mois: string, employeId: string, elementId: string) {
    await passerelle.delete(`${BASE}/periodes-paie/${mois}/bulletins/${employeId}/elements/${elementId}`);
    await chargerPaie();
  },

  /** Feuille du mois (AAAA-MM) de l'employé connecté. */
  maFeuille: (mois: string) => passerelle.get<MaFeuilleApi>(`${BASE}/moi/heures?mois=${mois}`),

  async soumettreMaFeuille(mois: string) {
    await passerelle.post(`${BASE}/moi/heures/${mois}/soumission`);
  },

  async accorderAvance(employeId: string, montant: number) {
    const p = periodePreparee();
    await passerelle.post(`${BASE}/avances`, { annee: Number(p.mois.slice(0, 4)), mois: Number(p.mois.slice(5, 7)), employeId, montant, versee: AUJOURDHUI });
    await chargerPaie();
  },

  async deciderConge(id: string, statut: 'accepte' | 'refuse') {
    await passerelle.post(`${BASE}/conges/${id}/decision`, { accorde: statut === 'accepte' });
    await chargerConges();
  },

  async demanderConge(c: Omit<Conge, 'id' | 'statut' | 'employeId'>) {
    await passerelle.post(`${BASE}/conges`, { type: TYPES_CONGE_API[c.type], debut: c.debut, fin: c.fin });
  },
};

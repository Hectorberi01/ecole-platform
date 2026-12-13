import { AUJOURDHUI } from '../domain/format';
import { generateur, NOMS, PRENOMS_F, PRENOMS_G, telephone } from './alea';
import { actionsComptes, comptesStore } from './comptes';
import { actionsFinance } from './finance';
import { scolarite } from './scolarite';
import { creerStore, nouvelId } from './store';

export const POSTES = ['Enseignant', 'Secrétaire', 'Caissier', 'Comptable', 'Surveillant', 'Censeur', 'Directeur', 'Entretien', 'Gardiennage', 'Chauffeur'] as const;

export interface Contrat {
  id: string;
  type: 'mensuel' | 'vacataire';
  salaire: number;
  debut: string;
  fin?: string;
  motifFin?: string;
  /** Intitulé si différent du poste de l'employé (ex. cours de soutien). */
  poste?: string;
}

export interface Employe {
  id: string;
  nom: string;
  poste: string;
  telephone: string;
  statut: 'actif' | 'sorti';
  embauche: string;
  contrats: Contrat[];
  /** Compte de connexion lié (comptes). */
  compte?: string;
  sortie?: { date: string; motif: string };
}

export interface Avance {
  id: string;
  employeId: string;
  montant: number;
  date: string;
  restant: number;
}

export interface Conge {
  id: string;
  employeId: string;
  type: 'Congé annuel' | 'Maladie' | 'Événement familial' | 'Sans solde';
  debut: string;
  fin: string;
  motif: string;
  statut: 'demande' | 'accepte' | 'refuse';
}

export interface FeuilleHeures {
  id: string;
  employeId: string;
  mois: string;
  seances: SeanceFeuille[];
  /** a-valider = soumise par le vacataire. */
  statut: 'brouillon' | 'a-valider' | 'validee' | 'rejetee';
  motif?: string;
  soumiseLe?: string;
}

export interface SeanceFeuille {
  date: string;
  classe: string;
  matiere: string;
  heures: number;
}

export interface ElementPaie {
  id: string;
  type: 'prime' | 'retenue';
  libelle: string;
  montant: number;
}

export interface Bulletin {
  employeId: string;
  brut: number;
  avances: number;
  /** Primes et retenues ajoutées par le comptable avant validation. */
  elements?: ElementPaie[];
  net: number;
}

export const totalPrimes = (b: Bulletin) => (b.elements ?? []).filter((x) => x.type === 'prime').reduce((t, x) => t + x.montant, 0);
export const totalRetenues = (b: Bulletin) => (b.elements ?? []).filter((x) => x.type === 'retenue').reduce((t, x) => t + x.montant, 0);
/** Net = brut + primes − avances − retenues. */
export const calculerNet = (b: Bulletin) => b.brut + totalPrimes(b) - b.avances - totalRetenues(b);
const recalculer = (b: Bulletin): Bulletin => ({ ...b, net: calculerNet(b) });


export interface PeriodePaie {
  id: string;
  mois: string;
  libelle: string;
  statut: 'a-preparer' | 'preparee' | 'validee' | 'payee';
  bulletins: Bulletin[];
}

export const MATIERES_SECONDAIRE = ['Mathématiques', 'Français', 'Anglais', 'SVT', 'Physique-Chimie', 'Histoire-Géographie', 'EPS'];

const r = generateur(404);
const employes: Employe[] = [];

function ajouter(nom: string, poste: string, type: Contrat['type'], salaire: number, embauche: string, compte?: string) {
  const id = `p${employes.length + 1}`;
  employes.push({ id, nom, poste, telephone: telephone(r), statut: 'actif', embauche, contrats: [{ id: `k${id}`, type, salaire, debut: embauche }], compte });
  return id;
}

ajouter('Rodrigue Hounkpatin', 'Enseignant', 'mensuel', 185_000, '2019-09-02', 'c-enseignant');
ajouter('Afiavi Dossou', 'Enseignant', 'mensuel', 175_000, '2020-09-01');
ajouter('Sèna Agbo', 'Enseignant', 'vacataire', 3_500, '2024-10-01');
ajouter('Gildas Zinsou', 'Enseignant', 'vacataire', 4_000, '2023-09-11');
ajouter('Mariette Kpadonou', 'Enseignant', 'mensuel', 180_000, '2018-09-03');
ajouter('Landry Lokossou', 'Enseignant', 'vacataire', 3_000, '2025-01-06');
for (let i = 0; i < 16; i++) {
  const f = i % 2 === 0;
  ajouter(`${f ? r.choisir(PRENOMS_F) : r.choisir(PRENOMS_G)} ${r.choisir(NOMS)}`, 'Enseignant', i % 4 === 3 ? 'vacataire' : 'mensuel', i % 4 === 3 ? 3_500 : r.entier(14, 19) * 10_000, `20${r.entier(15, 25)}-09-0${r.entier(1, 9)}`);
}
ajouter('Prisca Agossou', 'Caissier', 'mensuel', 140_000, '2021-01-04', 'c-caissier');
ajouter('Carine Fagla', 'Secrétaire', 'mensuel', 130_000, '2020-02-03', 'c-secretaire');
ajouter('Arnaud Codjia', 'Comptable', 'mensuel', 220_000, '2019-03-01', 'c-comptable');
ajouter('Pacôme Adjaho', 'Surveillant', 'mensuel', 110_000, '2022-09-05', 'c-surveillant');
ajouter('Dossa Azonhiho', 'Entretien', 'mensuel', 70_000, '2017-06-01');
ajouter('Fiacre Sossou', 'Gardiennage', 'mensuel', 75_000, '2016-01-04');
ajouter('Wilfried Kiki', 'Chauffeur', 'mensuel', 90_000, '2021-09-01');
employes.push({
  id: 'p99',
  nom: 'Yolande Amoussou',
  poste: 'Enseignant',
  telephone: telephone(r),
  statut: 'sorti',
  embauche: '2021-09-01',
  contrats: [{ id: 'kp99', type: 'mensuel', salaire: 160_000, debut: '2021-09-01', fin: '2026-07-31', motifFin: 'Démission' }],
  sortie: { date: '2026-07-31', motif: 'Démission' },
});

export const MOI_ENSEIGNANT = 'p1';
// L'enseignant connecté assure aussi des cours de soutien payés à l'heure.
employes[0].contrats.push({ id: 'kp1-v', type: 'vacataire', salaire: 3_000, debut: '2025-10-01', poste: 'Cours de soutien' });

const enseignants = employes.filter((e) => e.poste === 'Enseignant' && e.statut === 'actif');
const affectations: Record<string, Record<string, string | null>> = {};
for (const c of scolarite.lire().classes) {
  if (['Maternelle', 'CI', 'CP', 'CE1', 'CE2', 'CM1', 'CM2'].includes(c.niveau)) {
    affectations[c.id] = { 'Toutes matières': enseignants[(Number(c.id.slice(1)) + 6) % enseignants.length].id };
  } else {
    affectations[c.id] = Object.fromEntries(
      MATIERES_SECONDAIRE.map((m, i) => [m, r.vrai(0.92) ? enseignants[(i * 3 + Number(c.id.slice(1))) % 12].id : null]),
    );
  }
}
for (const c of ['c15', 'c14', 'c19', 'c20']) affectations[c] = { ...affectations[c], Mathématiques: 'p1' };

const salaireDe = (e: Employe) => contratActuel(e).salaire;
const vacataires = employes.filter((e) => contratActuel(e).type === 'vacataire' && e.statut === 'actif');

const feuilles: FeuilleHeures[] = vacataires.slice(0, 5).map((e, i) => ({
  id: `f${i + 1}`,
  employeId: e.id,
  mois: '2026-11',
  statut: 'a-valider',
  seances: Array.from({ length: 6 + i }, (_, k) => ({
    date: `2026-11-${String(3 + k * 4).padStart(2, '0')}`,
    classe: ['6e A', '5e A', '4e B', '2nde C'][k % 4],
    matiere: MATIERES_SECONDAIRE[(i + 2) % 7],
    heures: k % 3 === 0 ? 1 : 2,
  })),
}));

const s3eA = (jour: string, heures = 2): SeanceFeuille => ({ date: `2026-${jour}`, classe: '3e A', matiere: 'Mathématiques (soutien)', heures });
feuilles.push(
  {
    id: 'f-p1-11',
    employeId: MOI_ENSEIGNANT,
    mois: '2026-11',
    statut: 'rejetee',
    motif: 'La séance du 18/11 est comptée deux fois.',
    soumiseLe: '2026-12-01',
    seances: [s3eA('11-04'), s3eA('11-11'), s3eA('11-18'), s3eA('11-18'), { date: '2026-11-25', classe: '4e B', matiere: 'Mathématiques (soutien)', heures: 2 }],
  },
  { id: 'f-p1-12', employeId: MOI_ENSEIGNANT, mois: '2026-12', statut: 'brouillon', seances: [s3eA('12-02'), { date: '2026-12-09', classe: '4e B', matiere: 'Mathématiques (soutien)', heures: 2 }] },
);

const avances: Avance[] = [
  { id: 'av1', employeId: 'p2', montant: 50_000, date: '2026-11-18', restant: 50_000 },
  { id: 'av2', employeId: 'p23', montant: 30_000, date: '2026-12-02', restant: 30_000 },
];

function bulletins(mois: string, avancesRetenues: Avance[], precedents?: Array<Pick<Bulletin, 'employeId' | 'elements'>>): Bulletin[] {
  return employes
    .filter((e) => e.statut === 'actif')
    .map((e) => {
      const c = contratActuel(e);
      const brut = c.type === 'mensuel' ? c.salaire : c.salaire * (mois === '2026-12' ? 24 : 28);
      const av = avancesRetenues.filter((a) => a.employeId === e.id).reduce((s, a) => s + a.restant, 0);
      const elements = precedents?.find((b) => b.employeId === e.id)?.elements;
      return recalculer({ employeId: e.id, brut, avances: av, elements, net: 0 });
    });
}

const ELEMENTS_DECEMBRE: Array<Pick<Bulletin, 'employeId' | 'elements'>> = [
  { employeId: 'p3', elements: [{ id: 'el1', type: 'prime', libelle: 'Prime de fin d’année', montant: 25_000 }] },
  { employeId: 'p4', elements: [{ id: 'el2', type: 'retenue', libelle: 'Absence non justifiée (1 jour)', montant: 6_000 }] },
];

export const rh = creerStore({
  employes,
  affectations,
  // Mode http : identifiant de chaque affectation (« classeId|matière »), pour la retirer.
  affectationIds: {} as Record<string, string>,
  feuilles,
  avances,
  conges: [
    { id: 'cg1', employeId: 'p2', type: 'Événement familial', debut: '2026-12-17', fin: '2026-12-19', motif: 'Mariage de ma sœur à Ouidah', statut: 'demande' },
    { id: 'cg2', employeId: 'p25', type: 'Maladie', debut: '2026-12-11', fin: '2026-12-14', motif: 'Certificat médical joint', statut: 'demande' },
    { id: 'cg3', employeId: 'p5', type: 'Congé annuel', debut: '2027-01-04', fin: '2027-01-08', motif: 'Voyage au village', statut: 'demande' },
    { id: 'cg4', employeId: 'p1', type: 'Congé annuel', debut: '2026-10-27', fin: '2026-10-29', motif: 'Repos', statut: 'accepte' },
  ] as Conge[],
  periodes: [
    { id: 'pp3', mois: '2026-12', libelle: 'Décembre 2026', statut: 'preparee', bulletins: bulletins('2026-12', avances, ELEMENTS_DECEMBRE) },
    { id: 'pp2', mois: '2026-11', libelle: 'Novembre 2026', statut: 'payee', bulletins: bulletins('2026-11', []) },
    { id: 'pp1', mois: '2026-10', libelle: 'Octobre 2026', statut: 'payee', bulletins: bulletins('2026-10', []) },
    { id: 'pp0', mois: '2026-09', libelle: 'Septembre 2026', statut: 'payee', bulletins: bulletins('2026-09', []) },
  ] as PeriodePaie[],
});

export type EtatRh = ReturnType<typeof rh.lire>;
export const employeParId = (id: string, etat: EtatRh = rh.lire()) => etat.employes.find((e) => e.id === id);
/** Contrat principal : le mensuel en cours s'il existe, sinon le dernier contrat. */
export function contratActuel(e: Employe): Contrat {
  const ouverts = e.contrats.filter((c) => !c.fin);
  return ouverts.find((c) => c.type === 'mensuel') ?? ouverts.at(-1) ?? e.contrats.at(-1)!;
}
export const contratVacataire = (e: Employe) => e.contrats.find((c) => !c.fin && c.type === 'vacataire');
export const heuresFeuille = (f: FeuilleHeures) => f.seances.reduce((s, x) => s + x.heures, 0);
export function montantFeuille(f: FeuilleHeures, etat: EtatRh = rh.lire()) {
  const e = employeParId(f.employeId, etat);
  return e ? heuresFeuille(f) * (contratVacataire(e) ?? contratActuel(e)).salaire : 0;
}
export const masse = (p: PeriodePaie) => p.bulletins.reduce((s, b) => s + b.brut, 0);
export const netAVerser = (p: PeriodePaie) => p.bulletins.reduce((s, b) => s + b.net, 0);
export const bulletinsNegatifs = (p: PeriodePaie) => p.bulletins.filter((b) => b.net < 0);

export function plafondAvance(employeId: string, etat: EtatRh = rh.lire()) {
  const e = employeParId(employeId, etat)!;
  const c = contratActuel(e);
  const base = c.type === 'mensuel' ? c.salaire : c.salaire * 24;
  const encours = etat.avances.filter((a) => a.employeId === employeId).reduce((s, a) => s + a.restant, 0);
  return Math.max(0, Math.round(base * 0.5) - encours);
}

export function heuresParSemaine(employeId: string) {
  // Démo : heures effectuées par l'enseignant connecté, par semaine du trimestre.
  const g = generateur(employeId.length * 17);
  return ['14/09', '21/09', '28/09', '05/10', '12/10', '19/10', '26/10', '02/11', '09/11', '16/11', '23/11', '30/11', '07/12'].map((s) => ({
    semaine: s,
    heures: s === '26/10' ? 6 : g.entier(14, 18),
  }));
}

/** Ce que la sortie va changer, affiché avant confirmation. */
export function impactSortie(employeId: string, etat: EtatRh = rh.lire()) {
  const e = employeParId(employeId, etat)!;
  const contrats = e.contrats.filter((c) => !c.fin);
  const classes = scolarite.lire().classes;
  const affectations = Object.entries(etat.affectations).flatMap(([classeId, m]) =>
    Object.entries(m)
      .filter(([, emp]) => emp === employeId)
      .map(([matiere]) => `${classes.find((c) => c.id === classeId)?.nom ?? classeId} (${matiere})`),
  );
  const compte = e.compte ? comptesStore.lire().comptes.find((c) => c.id === e.compte) : undefined;
  return { contrats, affectations, compte };
}

function majBulletin(periodeId: string, employeId: string, f: (b: Bulletin) => Bulletin) {
  rh.modifier((s) => ({
    ...s,
    periodes: s.periodes.map((p) => (p.id === periodeId ? { ...p, bulletins: p.bulletins.map((b) => (b.employeId === employeId ? recalculer(f(b)) : b)) } : p)),
  }));
}

export const actionsRh = {
  embaucher(e: { nom: string; poste: string; telephone: string; compte?: string }, contrat: Omit<Contrat, 'id'>) {
    const id = nouvelId('p');
    rh.modifier((s) => ({ ...s, employes: [...s.employes, { ...e, id, statut: 'actif', embauche: contrat.debut, contrats: [{ ...contrat, id: nouvelId('k') }] }] }));
    return id;
  },
  signerContrat(employeId: string, contrat: Omit<Contrat, 'id'>) {
    rh.modifier((s) => ({
      ...s,
      employes: s.employes.map((e) =>
        // Le nouveau contrat remplace celui du même type ; un contrat d'un autre type continue.
        e.id === employeId ? { ...e, contrats: [...e.contrats.map((c) => (c.fin || c.type !== contrat.type ? c : { ...c, fin: contrat.debut })), { ...contrat, id: nouvelId('k') }] } : e,
      ),
    }));
  },
  /** Sortie : fin de tous les contrats en cours, affectations libérées, accès à l'école retirés. */
  enregistrerSortie(employeId: string, date: string, motif: string, ecoleId: string) {
    const avant = impactSortie(employeId);
    rh.modifier((s) => ({
      ...s,
      employes: s.employes.map((e) =>
        e.id === employeId ? { ...e, statut: 'sorti', sortie: { date, motif }, contrats: e.contrats.map((c) => (c.fin ? c : { ...c, fin: date, motifFin: motif })) } : e,
      ),
      affectations: Object.fromEntries(Object.entries(s.affectations).map(([c, m]) => [c, Object.fromEntries(Object.entries(m).map(([mat, emp]) => [mat, emp === employeId ? null : emp]))])),
      feuilles: s.feuilles.filter((f) => !(f.employeId === employeId && f.statut === 'brouillon')),
    }));
    if (avant.compte) actionsComptes.retirerEcole(avant.compte.id, ecoleId);
    return avant;
  },
  affecter(classeId: string, matiere: string, employeId: string | null) {
    rh.modifier((s) => ({ ...s, affectations: { ...s.affectations, [classeId]: { ...s.affectations[classeId], [matiere]: employeId } } }));
  },
  deciderFeuille(id: string, statut: 'validee' | 'rejetee', motif?: string) {
    rh.modifier((s) => ({ ...s, feuilles: s.feuilles.map((f) => (f.id === id && f.statut === 'a-valider' ? { ...f, statut, motif } : f)) }));
  },
  /** Le vacataire corrige sa feuille tant qu'elle n'est pas soumise, ou après un rejet. */
  majSeances(id: string, seances: SeanceFeuille[]) {
    rh.modifier((s) => ({ ...s, feuilles: s.feuilles.map((f) => (f.id === id && (f.statut === 'brouillon' || f.statut === 'rejetee') ? { ...f, seances } : f)) }));
  },
  soumettreFeuille(id: string) {
    const f = rh.lire().feuilles.find((x) => x.id === id);
    if (!f || !(f.statut === 'brouillon' || f.statut === 'rejetee') || f.seances.length === 0) return false;
    rh.modifier((s) => ({ ...s, feuilles: s.feuilles.map((x) => (x.id === id ? { ...x, statut: 'a-valider', motif: undefined, soumiseLe: AUJOURDHUI } : x)) }));
    return true;
  },
  /** Refuse la validation tant qu'un bulletin a un net négatif. */
  changerStatutPaie(id: string, statut: PeriodePaie['statut']) {
    const p = rh.lire().periodes.find((x) => x.id === id);
    if (!p || (statut === 'validee' && bulletinsNegatifs(p).length > 0)) return false;
    rh.modifier((s) => ({
      ...s,
      periodes: s.periodes.map((x) => (x.id === id ? { ...x, statut } : x)),
      // Paie versée : les avances retenues sont soldées.
      avances: statut === 'payee' ? s.avances.map((a) => (p.bulletins.some((b) => b.employeId === a.employeId && b.avances > 0) ? { ...a, restant: 0 } : a)) : s.avances,
    }));
    if (statut === 'payee') {
      actionsFinance.enregistrerDepense({ date: AUJOURDHUI, categorie: 'Salaires (paie)', libelle: `Paie de ${p.libelle.toLowerCase()}`, montant: netAVerser(p), auteur: 'Comptable', origine: 'Paie' });
    }
    return true;
  },
  /** Primes et retenues : seulement sur une paie préparée, non encore validée. */
  ajouterElementPaie(periodeId: string, employeId: string, el: Omit<ElementPaie, 'id'>) {
    const p = rh.lire().periodes.find((x) => x.id === periodeId);
    if (!p || p.statut !== 'preparee' || el.libelle.trim().length < 2 || !(el.montant > 0)) return false;
    majBulletin(periodeId, employeId, (b) => ({ ...b, elements: [...(b.elements ?? []), { ...el, libelle: el.libelle.trim(), id: nouvelId('el') }] }));
    return true;
  },
  retirerElementPaie(periodeId: string, employeId: string, elementId: string) {
    const p = rh.lire().periodes.find((x) => x.id === periodeId);
    if (!p || p.statut !== 'preparee') return;
    majBulletin(periodeId, employeId, (b) => ({ ...b, elements: (b.elements ?? []).filter((x) => x.id !== elementId) }));
  },
  preparerPaie(id: string) {
    rh.modifier((s) => ({ ...s, periodes: s.periodes.map((p) => (p.id === id ? { ...p, statut: 'preparee', bulletins: bulletins(p.mois, s.avances, p.bulletins) } : p)) }));
  },
  accorderAvance(employeId: string, montant: number) {
    rh.modifier((s) => {
      const avances = [...s.avances, { id: nouvelId('av'), employeId, montant, date: AUJOURDHUI, restant: montant }];
      return {
        ...s,
        avances,
        periodes: s.periodes.map((p) => (p.statut === 'preparee' ? { ...p, bulletins: bulletins(p.mois, avances, p.bulletins) } : p)),
      };
    });
  },
  deciderConge(id: string, statut: 'accepte' | 'refuse') {
    rh.modifier((s) => ({ ...s, conges: s.conges.map((c) => (c.id === id ? { ...c, statut } : c)) }));
  },
  demanderConge(c: Omit<Conge, 'id' | 'statut'>) {
    rh.modifier((s) => ({ ...s, conges: [{ ...c, id: nouvelId('cg'), statut: 'demande' }, ...s.conges] }));
  },
};

export { salaireDe };

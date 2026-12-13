import { ErreurApi } from '../erreurs';
import { passerelle } from '../passerelle';
import { evaluation, LIBELLE_TYPE, type DemandeModification, type Evaluation, type Note, type PlanEvaluation, type StatutBulletins, type TypeEval } from '../../../demo/evaluation';
import { rh } from '../../../demo/rh';
import { scolarite } from '../../../demo/scolarite';
import { codeMatiere, employeDuCompte, matiereDe } from './rh';
import { NIVEAUX } from './scolarite';

const BASE = '/api/evaluation/v1';

interface PlanApi {
  niveau: string;
  matieres: Array<{ code: string; libelle: string; coefficient: number }>;
  poidsInterrogations: number;
  poidsDevoirs: number;
  poidsCompositions: number;
}

interface EvaluationApi {
  id: string;
  classeId: string;
  matiere: string;
  type: 'Interrogation' | 'Devoir' | 'Composition';
  date: string;
  bareme: number;
  enseignantId: string;
  publiee: boolean;
  notes: Array<{ eleveId: string; valeur: number | null }>;
}

interface DemandeApi {
  id: string;
  evaluationId: string;
  eleveId: string;
  ancienne: number | null;
  nouvelle: number | null;
  motif: string;
  demandeurId: string;
  statut: 'EnAttente' | 'Approuvee' | 'Rejetee';
}

const TYPES: Record<EvaluationApi['type'], TypeEval> = { Interrogation: 'interrogation', Devoir: 'devoir', Composition: 'composition' };
const TYPES_API: Record<TypeEval, string> = { interrogation: 'Interrogation', devoir: 'Devoir', composition: 'Composition' };
const STATUTS_DEMANDE: Record<DemandeApi['statut'], DemandeModification['statut']> = { EnAttente: 'demandee', Approuvee: 'approuvee', Rejetee: 'refusee' };
const RANG_BULLETINS: Record<string, StatutBulletins> = { Publie: 'publie', Valide: 'valide', Brouillon: 'genere' };

/** Période en cours de l'année ouverte (sinon la première) : notes et bulletins s'y rattachent. */
export function periodeCourante() {
  const annee = scolarite.lire().annees.find((a) => a.statut === 'ouverte');
  const aujourdhui = new Date().toISOString().slice(0, 10);
  const periode = annee?.periodes.find((p) => p.debut <= aujourdhui && aujourdhui <= p.fin) ?? annee?.periodes[0];
  if (!periode?.id) throw new ErreurApi(409, 'Aucune période scolaire ouverte.');
  return periode.id;
}

const nomEmploye = (compte: string) => rh.lire().employes.find((e) => e.compte === compte)?.nom ?? 'Enseignant';

const versEvaluation = (e: EvaluationApi): Evaluation => {
  const saisies = new Map(e.notes.map((n) => [n.eleveId, n.valeur]));
  const eleves = scolarite.lire().eleves.filter((x) => x.classeId === e.classeId);
  const notes: Record<string, Note> = Object.fromEntries(eleves.map((x) => [x.id, saisies.has(x.id) ? (saisies.get(x.id) ?? 'abs') : null]));
  return {
    id: e.id,
    classeId: e.classeId,
    matiere: matiereDe(e.matiere),
    type: TYPES[e.type],
    intitule: `${LIBELLE_TYPE[TYPES[e.type]]} du ${e.date.slice(8, 10)}/${e.date.slice(5, 7)}`,
    date: e.date,
    bareme: e.bareme,
    statut: e.publiee ? 'publiee' : 'brouillon',
    enseignantId: employeDuCompte(e.enseignantId),
    notes,
  };
};

export async function chargerPlans() {
  const annee = scolarite.lire().annees.find((a) => a.statut === 'ouverte');
  const plans = await passerelle.get<PlanApi[]>(`${BASE}/plans-evaluation${annee ? `?anneeScolaireId=${annee.id}` : ''}`);
  const parNiveau = new Map<string, PlanEvaluation>();
  for (const p of plans) {
    const niveau = NIVEAUX[p.niveau];
    if (!niveau || parNiveau.has(niveau)) continue;
    parNiveau.set(niveau, {
      niveau,
      matieres: p.matieres.map((m) => ({ matiere: m.libelle, coefficient: m.coefficient })),
      poids: { interrogation: p.poidsInterrogations, devoir: p.poidsDevoirs, composition: p.poidsCompositions },
    });
  }
  evaluation.modifier((s) => ({ ...s, plans: [...parNiveau.values()] }));
}

async function chargerEvaluations() {
  const evaluations = await passerelle.get<EvaluationApi[]>(`${BASE}/evaluations?periodeId=${periodeCourante()}`);
  evaluation.modifier((s) => ({ ...s, evaluations: evaluations.map(versEvaluation) }));
}

async function chargerDemandes() {
  const demandes = await passerelle.get<DemandeApi[]>(`${BASE}/demandes-modification`);
  evaluation.modifier((s) => ({
    ...s,
    demandes: demandes.map((d) => ({
      id: d.id,
      evaluationId: d.evaluationId,
      eleveId: d.eleveId,
      ancienne: d.ancienne ?? 'abs',
      nouvelle: d.nouvelle ?? 0,
      motif: d.motif,
      demandeur: nomEmploye(d.demandeurId),
      statut: STATUTS_DEMANDE[d.statut],
    })),
  }));
}

/** Le statut le moins avancé de la classe l'emporte (une classe à moitié publiée reste « validée »). */
async function chargerBulletins() {
  const etats = await passerelle.get<Array<{ classeId: string; statut: string; nombre: number }>>(`${BASE}/bulletins/etat?periodeId=${periodeCourante()}`);
  const ordre: StatutBulletins[] = ['genere', 'valide', 'publie'];
  const bulletins: Record<string, StatutBulletins> = {};
  for (const e of etats) {
    const statut = RANG_BULLETINS[e.statut] ?? 'genere';
    const actuel = bulletins[e.classeId];
    bulletins[e.classeId] = actuel && ordre.indexOf(actuel) < ordre.indexOf(statut) ? actuel : statut;
  }
  evaluation.modifier((s) => ({ ...s, bulletins }));
}

/** Lectures autorisées par rôle (attributs [Autoriser] des requêtes Évaluation). */
const LECTURES: Record<string, Array<() => Promise<void>>> = {
  fondateur: [chargerPlans, chargerEvaluations, chargerDemandes, chargerBulletins],
  directeur: [chargerPlans, chargerEvaluations, chargerDemandes, chargerBulletins],
  censeur: [chargerPlans, chargerEvaluations, chargerDemandes, chargerBulletins],
  enseignant: [chargerPlans, chargerEvaluations, chargerDemandes],
  secretaire: [chargerBulletins],
};

/** À appeler après chargerScolarite (classes, élèves, périodes) et chargerRh (noms des enseignants). */
export async function chargerEvaluation(role: string) {
  await Promise.all((LECTURES[role] ?? []).map((lire) => lire()));
}

const notesSaisies = (notes: Record<string, Note>) =>
  Object.entries(notes)
    .filter(([, n]) => n !== null)
    .map(([eleveId, n]) => ({ eleveId, valeur: n === 'abs' ? null : n }));

/** Écritures Évaluation sur la passerelle ; les données touchées sont relues après chaque écriture. */
export const evaluationHttp = {
  /** Réservé à l'enseignant affecté : il crée l'évaluation sous son propre compte. */
  async creerEvaluation(e: Omit<Evaluation, 'id' | 'statut' | 'notes'>) {
    const id = await passerelle.post<string>(`${BASE}/evaluations`, {
      classeId: e.classeId,
      matiere: codeMatiere(e.matiere),
      periodeId: periodeCourante(),
      type: TYPES_API[e.type],
      date: e.date,
      bareme: e.bareme,
    });
    await chargerEvaluations();
    return id;
  },

  async saisirNotes(id: string, notes: Record<string, Note>) {
    await passerelle.put(`${BASE}/evaluations/${id}/notes`, { saisieLe: new Date().toISOString(), notes: notesSaisies(notes) }, { cleIdempotence: crypto.randomUUID() });
    await chargerEvaluations();
  },

  async publier(id: string) {
    await passerelle.post(`${BASE}/evaluations/${id}/publication`);
    await chargerEvaluations();
  },

  async demanderModification(d: Omit<DemandeModification, 'id' | 'statut'>) {
    await passerelle.post(`${BASE}/evaluations/${d.evaluationId}/notes/${d.eleveId}/demandes-modification`, { nouvelleValeur: d.nouvelle, motif: d.motif });
    await chargerDemandes();
  },

  async deciderModification(id: string, statut: 'approuvee' | 'refusee') {
    await passerelle.post(`${BASE}/demandes-modification/${id}/approbation`, { approuvee: statut === 'approuvee' });
    await Promise.all([chargerDemandes(), chargerEvaluations()]);
  },

  /** genere : calcul des bulletins (censeur) ; valide : validation (censeur) ; publie : publication aux familles. */
  async changerBulletins(classeId: string, statut: StatutBulletins) {
    const chemin = `${BASE}/classes/${classeId}/periodes/${periodeCourante()}/bulletins`;
    const suffixe = { genere: '', valide: '/validation', publie: '/publication', 'non-genere': null }[statut];
    if (suffixe === null) throw new ErreurApi(409, 'Des bulletins générés ne peuvent pas être supprimés.');
    await passerelle.post(`${chemin}${suffixe}`);
    await chargerBulletins();
  },

  /** Le plan est défini par classe côté serveur : il s'applique via la première classe du niveau. */
  async enregistrerPlan(p: PlanEvaluation) {
    const classe = scolarite.lire().classes.find((c) => c.niveau === p.niveau);
    if (!classe) throw new ErreurApi(404, `Aucune classe de ${p.niveau}.`);
    await passerelle.put(`${BASE}/classes/${classe.id}/plan-evaluation`, {
      matieres: p.matieres.map((m) => ({ code: codeMatiere(m.matiere), libelle: m.matiere, coefficient: m.coefficient })),
      poidsInterrogations: p.poids.interrogation,
      poidsDevoirs: p.poids.devoir,
      poidsCompositions: p.poids.composition,
    });
    await chargerPlans();
  },
};


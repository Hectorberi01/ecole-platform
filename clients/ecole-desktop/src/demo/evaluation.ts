import { generateur } from './alea';
import { MOI_ENSEIGNANT, rh } from './rh';
import { scolarite, type Niveau } from './scolarite';
import { creerStore, nouvelId } from './store';

export type TypeEval = 'interrogation' | 'devoir' | 'composition';
export const LIBELLE_TYPE: Record<TypeEval, string> = { interrogation: 'Interrogation', devoir: 'Devoir', composition: 'Composition' };

export interface PlanEvaluation {
  niveau: Niveau;
  matieres: Array<{ matiere: string; coefficient: number }>;
  poids: Record<TypeEval, number>;
}

export type Note = number | 'abs' | null;

export interface Evaluation {
  id: string;
  classeId: string;
  matiere: string;
  type: TypeEval;
  intitule: string;
  date: string;
  bareme: number;
  statut: 'brouillon' | 'publiee';
  enseignantId: string;
  notes: Record<string, Note>;
}

export interface DemandeModification {
  id: string;
  evaluationId: string;
  eleveId: string;
  ancienne: Note;
  nouvelle: number;
  motif: string;
  demandeur: string;
  statut: 'demandee' | 'approuvee' | 'refusee';
}

export type StatutBulletins = 'non-genere' | 'genere' | 'valide' | 'publie';
export type Decision = 'passage' | 'redoublement' | 'exclusion' | 'passage-conditionnel';

const NIVEAUX_SECONDAIRE: Niveau[] = ['6e', '5e', '4e', '3e', '2nde', '1ère', 'Tle'];

const coefficients = (n: Niveau) =>
  [
    ['Mathématiques', ['2nde', '1ère', 'Tle'].includes(n) ? 4 : 3],
    ['Français', 3],
    ['Anglais', 2],
    ['SVT', ['1ère', 'Tle'].includes(n) ? 4 : 2],
    ['Physique-Chimie', ['2nde', '1ère', 'Tle'].includes(n) ? 4 : 2],
    ['Histoire-Géographie', 2],
    ['EPS', 1],
  ].map(([matiere, coefficient]) => ({ matiere: matiere as string, coefficient: coefficient as number }));

const plans: PlanEvaluation[] = NIVEAUX_SECONDAIRE.map((niveau) => ({
  niveau,
  matieres: coefficients(niveau),
  poids: niveau === '6e' ? { interrogation: 30, devoir: 30, composition: 40 } : { interrogation: 25, devoir: 35, composition: 40 },
}));

const r = generateur(88);
const sco = scolarite.lire();
const evaluations: Evaluation[] = [];
const classesSecondaires = sco.classes.filter((c) => NIVEAUX_SECONDAIRE.includes(c.niveau));
const affect = rh.lire().affectations;

for (const c of classesSecondaires) {
  const eleves = sco.eleves.filter((e) => e.classeId === c.id);
  const niveauClasse = r.entier(95, 135) / 10;
  for (const { matiere } of coefficients(c.niveau)) {
    const ens = affect[c.id]?.[matiere] ?? 'p2';
    const prevues: Array<[TypeEval, string, string, boolean]> = [
      ['interrogation', 'Interrogation n°1', '2026-10-09', true],
      ['devoir', 'Devoir n°1', '2026-10-23', true],
      ['interrogation', 'Interrogation n°2', '2026-11-13', true],
      ['devoir', 'Devoir n°2', '2026-12-04', !(matiere === 'Mathématiques' && ens === MOI_ENSEIGNANT && c.id === 'c15')],
    ];
    for (const [type, intitule, date, complet] of prevues) {
      const notes: Record<string, Note> = {};
      eleves.forEach((e, i) => {
        if (!complet && i > eleves.length * 0.65) notes[e.id] = null;
        else if (r.vrai(0.03)) notes[e.id] = 'abs';
        else notes[e.id] = Math.max(0, Math.min(20, Math.round((niveauClasse + (r.nombre() - 0.5) * 11) * 4) / 4));
      });
      evaluations.push({
        id: `ev${evaluations.length + 1}`,
        classeId: c.id,
        matiere,
        type,
        intitule,
        date,
        bareme: 20,
        statut: complet && !(c.id === 'c14' && intitule === 'Devoir n°2') ? 'publiee' : 'brouillon',
        enseignantId: ens,
        notes,
      });
    }
  }
}

// Interrogation n°3 de 4e B (enseignant connecté) : pas encore saisie.
const quatreB = sco.eleves.filter((e) => e.classeId === 'c14');
evaluations.push({
  id: 'ev-4b-i3',
  classeId: 'c14',
  matiere: 'Mathématiques',
  type: 'interrogation',
  intitule: 'Interrogation n°3',
  date: '2026-12-10',
  bareme: 20,
  statut: 'brouillon',
  enseignantId: MOI_ENSEIGNANT,
  notes: Object.fromEntries(quatreB.map((e) => [e.id, null])),
});

const premier = evaluations.find((e) => e.classeId === 'c15' && e.matiere === 'Mathématiques' && e.statut === 'publiee')!;
const elevesC15 = Object.keys(premier.notes);

export const evaluation = creerStore({
  plans,
  evaluations,
  demandes: [
    { id: 'dm1', evaluationId: premier.id, eleveId: elevesC15[3], ancienne: premier.notes[elevesC15[3]], nouvelle: 14, motif: 'Erreur de report : copie notée 14, saisie à tort.', demandeur: 'Rodrigue Hounkpatin', statut: 'demandee' },
    { id: 'dm2', evaluationId: premier.id, eleveId: elevesC15[8], ancienne: 'abs', nouvelle: 11.5, motif: 'Élève a composé en rattrapage le 12/10.', demandeur: 'Rodrigue Hounkpatin', statut: 'demandee' },
  ] as DemandeModification[],
  bulletins: Object.fromEntries(classesSecondaires.map((c, i) => [c.id, (i < 2 ? 'publie' : i < 4 ? 'valide' : i < 6 ? 'genere' : 'non-genere') as StatutBulletins])) as Record<string, StatutBulletins>,
  decisions: {} as Record<string, Decision>,
  conseilsClos: [] as string[],
});

export type EtatEvaluation = ReturnType<typeof evaluation.lire>;

export const planDe = (niveau: Niveau, etat: EtatEvaluation = evaluation.lire()) => etat.plans.find((p) => p.niveau === niveau);

/** Moyenne d'un élève dans une matière : moyenne par type, pondérée par le plan. */
export function moyenneMatiere(eleveId: string, classeId: string, matiere: string, etat: EtatEvaluation = evaluation.lire()): number | null {
  const niveau = scolarite.lire().classes.find((c) => c.id === classeId)?.niveau;
  const plan = niveau && planDe(niveau, etat);
  if (!plan) return null;
  let somme = 0;
  let poids = 0;
  for (const type of ['interrogation', 'devoir', 'composition'] as TypeEval[]) {
    const notes = etat.evaluations
      .filter((e) => e.classeId === classeId && e.matiere === matiere && e.type === type && e.statut === 'publiee')
      .map((e) => {
        const n = e.notes[eleveId];
        return typeof n === 'number' ? (n * 20) / e.bareme : null;
      })
      .filter((n): n is number => n !== null);
    if (notes.length) {
      somme += (notes.reduce((s, n) => s + n, 0) / notes.length) * plan.poids[type];
      poids += plan.poids[type];
    }
  }
  return poids ? Math.round((somme / poids) * 100) / 100 : null;
}

export function moyenneGenerale(eleveId: string, classeId: string, etat: EtatEvaluation = evaluation.lire()) {
  const niveau = scolarite.lire().classes.find((c) => c.id === classeId)?.niveau;
  const plan = niveau && planDe(niveau, etat);
  if (!plan) return null;
  let s = 0;
  let c = 0;
  for (const m of plan.matieres) {
    const moy = moyenneMatiere(eleveId, classeId, m.matiere, etat);
    if (moy !== null) {
      s += moy * m.coefficient;
      c += m.coefficient;
    }
  }
  return c ? Math.round((s / c) * 100) / 100 : null;
}

export function classement(classeId: string, etat: EtatEvaluation = evaluation.lire()) {
  const eleves = scolarite.lire().eleves.filter((e) => e.classeId === classeId);
  const lignes = eleves.map((e) => ({ eleve: e, moyenne: moyenneGenerale(e.id, classeId, etat) }));
  const tries = [...lignes].sort((a, b) => (b.moyenne ?? -1) - (a.moyenne ?? -1));
  return tries.map((l, i) => ({ ...l, rang: i + 1 }));
}

export function decisionProposee(moyenne: number | null): Decision {
  if (moyenne === null) return 'redoublement';
  if (moyenne >= 10) return 'passage';
  if (moyenne >= 9) return 'passage-conditionnel';
  return 'redoublement';
}

export function appreciation(m: number | null) {
  if (m === null) return '—';
  if (m >= 16) return 'Excellent travail';
  if (m >= 14) return 'Très bien';
  if (m >= 12) return 'Bien';
  if (m >= 10) return 'Assez bien';
  if (m >= 8) return 'Insuffisant, doit redoubler d’efforts';
  return 'Très insuffisant';
}

/** Taux de saisie : notes saisies / notes attendues sur les évaluations du trimestre. */
export function tauxSaisie(classeId: string, matiere: string, etat: EtatEvaluation = evaluation.lire()) {
  const evals = etat.evaluations.filter((e) => e.classeId === classeId && e.matiere === matiere);
  const attendues = evals.reduce((s, e) => s + Object.keys(e.notes).length, 0);
  const saisies = evals.reduce((s, e) => s + Object.values(e.notes).filter((n) => n !== null).length, 0);
  const enRetard = evals.some((e) => e.date < '2026-12-07' && Object.values(e.notes).some((n) => n === null));
  return { taux: attendues ? Math.round((saisies / attendues) * 100) : 100, enRetard };
}

export const actionsEvaluation = {
  enregistrerPlan(p: PlanEvaluation) {
    evaluation.modifier((s) => ({ ...s, plans: s.plans.map((x) => (x.niveau === p.niveau ? p : x)) }));
  },
  creerEvaluation(e: Omit<Evaluation, 'id' | 'statut' | 'notes'>) {
    const id = nouvelId('ev');
    const eleves = scolarite.lire().eleves.filter((x) => x.classeId === e.classeId);
    evaluation.modifier((s) => ({ ...s, evaluations: [...s.evaluations, { ...e, id, statut: 'brouillon', notes: Object.fromEntries(eleves.map((x) => [x.id, null])) }] }));
    return id;
  },
  saisirNotes(id: string, notes: Record<string, Note>) {
    evaluation.modifier((s) => ({ ...s, evaluations: s.evaluations.map((e) => (e.id === id ? { ...e, notes } : e)) }));
  },
  publier(id: string) {
    evaluation.modifier((s) => ({ ...s, evaluations: s.evaluations.map((e) => (e.id === id ? { ...e, statut: 'publiee' } : e)) }));
  },
  demanderModification(d: Omit<DemandeModification, 'id' | 'statut'>) {
    evaluation.modifier((s) => ({ ...s, demandes: [{ ...d, id: nouvelId('dm'), statut: 'demandee' }, ...s.demandes] }));
  },
  deciderModification(id: string, statut: 'approuvee' | 'refusee') {
    evaluation.modifier((s) => {
      const d = s.demandes.find((x) => x.id === id)!;
      return {
        ...s,
        demandes: s.demandes.map((x) => (x.id === id ? { ...x, statut } : x)),
        evaluations:
          statut === 'approuvee' ? s.evaluations.map((e) => (e.id === d.evaluationId ? { ...e, notes: { ...e.notes, [d.eleveId]: d.nouvelle } } : e)) : s.evaluations,
      };
    });
  },
  changerBulletins(classeId: string, statut: StatutBulletins) {
    evaluation.modifier((s) => ({ ...s, bulletins: { ...s.bulletins, [classeId]: statut } }));
  },
  decider(eleveId: string, d: Decision) {
    evaluation.modifier((s) => ({ ...s, decisions: { ...s.decisions, [eleveId]: d } }));
  },
  cloturerConseil(classeId: string) {
    evaluation.modifier((s) => ({ ...s, conseilsClos: [...s.conseilsClos, classeId] }));
  },
};

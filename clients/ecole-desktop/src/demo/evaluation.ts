import { AUJOURDHUI } from '../domain/format';
import { generateur } from './alea';
import { MOI_ENSEIGNANT, rh } from './rh';
import { ANNUAIRE_ECOLES, ENFANTS_DEMO, scolarite, type Niveau } from './scolarite';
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
/** Décisions de période : une distinction et une sanction au plus par élève et par conseil. */
export type Distinction = 'felicitations' | 'encouragements' | 'tableau-honneur';
export type Sanction = 'avertissement' | 'blame';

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

export const PERIODES_BULLETIN = ['1er trimestre', '2e trimestre', '3e trimestre', '1er semestre', '2e semestre', 'Annuel'] as const;
export type PeriodeBulletin = (typeof PERIODES_BULLETIN)[number];
export const ANNEES_ANTERIEURES = ['2025-2026', '2024-2025', '2023-2024', '2022-2023', '2021-2022'];

/** Bulletin d'une autre école : reçu avec un transfert, ou saisi d'après le bulletin papier. */
export interface BulletinExterne {
  id: string;
  eleveId: string;
  annee: string;
  periode: PeriodeBulletin;
  ecole: string;
  classe: string;
  moyenne: number;
  rang?: number;
  effectif?: number;
  appreciation?: string;
  source: 'transfert' | 'saisie';
  fichier?: string;
  saisiLe: string;
  saisiPar: string;
}

/** Scans téléversés pendant la session (data URL), par identifiant de bulletin. */
export const SCANS_BULLETINS = new Map<string, string>();

const entrant = sco.eleves.find((e) => e.arriveParTransfert === 'CEG Godomey');
const bulletinsExternes: BulletinExterne[] = [
  ...(
    [
      ['1er trimestre', 12.45, 9, 'Bon début d’année, doit participer davantage.'],
      ['2e trimestre', 13.1, 7, 'Progrès réguliers. Continuez ainsi.'],
      ['3e trimestre', 13.62, 6, 'Admis en classe supérieure. Félicitations.'],
    ] as const
  ).map(([periode, moyenne, rang, appreciation], i) => ({
    id: `be${i + 1}`,
    eleveId: ENFANTS_DEMO[0],
    annee: '2025-2026',
    periode,
    ecole: 'Collège privé Les Cocotiers',
    classe: '4e B',
    moyenne,
    rang,
    effectif: 42,
    appreciation,
    source: 'saisie' as const,
    fichier: `cocotiers-4eB-T${i + 1}.pdf`,
    saisiLe: '2026-09-10',
    saisiPar: 'Secrétariat',
  })),
  ...(entrant
    ? (
        [
          ['1er trimestre', 10.8, 21],
          ['2e trimestre', 11.35, 18],
          ['3e trimestre', 11.9, 15],
        ] as const
      ).map(([periode, moyenne, rang], i) => ({
        id: `be${i + 4}`,
        eleveId: entrant.id,
        annee: '2025-2026',
        periode,
        ecole: 'CEG Godomey',
        classe: '5e B',
        moyenne,
        rang,
        effectif: 58,
        source: 'transfert' as const,
        saisiLe: '2026-12-09',
        saisiPar: 'CEG Godomey (transfert)',
      }))
    : []),
];

export const evaluation = creerStore({
  plans,
  evaluations,
  demandes: [
    { id: 'dm1', evaluationId: premier.id, eleveId: elevesC15[3], ancienne: premier.notes[elevesC15[3]], nouvelle: 14, motif: 'Erreur de report : copie notée 14, saisie à tort.', demandeur: 'Rodrigue Hounkpatin', statut: 'demandee' },
    { id: 'dm2', evaluationId: premier.id, eleveId: elevesC15[8], ancienne: 'abs', nouvelle: 11.5, motif: 'Élève a composé en rattrapage le 12/10.', demandeur: 'Rodrigue Hounkpatin', statut: 'demandee' },
  ] as DemandeModification[],
  bulletins: Object.fromEntries(classesSecondaires.map((c, i) => [c.id, (i < 2 ? 'publie' : i < 4 ? 'valide' : i < 6 ? 'genere' : 'non-genere') as StatutBulletins])) as Record<string, StatutBulletins>,
  decisions: {} as Record<string, Decision>,
  distinctions: {} as Record<string, Distinction>,
  sanctions: {} as Record<string, Sanction>,
  conseilsClos: [] as string[],
  /** Appréciations saisies, par élève ; à défaut, celle proposée d'après la moyenne. */
  appreciations: {} as Record<string, Appreciations>,
  bulletinsExternes,
  /** Mode http, famille : moyenne et rang calculés par le serveur (les notes des camarades ne sont pas lisibles). */
  bulletinsServeur: {} as Record<string, BulletinServeur>,
});

export interface BulletinServeur {
  moyenne: number | null;
  rang: number | null;
  effectif: number | null;
  appreciation: string | null;
}

export interface Appreciations {
  generale?: string;
  matieres: Record<string, string>;
}

export const LONGUEUR_APPRECIATION = { matiere: 120, generale: 300 };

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

/** Distinction suggérée d'après la moyenne : tableau d'honneur dès 12, encouragements dès 14, félicitations dès 16. */
export function distinctionSuggeree(moyenne: number | null): Distinction | null {
  if (moyenne === null || moyenne < 12) return null;
  return moyenne >= 16 ? 'felicitations' : moyenne >= 14 ? 'encouragements' : 'tableau-honneur';
}

export function decisionProposee(moyenne: number | null): Decision {
  if (moyenne === null) return 'redoublement';
  if (moyenne >= 10) return 'passage';
  if (moyenne >= 9) return 'passage-conditionnel';
  return 'redoublement';
}

export const appreciationMatiere = (eleveId: string, matiere: string, moyenne: number | null, etat: EtatEvaluation = evaluation.lire()) =>
  etat.appreciations[eleveId]?.matieres[matiere] || appreciation(moyenne);
export const appreciationGenerale = (eleveId: string, moyenne: number | null, etat: EtatEvaluation = evaluation.lire()) =>
  etat.appreciations[eleveId]?.generale || appreciation(moyenne);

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

export const bulletinPublie = (classeId: string | null, etat: EtatEvaluation = evaluation.lire()) => !!classeId && etat.bulletins[classeId] === 'publie';

/** Contrôle d'un bulletin reçu d'une école qui n'utilise pas la plateforme. */
export function erreurBulletinExterne(b: Omit<BulletinExterne, 'id' | 'source' | 'saisiLe' | 'saisiPar'>, existants: BulletinExterne[]) {
  const ecole = b.ecole.trim();
  if (ecole.length < 3) return 'Indiquez l’école d’origine.';
  if (ANNUAIRE_ECOLES.some((x) => x.toLowerCase() === ecole.toLowerCase())) return 'Cette école utilise la plateforme : ses bulletins arrivent avec le transfert du dossier.';
  if (!b.classe.trim()) return 'Indiquez la classe.';
  if (!(b.moyenne >= 0 && b.moyenne <= 20)) return 'La moyenne est comprise entre 0 et 20.';
  if (Math.round(b.moyenne * 100) !== b.moyenne * 100) return 'Deux décimales au plus pour la moyenne.';
  if ((b.rang === undefined) !== (b.effectif === undefined)) return 'Renseignez le rang et l’effectif ensemble, ou aucun des deux.';
  if (b.rang !== undefined && b.effectif !== undefined && (b.rang < 1 || b.effectif < 1 || b.rang > b.effectif)) return 'Le rang doit être compris entre 1 et l’effectif.';
  if ((b.appreciation ?? '').length > 300) return 'Appréciation : 300 caractères au plus.';
  if (!b.fichier) return 'Joignez le scan du bulletin (PDF, JPG ou PNG).';
  if (existants.some((x) => x.eleveId === b.eleveId && x.annee === b.annee && x.periode === b.periode)) return `Un bulletin du ${b.periode} ${b.annee} est déjà enregistré pour cet élève.`;
  return null;
}

export const actionsEvaluation = {
  enregistrerBulletinExterne(b: Omit<BulletinExterne, 'id' | 'source' | 'saisiLe' | 'saisiPar'>, scan?: string) {
    if (erreurBulletinExterne(b, evaluation.lire().bulletinsExternes)) return null;
    const id = nouvelId('be');
    if (scan) SCANS_BULLETINS.set(id, scan);
    const propre = { ...b, ecole: b.ecole.trim(), classe: b.classe.trim(), appreciation: b.appreciation?.trim() || undefined };
    evaluation.modifier((s) => ({ ...s, bulletinsExternes: [...s.bulletinsExternes, { ...propre, id, source: 'saisie', saisiLe: AUJOURDHUI, saisiPar: 'Secrétariat' }] }));
    return id;
  },
  /** Seuls les bulletins saisis par l'école se retirent ; ceux reçus par transfert restent. */
  retirerBulletinExterne(id: string) {
    const b = evaluation.lire().bulletinsExternes.find((x) => x.id === id);
    if (!b || b.source !== 'saisie') return false;
    evaluation.modifier((s) => ({ ...s, bulletinsExternes: s.bulletinsExternes.filter((x) => x.id !== id) }));
    return true;
  },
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
  /** Modifiables tant que les bulletins de la classe sont générés mais pas validés. */
  ecrireAppreciations(classeId: string, eleveId: string, a: Appreciations) {
    if (evaluation.lire().bulletins[classeId] !== 'genere') return false;
    const nettoyer = (t: string | undefined, max: number) => t?.trim().slice(0, max) || undefined;
    const matieres = Object.fromEntries(Object.entries(a.matieres).flatMap(([m, t]) => (nettoyer(t, LONGUEUR_APPRECIATION.matiere) ? [[m, nettoyer(t, LONGUEUR_APPRECIATION.matiere)!]] : [])));
    evaluation.modifier((s) => ({ ...s, appreciations: { ...s.appreciations, [eleveId]: { generale: nettoyer(a.generale, LONGUEUR_APPRECIATION.generale), matieres } } }));
    return true;
  },
  changerBulletins(classeId: string, statut: StatutBulletins) {
    evaluation.modifier((s) => ({ ...s, bulletins: { ...s.bulletins, [classeId]: statut } }));
  },
  decider(eleveId: string, d: Decision) {
    evaluation.modifier((s) => ({ ...s, decisions: { ...s.decisions, [eleveId]: d } }));
  },
  distinguer(eleveId: string, d: Distinction | null) {
    evaluation.modifier((s) => {
      const { [eleveId]: _retiree, ...autres } = s.distinctions;
      return { ...s, distinctions: d ? { ...autres, [eleveId]: d } : autres };
    });
  },
  sanctionner(eleveId: string, x: Sanction | null) {
    evaluation.modifier((s) => {
      const { [eleveId]: _retiree, ...autres } = s.sanctions;
      return { ...s, sanctions: x ? { ...autres, [eleveId]: x } : autres };
    });
  },
  cloturerConseil(classeId: string) {
    evaluation.modifier((s) => ({ ...s, conseilsClos: [...s.conseilsClos, classeId] }));
  },
};

import { AUJOURDHUI } from '../domain/format';
import { generateur } from './alea';
import { MOI_ENSEIGNANT, rh } from './rh';
import { actionsEnvois } from './envois';
import { scolarite } from './scolarite';
import { creerStore, nouvelId } from './store';

export const JOURS = ['Lundi', 'Mardi', 'Mercredi', 'Jeudi', 'Vendredi', 'Samedi'];
export const CRENEAUX = ['07:30', '08:30', '09:30', '10:30', '11:30', '15:00', '16:00', '17:00'];
export const SALLES = ['A01', 'A02', 'A03', 'B08', 'B12', 'B14', 'Labo 1', 'Labo 2', 'Terrain'];

export interface Cours {
  id: string;
  classeId: string;
  jour: number;
  debut: string;
  duree: number;
  matiere: string;
  enseignantId: string | null;
  salle: string;
}

export interface Seance {
  id: string;
  date: string;
  coursId: string;
  classeId: string;
  matiere: string;
  enseignantId: string | null;
  debut: string;
  fin: string;
  salle: string;
  appel: 'a-faire' | 'fait';
  annulation?: { motif: string; par: string; heure: string };
}

export type Presence = 'present' | 'absent' | 'retard';

export interface Absence {
  id: string;
  eleveId: string;
  date: string;
  seance: string;
  justification: 'non-justifiee' | 'justificatif' | 'acceptee' | 'refusee';
  motif?: string;
  piece?: string;
  parentPrevenu: boolean;
}

export interface Incident {
  id: string;
  date: string;
  lieu: string;
  eleves: string[];
  description: string;
  declarant: string;
  gravite: 'mineur' | 'moyen' | 'grave';
}

export interface Sanction {
  id: string;
  eleveId: string;
  type: 'Avertissement' | 'Blâme' | 'Retenue' | 'Exclusion temporaire';
  duree?: string;
  motif: string;
  incidentId?: string;
  proposePar: string;
  date: string;
  /** validee = prononcée par la direction. */
  statut: 'proposee' | 'validee' | 'rejetee' | 'executee' | 'annulee';
  executeeLe?: string;
  annulation?: { date: string; motif: string };
}

export interface EntreeCahier {
  id: string;
  seanceId: string;
  contenu: string;
  devoir?: { enonce: string; pour: string; piece?: string };
}

const sco = scolarite.lire();
const affect = rh.lire().affectations;
const SECONDAIRE = ['6e', '5e', '4e', '3e', '2nde', '1ère', 'Tle'];

const fin = (debut: string, duree: number) => {
  const [h, m] = debut.split(':').map(Number);
  return `${String(h + duree).padStart(2, '0')}:${String(m).padStart(2, '0')}`;
};

const DOTATION: Array<[string, number]> = [
  ['Mathématiques', 5],
  ['Français', 5],
  ['Anglais', 3],
  ['SVT', 3],
  ['Physique-Chimie', 3],
  ['Histoire-Géographie', 3],
  ['EPS', 2],
];

// Emploi du temps : remplissage glouton par classe, sans conflit sauf un, volontaire, en 4e B.
const cours: Cours[] = [];
const occupe = new Set<string>();
for (const c of sco.classes.filter((x) => SECONDAIRE.includes(x.niveau))) {
  const libres = JOURS.flatMap((_, j) => (j === 5 ? ['07:30', '08:30', '09:30'] : CRENEAUX).map((h) => [j, h] as const));
  let k = Number(c.id.slice(1)) * 7;
  for (const [matiere, heures] of DOTATION) {
    let reste = heures;
    while (reste > 0 && libres.length) {
      const [jour, debut] = libres.splice(k % libres.length, 1)[0];
      k += 5;
      const ens = affect[c.id]?.[matiere] ?? null;
      const salleClasse = `${c.nom.slice(0, 1) <= '4' ? 'B' : 'A'}${String(Number(c.id.slice(1)) % 15).padStart(2, '0')}`;
      const labo = ['Labo 1', 'Labo 2'].find((l) => !occupe.has(`${jour}-${debut}-${l}`));
      const salle = matiere === 'EPS' ? 'Terrain' : (matiere === 'SVT' || matiere === 'Physique-Chimie') && labo ? labo : salleClasse;
      const cle = `${jour}-${debut}-${ens}`;
      if (ens && occupe.has(cle)) continue;
      if (ens) occupe.add(cle);
      occupe.add(`${jour}-${debut}-${salle}`);
      cours.push({ id: `co${cours.length + 1}`, classeId: c.id, jour, debut, duree: 1, matiere, enseignantId: ens, salle });
      reste--;
    }
  }
}
// Cours de l'enseignant connecté le jeudi (jour 3), cohérents avec l'accueil.
for (const [classeId, debut, salle] of [
  ['c15', '07:30', 'B12'],
  ['c15', '08:30', 'B12'],
  ['c14', '10:30', 'B08'],
  ['c20', '15:00', 'A03'],
  ['c20', '16:00', 'A03'],
] as const) {
  const i = cours.findIndex((x) => x.classeId === classeId && x.jour === 3 && x.debut === debut);
  const nouveau: Cours = { id: `co-moi-${classeId}-${debut}`, classeId, jour: 3, debut, duree: 1, matiere: 'Mathématiques', enseignantId: MOI_ENSEIGNANT, salle };
  if (i >= 0) cours[i] = nouveau;
  else cours.push(nouveau);
}
// Retire les autres cours de l'enseignant connecté sur ces créneaux du jeudi.
for (let i = cours.length - 1; i >= 0; i--) {
  const x = cours[i];
  if (x.enseignantId === MOI_ENSEIGNANT && x.jour === 3 && !x.id.startsWith('co-moi') && cours.some((y) => y.id.startsWith('co-moi') && y.debut === x.debut)) cours.splice(i, 1);
}
// Conflit volontaire : même enseignant, même heure, deux classes.
cours.push({ id: 'co-conflit', classeId: 'c14', jour: 1, debut: '07:30', duree: 1, matiere: 'Anglais', enseignantId: affect['c13']?.Anglais ?? 'p5', salle: 'B08' });
const autre = cours.find((x) => x.classeId === 'c13' && x.jour === 1 && x.debut === '07:30');
if (autre) {
  autre.matiere = 'Anglais';
  autre.enseignantId = affect['c13']?.Anglais ?? 'p5';
}

// Séances d'aujourd'hui (jeudi 10/12) générées à partir de l'emploi du temps.
const seances: Seance[] = cours
  .filter((x) => x.jour === 3)
  .map((x) => ({
    id: `se-${x.id}`,
    date: AUJOURDHUI,
    coursId: x.id,
    classeId: x.classeId,
    matiere: x.matiere,
    enseignantId: x.enseignantId,
    debut: x.debut,
    fin: fin(x.debut, x.duree),
    salle: x.salle,
    appel: x.debut < '09:30' ? 'fait' : 'a-faire',
  }));

const absences: Absence[] = [];
const elevesSec = sco.eleves.filter((e) => sco.classes.find((c) => c.id === e.classeId && SECONDAIRE.includes(c.niveau)));
for (let i = 0; i < 26; i++) {
  const e = elevesSec[(i * 53) % elevesSec.length];
  const jour = i < 9 ? AUJOURDHUI : `2026-12-0${9 - (i % 4)}`;
  absences.push({
    id: `ab${i + 1}`,
    eleveId: e.id,
    date: jour,
    seance: jour === AUJOURDHUI ? '07:30 – 09:30' : 'Journée',
    justification: i < 6 ? 'non-justifiee' : i < 10 ? 'justificatif' : i < 22 ? 'acceptee' : 'refusee',
    motif: i >= 6 && i < 10 ? ['Certificat médical', 'Décès dans la famille', 'Maladie (fièvre)', 'Rendez-vous administratif'][i - 6] : i >= 10 ? 'Maladie' : undefined,
    piece: i >= 6 && i < 10 ? 'justificatif.jpg' : undefined,
    parentPrevenu: i % 3 !== 0,
  });
}

// Historique depuis la rentrée : une quarantaine de demi-journées d'absence par jour d'école.
const r = generateur(1214);
const inscrits = sco.eleves.filter((e) => e.classeId);
for (let t = Date.UTC(2026, 8, 14); t < Date.UTC(2026, 11, 10); t += 86_400_000) {
  const jour = new Date(t);
  if (jour.getUTCDay() === 0 || jour.getUTCDay() === 6) continue;
  const date = jour.toISOString().slice(0, 10);
  const n = r.entier(30, 50);
  for (let k = 0; k < n; k++) {
    const e = r.choisir(inscrits);
    const matin = r.vrai(0.6);
    absences.push({
      id: `ah-${date}-${k}`,
      eleveId: e.id,
      date,
      seance: matin ? 'Matinée' : 'Après-midi',
      justification: r.vrai(0.7) ? 'acceptee' : r.vrai(0.7) ? 'non-justifiee' : 'refusee',
      motif: 'Maladie',
      parentPrevenu: true,
    });
  }
}

const premiers = elevesSec.slice(0, 40);

export const vieScolaire = creerStore({
  cours,
  publie: {} as Record<string, boolean>,
  // Mode http : absences du serveur (une par séance) regroupées par demi-journée côté client.
  absenceIds: {} as Record<string, string[]>,
  seances,
  appels: {} as Record<string, Record<string, { statut: Presence; minutes?: number }>>,
  absences,
  incidents: [
    { id: 'in1', date: '2026-12-10', lieu: 'Cour de récréation', eleves: [premiers[4].id, premiers[9].id], description: 'Bagarre pendant la récréation de 10 h, sans blessé.', declarant: 'Pacôme Adjaho (surveillant)', gravite: 'grave' },
    { id: 'in2', date: '2026-12-09', lieu: 'Salle B12', eleves: [premiers[12].id], description: 'Téléphone utilisé pendant le devoir de mathématiques.', declarant: 'Rodrigue Hounkpatin', gravite: 'moyen' },
    { id: 'in3', date: '2026-12-08', lieu: 'Entrée principale', eleves: [premiers[20].id], description: 'Tenue non conforme (pas de badge).', declarant: 'Pacôme Adjaho (surveillant)', gravite: 'mineur' },
    { id: 'in4', date: '2026-12-03', lieu: 'Salle A03', eleves: [premiers[27].id], description: 'Insolence envers un enseignant.', declarant: 'Afiavi Dossou', gravite: 'moyen' },
  ] as Incident[],
  sanctions: [
    { id: 'sa1', eleveId: premiers[4].id, type: 'Exclusion temporaire', duree: '2 jours', motif: 'Bagarre dans la cour', incidentId: 'in1', proposePar: 'Surveillant général', date: '2026-12-10', statut: 'proposee' },
    { id: 'sa2', eleveId: premiers[12].id, type: 'Retenue', duree: '2 heures (samedi)', motif: 'Téléphone en classe', incidentId: 'in2', proposePar: 'Rodrigue Hounkpatin', date: '2026-12-09', statut: 'proposee' },
    { id: 'sa3', eleveId: premiers[27].id, type: 'Avertissement', motif: 'Insolence', incidentId: 'in4', proposePar: 'Afiavi Dossou', date: '2026-12-04', statut: 'validee' },
    { id: 'sa4', eleveId: premiers[20].id, type: 'Retenue', duree: '1 heure (mercredi)', motif: 'Tenue non conforme répétée', incidentId: 'in3', proposePar: 'Pacôme Adjaho', date: '2026-12-08', statut: 'validee' },
    { id: 'sa5', eleveId: premiers[33].id, type: 'Retenue', duree: '2 heures (samedi)', motif: 'Retards répétés', proposePar: 'Pacôme Adjaho', date: '2026-11-20', statut: 'executee', executeeLe: '2026-11-28' },
  ] as Sanction[],
  cahier: [] as EntreeCahier[],
});

export type EtatVieScolaire = ReturnType<typeof vieScolaire.lire>;

/** Conflits : même enseignant ou même salle sur le même créneau (Terrain partagé). */
export function conflits(etat: EtatVieScolaire = vieScolaire.lire()) {
  const res = new Set<string>();
  const parCle = new Map<string, Cours[]>();
  for (const c of etat.cours) {
    for (const cle of [c.enseignantId ? `e-${c.jour}-${c.debut}-${c.enseignantId}` : null, c.salle !== 'Terrain' ? `s-${c.jour}-${c.debut}-${c.salle}` : null]) {
      if (!cle) continue;
      parCle.set(cle, [...(parCle.get(cle) ?? []), c]);
    }
  }
  for (const liste of parCle.values()) if (liste.length > 1) liste.forEach((c) => res.add(c.id));
  return res;
}

export const actionsVieScolaire = {
  deplacerCours(id: string, jour: number, debut: string) {
    vieScolaire.modifier((s) => ({ ...s, cours: s.cours.map((c) => (c.id === id ? { ...c, jour, debut } : c)) }));
  },
  ajouterCours(c: Omit<Cours, 'id'>) {
    vieScolaire.modifier((s) => ({ ...s, cours: [...s.cours, { ...c, id: nouvelId('co') }] }));
  },
  supprimerCours(id: string) {
    vieScolaire.modifier((s) => ({ ...s, cours: s.cours.filter((c) => c.id !== id) }));
  },
  publier(classeId: string) {
    vieScolaire.modifier((s) => ({ ...s, publie: { ...s.publie, [classeId]: true } }));
  },
  genererSeances(lundi: string) {
    return vieScolaire.lire().cours.length + lundi.length * 0;
  },
  /** Pas d'appel pour une séance annulée. Les parents des absents sont prévenus par SMS. */
  validerAppel(seanceId: string, presences: Record<string, { statut: Presence; minutes?: number }>, horsLigne: boolean) {
    const se = vieScolaire.lire().seances.find((x) => x.id === seanceId);
    if (!se || se.annulation || se.appel === 'fait') return false;
    if (!horsLigne) {
      const eleves = scolarite.lire().eleves;
      actionsEnvois.journaliser(
        Object.entries(presences)
          .filter(([, p]) => p.statut !== 'present')
          .flatMap(([eleveId, p]) => {
            const e = eleves.find((x) => x.id === eleveId);
            const t = e?.tuteurs.find((x) => x.urgence) ?? e?.tuteurs[0];
            if (!e || !t) return [];
            const objet = p.statut === 'absent' ? ('Absence' as const) : ('Retard' as const);
            const texte = p.statut === 'absent' ? `${e.prenoms} est absent(e) en ${se.matiere} (${se.debut}). Justifiez l’absence dans l’application.` : `${e.prenoms} est arrivé(e) avec ${p.minutes ?? 0} min de retard en ${se.matiere}.`;
            return [{ canal: 'sms' as const, objet, destinataire: t.nom, contact: t.telephone, texte }];
          }),
      );
    }
    vieScolaire.modifier((s) => {
      const seance = s.seances.find((x) => x.id === seanceId)!;
      const nouvelles: Absence[] = Object.entries(presences)
        .filter(([, p]) => p.statut === 'absent')
        .map(([eleveId]) => ({ id: nouvelId('ab'), eleveId, date: seance.date, seance: `${seance.debut} – ${seance.fin}`, justification: 'non-justifiee', parentPrevenu: false }));
      return {
        ...s,
        appels: { ...s.appels, [seanceId]: presences },
        seances: s.seances.map((x) => (x.id === seanceId ? { ...x, appel: 'fait' } : x)),
        absences: [...nouvelles, ...s.absences],
      };
    });
    return true;
  },
  /** Motif obligatoire ; impossible une fois l'appel fait. Les familles de la classe sont prévenues par SMS. */
  annulerSeance(seanceId: string, motif: string, par: string, heure: string) {
    const se = vieScolaire.lire().seances.find((x) => x.id === seanceId);
    if (!se || se.annulation || se.appel === 'fait' || motif.trim().length < 5) return 0;
    vieScolaire.modifier((s) => ({ ...s, seances: s.seances.map((x) => (x.id === seanceId ? { ...x, annulation: { motif: motif.trim(), par, heure } } : x)) }));
    return actionsEnvois.journaliser(
      scolarite
        .lire()
        .eleves.filter((e) => e.classeId === se.classeId)
        .flatMap((e) => {
          const t = e.tuteurs.find((x) => x.urgence) ?? e.tuteurs[0];
          return t ? [{ canal: 'sms' as const, objet: 'Séance annulée' as const, destinataire: t.nom, contact: t.telephone, texte: `${se.matiere} de ${se.debut} à ${se.fin} est annulé(e) aujourd’hui : ${motif.trim()}` }] : [];
        }),
    );
  },
  traiterJustificatif(id: string, accepte: boolean, motif?: string) {
    vieScolaire.modifier((s) => ({ ...s, absences: s.absences.map((a) => (a.id === id ? { ...a, justification: accepte ? 'acceptee' : 'refusee', motif: accepte ? a.motif : motif } : a)) }));
  },
  prevenirParent(id: string) {
    vieScolaire.modifier((s) => ({ ...s, absences: s.absences.map((a) => (a.id === id ? { ...a, parentPrevenu: true } : a)) }));
  },
  signalerIncident(i: Omit<Incident, 'id'>) {
    const id = nouvelId('in');
    vieScolaire.modifier((s) => ({ ...s, incidents: [{ ...i, id }, ...s.incidents] }));
    return id;
  },
  proposerSanction(x: Omit<Sanction, 'id' | 'statut'>) {
    vieScolaire.modifier((s) => ({ ...s, sanctions: [{ ...x, id: nouvelId('sa'), statut: 'proposee' }, ...s.sanctions] }));
  },
  deciderSanction(id: string, statut: 'validee' | 'rejetee') {
    vieScolaire.modifier((s) => ({ ...s, sanctions: s.sanctions.map((x) => (x.id === id && x.statut === 'proposee' ? { ...x, statut } : x)) }));
  },
  /** Seule une sanction prononcée s'exécute ou s'annule. */
  executerSanction(id: string) {
    vieScolaire.modifier((s) => ({ ...s, sanctions: s.sanctions.map((x) => (x.id === id && x.statut === 'validee' ? { ...x, statut: 'executee', executeeLe: AUJOURDHUI } : x)) }));
  },
  annulerSanction(id: string, motif: string) {
    vieScolaire.modifier((s) => ({ ...s, sanctions: s.sanctions.map((x) => (x.id === id && x.statut === 'validee' ? { ...x, statut: 'annulee', annulation: { date: AUJOURDHUI, motif } } : x)) }));
  },
  remplirCahier(e: Omit<EntreeCahier, 'id'>) {
    vieScolaire.modifier((s) => ({ ...s, cahier: [...s.cahier.filter((c) => c.seanceId !== e.seanceId), { ...e, id: nouvelId('ct') }] }));
  },
};

export { fin as finCours };

/** Devoirs de la 3e A (élève et parent de démonstration). */
export const DEVOIRS_DEMO: Array<{ matiere: string; intitule: string; pour: string }> = [
  { matiere: 'Mathématiques', intitule: 'Exercices 4 à 9 p. 112', pour: '2026-12-11' },
  { matiere: 'Anglais', intitule: 'Rédaction : My best holiday', pour: '2026-12-14' },
  { matiere: 'SVT', intitule: 'Schéma légendé de la cellule animale', pour: '2026-12-15' },
  { matiere: 'Français', intitule: 'Lire le chapitre 3 de « L’Enfant noir »', pour: '2026-12-15' },
];
/** Mode http : devoirs de l'élève lus sur le serveur. */
export const definirDevoirs = (liste: typeof DEVOIRS_DEMO) => DEVOIRS_DEMO.splice(0, DEVOIRS_DEMO.length, ...liste);

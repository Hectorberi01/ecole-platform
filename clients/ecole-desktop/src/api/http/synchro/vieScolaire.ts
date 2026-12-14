import { ErreurApi } from '../erreurs';
import { passerelle } from '../passerelle';
import { scolarite } from '../../../demo/scolarite';
import { JOURS, vieScolaire, type Absence, type Cours, type Incident, type Presence, type Sanction, type Seance } from '../../../demo/vieScolaire';
import { codeMatiere, compteDeLEmploye, employeDuCompte, matiereDe } from './rh';

const BASE = '/api/vie-scolaire/v1';

interface CreneauApi {
  classeId: string;
  jour: string;
  debut: string;
  fin: string;
  matiere: string;
  enseignant: string;
  salle: string | null;
  publie: boolean;
}

interface SeanceApi {
  id: string;
  classeId: string;
  date: string;
  debut: string;
  fin: string;
  matiere: string;
  enseignantId: string;
  statut: string;
  appelValide: boolean;
}

export interface AbsenceApi {
  id: string;
  eleveId: string;
  date: string;
  debut: string | null;
  statut: 'NonJustifiee' | 'JustificatifDepose' | 'Justifiee' | 'JustificatifRefuse';
  justificatifMotif: string | null;
  motifRefus: string | null;
}

interface IncidentApi {
  id: string;
  date: string;
  description: string;
  gravite: number;
  eleves: string[];
}

interface SanctionApi {
  id: string;
  eleveId: string;
  incidentId: string | null;
  type: string;
  dureeJours: number | null;
  debut: string;
  statut: 'Proposee' | 'Prononcee' | 'Executee' | 'Annulee';
  motifAnnulation: string | null;
}

const JUSTIFICATIONS: Record<AbsenceApi['statut'], Absence['justification']> = {
  NonJustifiee: 'non-justifiee',
  JustificatifDepose: 'justificatif',
  Justifiee: 'acceptee',
  JustificatifRefuse: 'refusee',
};
const TYPES_SANCTION: Record<string, Sanction['type']> = { Avertissement: 'Avertissement', Retenue: 'Retenue', ExclusionTemporaire: 'Exclusion temporaire' };
const TYPES_SANCTION_API: Record<string, string> = { Avertissement: 'Avertissement', Blâme: 'Avertissement', Retenue: 'Retenue', 'Exclusion temporaire': 'ExclusionTemporaire' };
const STATUTS_SANCTION: Record<SanctionApi['statut'], Sanction['statut']> = { Proposee: 'proposee', Prononcee: 'validee', Executee: 'executee', Annulee: 'annulee' };
const GRAVITES: Record<Incident['gravite'], number> = { mineur: 1, moyen: 2, grave: 3 };

const hm = (t: string) => t.slice(0, 5);
const heures = (debut: string, fin: string) => Math.max(1, Math.round((Number(fin.slice(0, 2)) * 60 + Number(fin.slice(3, 5)) - Number(debut.slice(0, 2)) * 60 - Number(debut.slice(3, 5))) / 60));
const idCours = (classeId: string, jour: number, debut: string) => `${classeId}|${jour}|${hm(debut)}`;
const iso = (d: Date) => d.toISOString().slice(0, 10);
const lundiDe = (d: Date) => {
  const l = new Date(d);
  l.setDate(d.getDate() - ((d.getDay() + 6) % 7));
  return l;
};

async function chargerEmploisDuTemps() {
  const creneaux = await passerelle.get<CreneauApi[]>(`${BASE}/creneaux`);
  const cours: Cours[] = creneaux.map((c) => {
    const jour = JOURS.indexOf(c.jour);
    return { id: idCours(c.classeId, jour, c.debut), classeId: c.classeId, jour, debut: hm(c.debut), duree: heures(c.debut, c.fin), matiere: matiereDe(c.matiere), enseignantId: employeDuCompte(c.enseignant), salle: c.salle ?? '' };
  });
  const publie = Object.fromEntries(creneaux.map((c) => [c.classeId, c.publie]));
  vieScolaire.modifier((s) => ({ ...s, cours, publie }));
}

/** Séances de la semaine en cours. */
async function chargerSeances() {
  const lundi = lundiDe(new Date());
  const dimanche = new Date(lundi);
  dimanche.setDate(lundi.getDate() + 6);
  const seances = await passerelle.get<SeanceApi[]>(`${BASE}/seances?du=${iso(lundi)}&au=${iso(dimanche)}`);
  const cours = vieScolaire.lire().cours;
  vieScolaire.modifier((s) => ({
    ...s,
    seances: seances.map((x): Seance => {
      const jour = (new Date(x.date).getDay() + 6) % 7;
      const id = idCours(x.classeId, jour, x.debut);
      return {
        id: x.id,
        date: x.date,
        coursId: id,
        classeId: x.classeId,
        matiere: matiereDe(x.matiere),
        enseignantId: employeDuCompte(x.enseignantId),
        debut: hm(x.debut),
        fin: hm(x.fin),
        salle: cours.find((c) => c.id === id)?.salle ?? '',
        appel: x.appelValide ? 'fait' : 'a-faire',
        ...(x.statut === 'Annulee' ? { annulation: { motif: 'Annulée', par: '—', heure: '' } } : {}),
      };
    }),
  }));
}

/** Une absence par élève et par demi-journée, comme dans les écrans (le serveur en compte une par séance). */
export function enregistrerAbsences(liste: AbsenceApi[]) {
  const groupes = new Map<string, AbsenceApi[]>();
  for (const a of liste) {
    const demi = a.debut && Number(a.debut.slice(0, 2)) >= 13 ? 'Après-midi' : 'Matinée';
    const cle = `${a.eleveId}|${a.date}|${demi}`;
    groupes.set(cle, [...(groupes.get(cle) ?? []), a]);
  }
  const absences: Absence[] = [];
  const absenceIds: Record<string, string[]> = {};
  for (const [cle, groupe] of groupes) {
    const premiere = groupe[0];
    absenceIds[premiere.id] = groupe.map((a) => a.id);
    absences.push({
      id: premiere.id,
      eleveId: premiere.eleveId,
      date: premiere.date,
      seance: cle.split('|')[2],
      justification: JUSTIFICATIONS[premiere.statut],
      ...(premiere.justificatifMotif || premiere.motifRefus ? { motif: premiere.justificatifMotif ?? premiere.motifRefus ?? undefined } : {}),
      parentPrevenu: true,
    });
  }
  vieScolaire.modifier((s) => ({ ...s, absences, absenceIds }));
}

async function chargerAbsences() {
  const annee = scolarite.lire().annees.find((a) => a.statut === 'ouverte');
  enregistrerAbsences(await passerelle.get<AbsenceApi[]>(`${BASE}/absences${annee ? `?depuis=${annee.debut}` : ''}`));
}

async function chargerDiscipline() {
  const [incidents, sanctions] = await Promise.all([passerelle.get<IncidentApi[]>(`${BASE}/incidents`), passerelle.get<SanctionApi[]>(`${BASE}/sanctions`)]);
  vieScolaire.modifier((s) => ({
    ...s,
    incidents: incidents.map((i) => ({ id: i.id, date: i.date, lieu: '', eleves: i.eleves, description: i.description, declarant: '—', gravite: i.gravite >= 3 ? 'grave' : i.gravite === 2 ? 'moyen' : 'mineur' })),
    sanctions: sanctions.map((x) => ({
      id: x.id,
      eleveId: x.eleveId,
      type: TYPES_SANCTION[x.type] ?? 'Avertissement',
      ...(x.dureeJours ? { duree: `${x.dureeJours} ${x.type === 'Retenue' ? 'heure(s)' : 'jour(s)'}` } : {}),
      motif: '',
      ...(x.incidentId ? { incidentId: x.incidentId } : {}),
      proposePar: '—',
      date: x.debut,
      statut: STATUTS_SANCTION[x.statut],
      ...(x.motifAnnulation ? { annulation: { date: x.debut, motif: x.motifAnnulation } } : {}),
    })),
  }));
}

/** Lectures autorisées par rôle (attributs [Autoriser] des requêtes Vie scolaire). */
const LECTURES: Record<string, Array<() => Promise<void>>> = {
  fondateur: [chargerEmploisDuTemps, chargerAbsences, chargerDiscipline],
  directeur: [chargerEmploisDuTemps, chargerAbsences, chargerDiscipline],
  censeur: [chargerEmploisDuTemps, chargerAbsences, chargerDiscipline],
  surveillant: [chargerEmploisDuTemps, chargerAbsences, chargerDiscipline],
  enseignant: [chargerEmploisDuTemps],
  secretaire: [chargerEmploisDuTemps],
};
const AVEC_SEANCES = new Set(['fondateur', 'directeur', 'censeur', 'surveillant', 'enseignant']);

/** À appeler après chargerScolarite et chargerRh (noms des enseignants). */
export async function chargerVieScolaire(role: string) {
  await Promise.all((LECTURES[role] ?? []).map((lire) => lire()));
  if (AVEC_SEANCES.has(role)) await Promise.all([chargerSeances(), chargerCahier()]);
}

/** Cahier de textes de la semaine en cours, rattaché aux séances. */
async function chargerCahier() {
  const lundi = lundiDe(new Date());
  const dimanche = new Date(lundi);
  dimanche.setDate(lundi.getDate() + 6);
  const entrees = await passerelle.get<Array<{ id: string; seanceId: string | null; contenu: string; consigne: string | null; remise: string | null }>>(`${BASE}/cahier-de-textes?du=${iso(lundi)}&au=${iso(dimanche)}`);
  vieScolaire.modifier((s) => ({
    ...s,
    cahier: entrees
      .filter((e) => e.seanceId)
      .map((e) => ({ id: e.id, seanceId: e.seanceId!, contenu: e.contenu, ...(e.consigne && e.remise ? { devoir: { enonce: e.consigne, pour: e.remise } } : {}) })),
  }));
}

const ETATS: Record<Presence, string> = { present: 'Present', absent: 'Absent', retard: 'Retard' };
const premierNombre = (texte?: string) => (texte && /\d+/.exec(texte) ? Number(/\d+/.exec(texte)![0]) : null);

/** Écritures Vie scolaire sur la passerelle ; les données touchées sont relues après chaque écriture. */
export const vieScolaireHttp = {
  /** Plus d'appel pour cette séance ; les familles sont prévenues par le serveur. */
  async annulerSeance(seanceId: string, motif: string) {
    await passerelle.post(`${BASE}/seances/${seanceId}/annulation`, { motif });
    await chargerSeances();
  },

  async remplirCahier(seanceId: string, contenu: string, devoir?: { enonce: string; pour: string }) {
    const se = vieScolaire.lire().seances.find((x) => x.id === seanceId);
    if (!se) throw new ErreurApi(404, 'Séance introuvable.');
    await passerelle.put(`${BASE}/seances/${seanceId}/cahier-de-textes`, {
      classeId: se.classeId,
      matiere: codeMatiere(se.matiere),
      date: se.date,
      contenu,
      devoir: devoir ? { consigne: devoir.enonce, remise: devoir.pour } : null,
    });
    await chargerCahier();
  },

  async validerAppel(seanceId: string, presences: Record<string, { statut: Presence; minutes?: number }>) {
    await passerelle.post(
      `${BASE}/seances/${seanceId}/appel`,
      { saisieLe: new Date().toISOString(), presences: Object.entries(presences).map(([eleveId, p]) => ({ eleveId, etat: ETATS[p.statut], minutesRetard: p.statut === 'retard' ? (p.minutes ?? 0) : null })) },
      { cleIdempotence: crypto.randomUUID() },
    );
    await Promise.all([chargerSeances(), chargerAbsences()]);
  },

  /** Envoie la semaine type de la classe (cours du client) puis la publie : les séances des 7 prochains jours sont planifiées. */
  async publier(classeId: string) {
    const annee = scolarite.lire().annees.find((a) => a.statut === 'ouverte');
    if (!annee) throw new ErreurApi(409, 'Aucune année scolaire ouverte.');
    const creneaux = vieScolaire
      .lire()
      .cours.filter((c) => c.classeId === classeId && c.enseignantId)
      .map((c) => {
        const [h, m] = c.debut.split(':').map(Number);
        return { jour: JOURS[c.jour], debut: c.debut, fin: `${String(h + c.duree).padStart(2, '0')}:${String(m).padStart(2, '0')}`, matiere: codeMatiere(c.matiere), enseignant: compteDeLEmploye(c.enseignantId!), salle: c.salle || null };
      });
    await passerelle.put(`${BASE}/classes/${classeId}/emploi-du-temps`, { anneeScolaireId: annee.id, creneaux });
    await passerelle.post(`${BASE}/classes/${classeId}/emploi-du-temps/publication`, { anneeScolaireId: annee.id });
    await Promise.all([chargerEmploisDuTemps(), chargerSeances()]);
  },

  /** Séances de la semaine du lundi, d'après les emplois du temps publiés. Renvoie le nombre créé. */
  async genererSeances(lundi: string): Promise<number> {
    const n = await passerelle.post<number>(`${BASE}/seances/planification`, { lundi });
    await chargerSeances();
    return n;
  },

  async signalerIncident(i: Omit<Incident, 'id'>) {
    const id = await passerelle.post<string>(`${BASE}/incidents`, { date: i.date, description: i.lieu ? `${i.description} (${i.lieu})` : i.description, gravite: GRAVITES[i.gravite], eleves: i.eleves });
    await chargerDiscipline();
    return id;
  },

  async proposerSanction(x: Omit<Sanction, 'id' | 'statut'>) {
    await passerelle.post(`${BASE}/sanctions`, { eleveId: x.eleveId, type: TYPES_SANCTION_API[x.type] ?? 'Avertissement', debut: x.date, duree: premierNombre(x.duree), incidentId: x.incidentId ?? null });
    await chargerDiscipline();
  },

  async deciderSanction(id: string, statut: 'validee' | 'rejetee', motif?: string) {
    await passerelle.post(`${BASE}/sanctions/${id}/validation`, { validee: statut === 'validee', motifRefus: statut === 'rejetee' ? (motif ?? 'Refusée par la direction.') : null });
    await chargerDiscipline();
  },

  /** Décision sur le justificatif déposé par la famille, pour chaque séance de la demi-journée. */
  async traiterJustificatif(id: string, accepte: boolean, motif?: string) {
    for (const absence of vieScolaire.lire().absenceIds[id] ?? [id]) {
      await passerelle.post(`${BASE}/absences/${absence}/justificatif/decision`, { accepte, motifRefus: accepte ? null : (motif ?? null) });
    }
    await chargerAbsences();
  },
};

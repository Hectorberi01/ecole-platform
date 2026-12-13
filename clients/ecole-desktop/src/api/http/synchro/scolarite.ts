import { passerelle } from '../passerelle';
import { scolarite, type AnneeScolaire, type Classe, type Eleve, type Niveau, type Tuteur } from '../../../demo/scolarite';

const BASE = '/api/scolarite/v1';

interface AnneeApi {
  id: string;
  libelle: string;
  debut: string;
  fin: string;
  statut: 'EnPreparation' | 'Ouverte' | 'Cloturee';
  periodes: Array<{ id: string; numero: number; debut: string; fin: string }>;
}

interface ClasseApi {
  id: string;
  anneeScolaireId: string;
  niveau: string;
  serie: string | null;
  nom: string;
  capacite: number;
  effectif: number;
  statut: 'Ouverte' | 'Fermee';
}

interface EleveApi {
  id: string;
  matricule: string;
  nom: string;
  prenoms: string;
  classe: string | null;
  identifiantPlateforme: string;
  sexe: 'Masculin' | 'Feminin';
  dateNaissance: string;
  lieuNaissance: string | null;
  classeId: string | null;
}

interface FicheApi {
  tuteurs: Array<{ id: string; nom: string; prenoms: string; telephone: string; lien: string; contactPrincipal: boolean }>;
}

const NIVEAUX: Record<string, Niveau> = {
  Maternelle1: 'Maternelle',
  Maternelle2: 'Maternelle',
  CI: 'CI',
  CP: 'CP',
  CE1: 'CE1',
  CE2: 'CE2',
  CM1: 'CM1',
  CM2: 'CM2',
  Sixieme: '6e',
  Cinquieme: '5e',
  Quatrieme: '4e',
  Troisieme: '3e',
  Seconde: '2nde',
  Premiere: '1ère',
  Terminale: 'Tle',
};
const NIVEAUX_API = Object.fromEntries(Object.entries(NIVEAUX).filter(([api]) => api !== 'Maternelle1').map(([api, n]) => [n, api])) as Record<Niveau, string>;
const LIENS: Record<string, Tuteur['lien']> = { Pere: 'Père', Mere: 'Mère' };
const LIENS_API: Record<Tuteur['lien'], string> = { Père: 'Pere', Mère: 'Mere', 'Tuteur légal': 'TuteurLegal' };
const STATUTS_ANNEE: Record<AnneeApi['statut'], AnneeScolaire['statut']> = { EnPreparation: 'preparation', Ouverte: 'ouverte', Cloturee: 'cloturee' };
const ORDINAUX = ['1er', '2e', '3e'];

const versAnnee = (a: AnneeApi): AnneeScolaire => ({
  id: a.id,
  libelle: a.libelle,
  debut: a.debut,
  fin: a.fin,
  statut: STATUTS_ANNEE[a.statut],
  periodes: a.periodes.map((p) => ({ libelle: `${ORDINAUX[p.numero - 1] ?? `${p.numero}e`} ${a.periodes.length === 2 ? 'semestre' : 'trimestre'}`, debut: p.debut, fin: p.fin })),
});

const versClasse = (c: ClasseApi): Classe => ({ id: c.id, nom: c.nom, niveau: NIVEAUX[c.niveau] ?? 'CI', serie: c.serie ?? undefined, capacite: c.capacite, statut: c.statut === 'Ouverte' ? 'ouverte' : 'fermee' });

const versEleve = (e: EleveApi, existant?: Eleve): Eleve => ({
  id: e.id,
  matricule: e.matricule,
  identifiant: e.identifiantPlateforme,
  nom: e.nom,
  prenoms: e.prenoms,
  sexe: e.sexe === 'Feminin' ? 'F' : 'M',
  naissance: e.dateNaissance,
  lieu: e.lieuNaissance ?? '',
  classeId: e.classeId,
  tuteurs: existant?.tuteurs ?? [],
  pieces: existant?.pieces ?? [],
  parcours: existant?.parcours ?? [],
});

async function tousLesEleves(): Promise<EleveApi[]> {
  const eleves: EleveApi[] = [];
  for (let page = 1; ; page++) {
    const { elements, total } = await passerelle.page<EleveApi>(`${BASE}/eleves?page=${page}&taille=200`);
    eleves.push(...elements);
    if (elements.length === 0 || eleves.length >= total) return eleves;
  }
}

/** Années, classes de l'année ouverte et élèves de l'école du jeton (les tuteurs se chargent avec la fiche). */
export async function chargerScolarite() {
  const annees = (await passerelle.get<AnneeApi[]>(`${BASE}/annees-scolaires`)).map(versAnnee);
  const ouverte = annees.find((a) => a.statut === 'ouverte');
  const classes = ouverte ? (await passerelle.get<ClasseApi[]>(`${BASE}/classes?anneeScolaireId=${ouverte.id}`)).map(versClasse) : [];
  const eleves = await tousLesEleves();
  const actuels = new Map(scolarite.lire().eleves.map((e) => [e.id, e]));
  scolarite.modifier((s) => ({ ...s, annees, classes, eleves: eleves.map((e) => versEleve(e, actuels.get(e.id))) }));
}

/** Tuteurs de la fiche (GET /eleves/{id}). */
export async function chargerFiche(eleveId: string) {
  const fiche = await passerelle.get<FicheApi>(`${BASE}/eleves/${eleveId}`);
  const tuteurs: Tuteur[] = fiche.tuteurs.map((t) => ({ id: t.id, nom: `${t.prenoms} ${t.nom}`, lien: LIENS[t.lien] ?? 'Tuteur légal', telephone: t.telephone, urgence: t.contactPrincipal }));
  scolarite.modifier((s) => ({ ...s, eleves: s.eleves.map((e) => (e.id === eleveId ? { ...e, tuteurs } : e)) }));
}

const decouper = (nomComplet: string) => {
  const mots = nomComplet.trim().split(/\s+/);
  return mots.length < 2 ? { prenoms: nomComplet.trim(), nom: nomComplet.trim() } : { prenoms: mots.slice(0, -1).join(' '), nom: mots[mots.length - 1] };
};

/** Actions de Scolarité sur la passerelle ; le store est rechargé après chaque écriture. */
export const scolariteHttp = {
  async creerClasse(c: Omit<Classe, 'id' | 'statut'>) {
    const annee = scolarite.lire().annees.find((a) => a.statut === 'ouverte');
    if (!annee) throw new Error('Aucune année scolaire ouverte.');
    await passerelle.post(`${BASE}/classes`, { anneeScolaireId: annee.id, niveau: NIVEAUX_API[c.niveau], serie: c.serie ?? null, nom: c.nom, capacite: c.capacite });
    await chargerScolarite();
  },

  async creerEleve(e: Omit<Eleve, 'id' | 'matricule' | 'identifiant'>): Promise<string> {
    const cree = await passerelle.post<{ id: string }>(`${BASE}/eleves`, {
      nom: e.nom,
      prenoms: e.prenoms,
      sexe: e.sexe === 'F' ? 'Feminin' : 'Masculin',
      dateNaissance: e.naissance,
      lieuNaissance: e.lieu || null,
      telephoneTuteur: e.tuteurs[0]?.telephone ?? null,
    });
    for (const t of e.tuteurs) await scolariteHttp.ajouterTuteur(cree.id, t, false);
    if (e.classeId) await passerelle.post(`${BASE}/inscriptions`, { eleveId: cree.id, classeId: e.classeId });
    await chargerScolarite();
    await chargerFiche(cree.id);
    return cree.id;
  },

  async ajouterTuteur(eleveId: string, t: Omit<Tuteur, 'id'>, recharger = true) {
    await passerelle.post(`${BASE}/eleves/${eleveId}/tuteurs`, { ...decouper(t.nom), telephone: t.telephone, lien: LIENS_API[t.lien] });
    if (recharger) await chargerFiche(eleveId);
  },

  async demanderInscription(eleveId: string, classeId: string) {
    await passerelle.post(`${BASE}/inscriptions`, { eleveId, classeId });
    await chargerScolarite();
  },
};

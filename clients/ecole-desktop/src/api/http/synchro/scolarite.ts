import { passerelle } from '../passerelle';
import { finance } from '../../../demo/finance';
import { scolarite, type AnneeScolaire, type Classe, type Eleve, type Inscription, type Niveau, type Tuteur } from '../../../demo/scolarite';

const BASE = '/api/scolarite/v1';

export interface AnneeApi {
  id: string;
  libelle: string;
  debut: string;
  fin: string;
  statut: 'EnPreparation' | 'Ouverte' | 'Cloturee';
  periodes: Array<{ id: string; numero: number; debut: string; fin: string }>;
}

export interface ClasseApi {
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
  photo: string | null;
}

interface InscriptionApi {
  id: string;
  eleveId: string;
  classeId: string;
  anneeScolaireId: string;
  type: 'Nouvelle' | 'Reinscription' | 'Transfert';
  statut: 'Demandee' | 'Validee' | 'Annulee' | 'Transferee';
  demandeeLe: string;
  motifAnnulation: string | null;
}

export interface FicheApi {
  id: string;
  matricule: string;
  identifiantPlateforme: string;
  nom: string;
  prenoms: string;
  sexe: 'Masculin' | 'Feminin';
  dateNaissance: string;
  lieuNaissance: string | null;
  classe: string | null;
  tuteurs: Array<{ id: string; nom: string; prenoms: string; telephone: string; lien: string; contactPrincipal: boolean }>;
  photo: string | null;
}

export const NIVEAUX: Record<string, Niveau> = {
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
export const NIVEAUX_API = Object.fromEntries(Object.entries(NIVEAUX).filter(([api]) => api !== 'Maternelle1').map(([api, n]) => [n, api])) as Record<Niveau, string>;
const LIENS: Record<string, Tuteur['lien']> = { Pere: 'Père', Mere: 'Mère' };
const LIENS_API: Record<Tuteur['lien'], string> = { Père: 'Pere', Mère: 'Mere', 'Tuteur légal': 'TuteurLegal' };
const STATUTS_ANNEE: Record<AnneeApi['statut'], AnneeScolaire['statut']> = { EnPreparation: 'preparation', Ouverte: 'ouverte', Cloturee: 'cloturee' };
const ORDINAUX = ['1er', '2e', '3e'];

export const versAnnee = (a: AnneeApi): AnneeScolaire => ({
  id: a.id,
  libelle: a.libelle,
  debut: a.debut,
  fin: a.fin,
  statut: STATUTS_ANNEE[a.statut],
  periodes: a.periodes.map((p) => ({ id: p.id, libelle: `${ORDINAUX[p.numero - 1] ?? `${p.numero}e`} ${a.periodes.length === 2 ? 'semestre' : 'trimestre'}`, debut: p.debut, fin: p.fin })),
});

export const versClasse = (c: ClasseApi): Classe => ({ id: c.id, nom: c.nom, niveau: NIVEAUX[c.niveau] ?? 'CI', serie: c.serie ?? undefined, capacite: c.capacite, statut: c.statut === 'Ouverte' ? 'ouverte' : 'fermee' });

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
  photoVersion: e.photo ?? undefined,
  tuteurs: existant?.tuteurs ?? [],
  pieces: existant?.pieces ?? [],
  parcours: existant?.parcours ?? [],
});

const TYPES_INSCRIPTION: Record<InscriptionApi['type'], Inscription['type']> = { Nouvelle: 'nouvelle', Reinscription: 'reinscription', Transfert: 'transfert' };
const STATUTS_INSCRIPTION: Record<InscriptionApi['statut'], Inscription['statut']> = { Demandee: 'demandee', Validee: 'validee', Annulee: 'annulee', Transferee: 'transferee' };

/** Frais d'inscription soldés d'après les échéances Finance (faux tant qu'elles ne sont pas chargées). */
export const fraisInscriptionPayes = (eleveId: string) => {
  const tranches = (finance.lire().echeancesApi[eleveId] ?? []).filter((t) => /inscription/i.test(t.libelle));
  return tranches.length > 0 && tranches.every((t) => t.statut === 'payee');
};

const versInscription = (i: InscriptionApi, annees: AnneeScolaire[]): Inscription => {
  const d = new Date(i.demandeeLe);
  return {
    id: i.id,
    eleveId: i.eleveId,
    annee: annees.find((a) => a.id === i.anneeScolaireId)?.libelle ?? '',
    classeId: i.classeId,
    type: TYPES_INSCRIPTION[i.type],
    statut: STATUTS_INSCRIPTION[i.statut],
    date: `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`,
    fraisPayes: fraisInscriptionPayes(i.eleveId),
    ...(i.motifAnnulation ? { motif: i.motifAnnulation } : {}),
  };
};

/** Inscriptions de l'année ouverte (secrétariat, direction, caisse, comptabilité). */
export async function chargerInscriptions() {
  const annees = scolarite.lire().annees;
  const ouverte = annees.find((a) => a.statut === 'ouverte');
  const liste = await passerelle.get<InscriptionApi[]>(`${BASE}/inscriptions${ouverte ? `?anneeScolaireId=${ouverte.id}` : ''}`);
  scolarite.modifier((s) => ({ ...s, inscriptions: liste.map((i) => versInscription(i, annees)) }));
}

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

export const versTuteurs = (fiche: FicheApi): Tuteur[] =>
  fiche.tuteurs.map((t) => ({ id: t.id, nom: `${t.prenoms} ${t.nom}`, lien: LIENS[t.lien] ?? 'Tuteur légal', telephone: t.telephone, urgence: t.contactPrincipal }));

/** Tuteurs de la fiche (GET /eleves/{id}). */
export async function chargerFiche(eleveId: string) {
  const fiche = await passerelle.get<FicheApi>(`${BASE}/eleves/${eleveId}`);
  const tuteurs = versTuteurs(fiche);
  scolarite.modifier((s) => ({ ...s, eleves: s.eleves.map((e) => (e.id === eleveId ? { ...e, tuteurs, photoVersion: fiche.photo ?? undefined } : e)) }));
}

const decouper = (nomComplet: string) => {
  const mots = nomComplet.trim().split(/\s+/);
  return mots.length < 2 ? { prenoms: nomComplet.trim(), nom: nomComplet.trim() } : { prenoms: mots.slice(0, -1).join(' '), nom: mots[mots.length - 1] };
};

/** Actions de Scolarité sur la passerelle ; le store est rechargé après chaque écriture. */
export interface RapportImportApi {
  id: string;
  crees: number;
  erreurs: Array<{ ligne: number; erreur: string }>;
}

export const scolariteHttp = {
  async modifierCapacite(classeId: string, capacite: number) {
    await passerelle.put(`${BASE}/classes/${classeId}/capacite`, { capacite });
    await chargerScolarite();
  },

  async fermerClasse(classeId: string) {
    await passerelle.post(`${BASE}/classes/${classeId}/fermeture`);
    await chargerScolarite();
  },

  /** Import Excel (.xlsx) : les lignes valides sont créées, le rapport liste les autres. */
  async importerEleves(fichier: File): Promise<RapportImportApi> {
    const corps = new FormData();
    corps.append('fichier', fichier);
    const rapport = await passerelle.formulaire<RapportImportApi>(`${BASE}/imports/eleves`, corps);
    await chargerScolarite();
    return rapport;
  },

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

  /** Le compte parent suit l'élève : Identité détache l'ancien compte. Contact principal : le premier tuteur restant le devient. */
  async detacherTuteur(eleveId: string, tuteurId: string) {
    await passerelle.delete(`${BASE}/eleves/${eleveId}/tuteurs/${tuteurId}`);
    await chargerFiche(eleveId);
  },

  /** Photo en data URL (JPG ou PNG) ; undefined la retire. */
  async changerPhoto(eleveId: string, photo: string | undefined) {
    if (!photo) await passerelle.delete(`${BASE}/eleves/${eleveId}/photo`);
    else {
      const blob = await (await fetch(photo)).blob();
      const corps = new FormData();
      corps.append('photo', blob, blob.type === 'image/png' ? 'photo.png' : 'photo.jpg');
      await passerelle.formulaire(`${BASE}/eleves/${eleveId}/photo`, corps);
    }
    await chargerFiche(eleveId);
  },

  /** Nom et prénoms suivent dans les autres services. */
  async corrigerEtatCivil(eleveId: string, ec: Pick<Eleve, 'nom' | 'prenoms' | 'sexe' | 'naissance' | 'lieu'>) {
    await passerelle.put(`${BASE}/eleves/${eleveId}/etat-civil`, {
      nom: ec.nom,
      prenoms: ec.prenoms,
      sexe: ec.sexe === 'F' ? 'Feminin' : 'Masculin',
      dateNaissance: ec.naissance,
      lieuNaissance: ec.lieu || null,
    });
    await chargerScolarite();
  },

  /** Un seul contact principal par élève. */
  async designerContactPrincipal(eleveId: string, tuteurId: string) {
    await passerelle.put(`${BASE}/eleves/${eleveId}/contact-principal/${tuteurId}`, {});
    await chargerFiche(eleveId);
  },

  /** Vaut pour tous les enfants du tuteur ; le compte parent passe au nouveau numéro. */
  async modifierTelephoneTuteur(eleveId: string, tuteurId: string, telephone: string) {
    await passerelle.put(`${BASE}/tuteurs/${tuteurId}/telephone`, { telephone });
    await chargerFiche(eleveId);
  },

  async demanderInscription(eleveId: string, classeId: string) {
    await passerelle.post(`${BASE}/inscriptions`, { eleveId, classeId });
    await chargerScolarite();
    await chargerInscriptions();
  },

  /** Validation par la direction : Finance crée alors l'échéancier de l'élève. */
  async validerInscription(id: string) {
    await passerelle.post(`${BASE}/inscriptions/${id}/validation`);
    await chargerScolarite();
    await chargerInscriptions();
  },

  async annulerInscription(id: string, motif: string) {
    await passerelle.post(`${BASE}/inscriptions/${id}/annulation`, { motif });
    await chargerScolarite();
    await chargerInscriptions();
  },
};

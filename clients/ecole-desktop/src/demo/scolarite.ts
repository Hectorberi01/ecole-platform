import { AUJOURDHUI } from '../domain/format';
import { generateur, NOMS, PRENOMS_F, PRENOMS_G, telephone } from './alea';
import { creerStore, nouvelId } from './store';

export const NIVEAUX = ['Maternelle', 'CI', 'CP', 'CE1', 'CE2', 'CM1', 'CM2', '6e', '5e', '4e', '3e', '2nde', '1ère', 'Tle'] as const;
export type Niveau = (typeof NIVEAUX)[number];
export const SECOND_CYCLE: Niveau[] = ['2nde', '1ère', 'Tle'];
export const SERIES = ['A1', 'A2', 'B', 'C', 'D', 'E', 'F1', 'F2', 'F3', 'F4', 'G1', 'G2', 'G3'] as const;

export interface Periode {
  /** Mode http : identifiant de la période (notes, bulletins). */
  id?: string;
  libelle: string;
  debut: string;
  fin: string;
}

export interface AnneeScolaire {
  id: string;
  libelle: string;
  debut: string;
  fin: string;
  statut: 'preparation' | 'ouverte' | 'cloturee';
  periodes: Periode[];
}

export interface Classe {
  id: string;
  nom: string;
  niveau: Niveau;
  serie?: string;
  capacite: number;
  statut: 'ouverte' | 'fermee';
}

export interface Tuteur {
  id: string;
  nom: string;
  lien: 'Père' | 'Mère' | 'Tuteur légal';
  telephone: string;
  urgence: boolean;
}

export interface Eleve {
  id: string;
  matricule: string;
  identifiant: string;
  nom: string;
  prenoms: string;
  sexe: 'M' | 'F';
  naissance: string;
  lieu: string;
  classeId: string | null;
  tuteurs: Tuteur[];
  pieces: string[];
  parcours: Array<{ annee: string; ecole: string; classe: string }>;
  arriveParTransfert?: string;
  /** Photo d'identité (data URL). */
  photo?: string;
  /** Mode http : version de la photo sur le serveur (image lue sur /eleves/{id}/photo). */
  photoVersion?: string;
  /** Journal des modifications du dossier. */
  modifications?: Array<{ date: string; quoi: string }>;
}

export type StatutInscription = 'demandee' | 'validee' | 'annulee' | 'transferee';

export interface Inscription {
  id: string;
  eleveId: string;
  annee: string;
  classeId: string;
  type: 'nouvelle' | 'reinscription' | 'transfert';
  statut: StatutInscription;
  date: string;
  fraisPayes: boolean;
  motif?: string;
}

export const ETAPES_TRANSFERT = ['Demandé', 'Consenti', 'Accepté', 'Libéré', 'Dossier transféré', 'Transféré', 'Accueilli'] as const;

export interface Transfert {
  id: string;
  eleveId: string | null;
  eleveNom: string;
  sens: 'sortant' | 'entrant';
  ecoleAutre: string;
  classeSouhaitee: string;
  date: string;
  etape: number;
  differe?: string;
  annule?: string;
  memeGroupe: boolean;
  /** Le parent qui demande consent du même coup. */
  demandePar?: 'ecole' | 'parent';
}

export const ANNUAIRE_ECOLES = ['CS Les Lauriers Cotonou', 'CS Les Lauriers Porto-Novo', 'Collège Saint-Michel', 'CEG Le Nokoué', 'CEG Godomey', 'CS La Rosée', 'EPP Le Phare', 'Complexe La Grâce'];
export const ECOLES_DU_GROUPE = ['CS Les Lauriers Cotonou', 'CS Les Lauriers Porto-Novo'];
export const ELEMENTS_TRANSFERABLES = ['État civil', 'Tuteurs', 'Bulletins publiés', 'Décisions du conseil', 'Documents officiels'];
export const ELEMENTS_NON_TRANSFERABLES = ['Paiements', 'Impayés', 'Sanctions', 'Données médicales'];

/** Motif de report visible du parent : 5 à 300 caractères, AUCUN chiffre (ni montant). */
export function erreurMotifReport(motif: string): string | null {
  const m = motif.trim();
  if (m.length < 5) return '5 caractères au moins.';
  if (m.length > 300) return '300 caractères au plus.';
  if (/\d/.test(m)) return 'Le motif ne doit contenir aucun chiffre ni montant.';
  return null;
}

/** Transfert en cours : ni annulé ni terminé. */
export const transfertEnCours = (t: Transfert) => !t.annule && t.etape < 6;

export interface Proposition {
  eleveId: string;
  decision: 'passage' | 'redoublement';
  classeProposee: string;
  confirmee: boolean;
}

export const ECOLE_COURANTE = 'CS Les Lauriers Calavi';

const r = generateur(2026);

const DEF_CLASSES: Array<[string, Niveau, string?]> = [
  ['Maternelle A', 'Maternelle'], ['CI A', 'CI'], ['CP A', 'CP'], ['CP B', 'CP'], ['CE1 A', 'CE1'], ['CE2 A', 'CE2'],
  ['CM1 A', 'CM1'], ['CM2 A', 'CM2'], ['CM2 B', 'CM2'], ['6e A', '6e'], ['6e B', '6e'], ['5e A', '5e'], ['4e A', '4e'],
  ['4e B', '4e'], ['3e A', '3e'], ['3e B', '3e'], ['2nde C', '2nde', 'C'], ['1ère D', '1ère', 'D'], ['Tle C', 'Tle', 'C'], ['Tle D', 'Tle', 'D'],
];

const classes: Classe[] = DEF_CLASSES.map(([nom, niveau, serie], i) => ({
  id: `c${i + 1}`,
  nom,
  niveau,
  serie,
  capacite: niveau === 'Maternelle' ? 30 : SECOND_CYCLE.includes(niveau) ? 45 : 40,
  statut: 'ouverte',
}));
classes.push({ id: 'c21', nom: '1ère A2', niveau: '1ère', serie: 'A2', capacite: 40, statut: 'ouverte' });

const AGE_PAR_NIVEAU: Record<Niveau, number> = { Maternelle: 5, CI: 6, CP: 7, CE1: 8, CE2: 9, CM1: 10, CM2: 11, '6e': 12, '5e': 13, '4e': 14, '3e': 15, '2nde': 16, '1ère': 17, Tle: 18 };
const VILLES = ['Abomey-Calavi', 'Cotonou', 'Porto-Novo', 'Ouidah', 'Bohicon', 'Allada'];

const eleves: Eleve[] = [];
const inscriptions: Inscription[] = [];
let num = 1;

for (const c of classes) {
  if (c.id === 'c21') continue;
  const effectif = r.entier(Math.round(c.capacite * 0.6), c.capacite - 2);
  for (let k = 0; k < effectif; k++) {
    const sexe = r.vrai(0.5) ? 'F' : 'M';
    const nom = r.choisir(NOMS);
    const prenoms = sexe === 'F' ? r.choisir(PRENOMS_F) : r.choisir(PRENOMS_G);
    const annee = 2026 - AGE_PAR_NIVEAU[c.niveau];
    const id = `e${num}`;
    const pere = r.choisir(PRENOMS_G);
    eleves.push({
      id,
      matricule: `2026-${String(num).padStart(4, '0')}`,
      identifiant: `EL-${(num * 7919).toString(36).toUpperCase().padStart(4, 'X').slice(0, 4)}-${(num * 104729).toString(36).toUpperCase().slice(-4)}`,
      nom,
      prenoms,
      sexe,
      naissance: `${annee}-${String(r.entier(1, 12)).padStart(2, '0')}-${String(r.entier(1, 28)).padStart(2, '0')}`,
      lieu: r.choisir(VILLES),
      classeId: c.id,
      tuteurs: [
        { id: `t${num}a`, nom: `${pere} ${nom}`, lien: 'Père', telephone: telephone(r), urgence: true },
        ...(r.vrai(0.6) ? [{ id: `t${num}b`, nom: `${r.choisir(PRENOMS_F)} ${nom}`, lien: 'Mère' as const, telephone: telephone(r), urgence: false }] : []),
      ],
      pieces: ['Acte de naissance', 'Photo', ...(r.vrai(0.7) ? ['Certificat de scolarité'] : [])],
      parcours: r.vrai(0.3) ? [{ annee: '2024-2025', ecole: 'EPP Godomey Centre', classe: 'Classe précédente' }] : [],
    });
    inscriptions.push({
      id: `i${num}`,
      eleveId: id,
      annee: '2026-2027',
      classeId: c.id,
      type: r.vrai(0.75) ? 'reinscription' : 'nouvelle',
      statut: 'validee',
      date: `2026-09-${String(r.entier(1, 20)).padStart(2, '0')}`,
      fraisPayes: true,
    });
    num++;
  }
}

// Élèves dont l'inscription attend une validation.
const enAttente: Array<[string, string, 'M' | 'F', string, boolean]> = [
  ['Gbaguidi', 'Mahugnon', 'M', 'c3', false],
  ['Soumanou', 'Aïcha', 'F', 'c10', true],
  ['Ahouandjinou', 'Jean-Eudes', 'M', 'c17', true],
  ['Dansou', 'Fifamè', 'F', 'c1', false],
];
for (const [nom, prenoms, sexe, classeId, payes] of enAttente) {
  const id = `e${num}`;
  eleves.push({
    id,
    matricule: `2026-${String(num).padStart(4, '0')}`,
    identifiant: `EL-N${num}-${prenoms.slice(0, 2).toUpperCase()}Q2`,
    nom,
    prenoms,
    sexe,
    naissance: '2015-04-12',
    lieu: 'Cotonou',
    classeId: null,
    tuteurs: [{ id: `t${num}a`, nom: `Rodrigue ${nom}`, lien: 'Père', telephone: telephone(r), urgence: true }],
    pieces: payes ? ['Acte de naissance', 'Photo', 'Certificat de scolarité'] : ['Photo'],
    parcours: [],
  });
  inscriptions.push({ id: `i${num}`, eleveId: id, annee: '2026-2027', classeId, type: 'nouvelle', statut: 'demandee', date: `2026-12-0${7 + (num % 3)}`, fraisPayes: payes });
  num++;
}

// Famille de démonstration (rôles parent et élève) : Ulrich (3e A) et Grâce (CM2 B) Tossou.
const tuteurTossou: Tuteur = { id: 'tossou-pere', nom: 'Fiacre Tossou', lien: 'Père', telephone: '+229 01 97 12 34 56', urgence: true };
export const ENFANTS_DEMO: string[] = [];
/** Mode http : les enfants (ou l'élève) du compte connecté remplacent la famille de démonstration. */
export const definirEnfants = (ids: string[]) => ENFANTS_DEMO.splice(0, ENFANTS_DEMO.length, ...ids);
for (const [classeId, prenoms, sexe] of [['c15', 'Ulrich', 'M'], ['c9', 'Grâce', 'F']] as const) {
  const e = eleves.find((x) => x.classeId === classeId)!;
  Object.assign(e, { nom: 'Tossou', prenoms, sexe, tuteurs: [tuteurTossou] });
  ENFANTS_DEMO.push(e.id);
}
// Ulrich vient d'un collège qui n'utilise pas la plateforme : bulletins saisis d'après le papier.
eleves.find((x) => x.id === ENFANTS_DEMO[0])!.parcours = [{ annee: '2025-2026', ecole: 'Collège privé Les Cocotiers', classe: '4e B' }];

const eleveEntrant = `e${num}`;
eleves.push({
  id: eleveEntrant,
  matricule: `2026-${String(num).padStart(4, '0')}`,
  identifiant: 'EL-7K3M-9QX2',
  nom: 'Djossou',
  prenoms: 'Christelle',
  sexe: 'F',
  naissance: '2012-02-03',
  lieu: 'Abomey-Calavi',
  classeId: 'c13',
  tuteurs: [{ id: 'tx1', nom: 'Hermann Djossou', lien: 'Père', telephone: '+229 01 97 45 21 08', urgence: true }],
  pieces: ['Acte de naissance', 'Photo', 'Bulletins 2025-2026 (reçus)'],
  parcours: [
    { annee: '2025-2026', ecole: 'CEG Godomey', classe: '5e B' },
    { annee: '2026-2027', ecole: 'CEG Godomey', classe: '4e A (jusqu’au 09/12)' },
  ],
  arriveParTransfert: 'CEG Godomey',
});
inscriptions.push({ id: `i${num}`, eleveId: eleveEntrant, annee: '2026-2027', classeId: 'c13', type: 'transfert', statut: 'validee', date: '2026-12-09', fraisPayes: false });
num++;

const transferts: Transfert[] = [
  { id: 'tr1', eleveId: eleveEntrant, eleveNom: 'Christelle Djossou', sens: 'entrant', ecoleAutre: 'CEG Godomey', classeSouhaitee: '4e', date: '2026-12-02', etape: 6, memeGroupe: false },
  { id: 'tr2', eleveId: null, eleveNom: 'Moïse Yessoufou', sens: 'entrant', ecoleAutre: 'CS La Rosée', classeSouhaitee: 'CM1', date: '2026-12-06', etape: 1, memeGroupe: false },
  { id: 'tr3', eleveId: 'e45', eleveNom: '', sens: 'sortant', ecoleAutre: 'CS Les Lauriers Cotonou', classeSouhaitee: 'CE2', date: '2026-12-04', etape: 2, memeGroupe: true },
  { id: 'tr4', eleveId: 'e212', eleveNom: '', sens: 'sortant', ecoleAutre: 'Collège Saint-Michel', classeSouhaitee: '5e', date: '2026-11-28', etape: 2, differe: 'Frais du premier trimestre non soldés.', memeGroupe: false },
  { id: 'tr6', eleveId: ENFANTS_DEMO[1], eleveNom: '', sens: 'sortant', ecoleAutre: 'Complexe La Grâce', classeSouhaitee: 'CM2', date: '2026-12-09', etape: 0, memeGroupe: false, demandePar: 'ecole' },
  { id: 'tr5', eleveId: 'e301', eleveNom: '', sens: 'sortant', ecoleAutre: 'CEG Le Nokoué', classeSouhaitee: '4e', date: '2026-11-15', etape: 6, memeGroupe: false },
];
for (const t of transferts) {
  if (!t.eleveNom && t.eleveId) {
    const e = eleves.find((x) => x.id === t.eleveId)!;
    t.eleveNom = `${e.prenoms} ${e.nom}`;
  }
}

const propositions: Proposition[] = eleves
  .filter((e) => e.classeId === 'c15' || e.classeId === 'c9')
  .slice(0, 18)
  .map((e, i) => {
    const c = classes.find((x) => x.id === e.classeId)!;
    const redouble = i % 6 === 4;
    return { eleveId: e.id, decision: redouble ? 'redoublement' : 'passage', classeProposee: redouble ? c.niveau : c.niveau === '3e' ? '2nde' : '6e', confirmee: false };
  });

export const scolarite = creerStore({
  annees: [
    { id: 'a1', libelle: '2025-2026', debut: '2025-09-15', fin: '2026-07-03', statut: 'cloturee', periodes: [] },
    {
      id: 'a2',
      libelle: '2026-2027',
      debut: '2026-09-14',
      fin: '2027-07-02',
      statut: 'ouverte',
      periodes: [
        { libelle: '1er trimestre', debut: '2026-09-14', fin: '2026-12-18' },
        { libelle: '2e trimestre', debut: '2027-01-04', fin: '2027-03-26' },
        { libelle: '3e trimestre', debut: '2027-04-12', fin: '2027-07-02' },
      ],
    },
  ] as AnneeScolaire[],
  classes,
  eleves,
  inscriptions,
  transferts,
  propositions,
});

export type EtatScolarite = ReturnType<typeof scolarite.lire>;

// Sélecteurs et actions

export const nomComplet = (e: Eleve) => `${e.prenoms} ${e.nom}`;
export const effectif = (etat: EtatScolarite, classeId: string) => etat.eleves.filter((e) => e.classeId === classeId).length;
export const classeDe = (etat: EtatScolarite, id: string | null) => etat.classes.find((c) => c.id === id);
export const eleveParId = (id: string) => scolarite.lire().eleves.find((e) => e.id === id);

export function elevesSimilaires(nom: string, prenoms: string, naissance: string) {
  const n = nom.trim().toLowerCase();
  const p = prenoms.trim().toLowerCase();
  if (n.length < 2) return [];
  return scolarite.lire().eleves.filter(
    (e) => e.nom.toLowerCase() === n && (e.prenoms.toLowerCase().startsWith(p.slice(0, 3)) || (naissance && e.naissance === naissance)),
  );
}

export function tuteurParTelephone(tel: string) {
  const t = tel.replace(/\s/g, '');
  if (t.length < 8) return null;
  for (const e of scolarite.lire().eleves) {
    const tu = e.tuteurs.find((x) => x.telephone.replace(/\s/g, '').endsWith(t.slice(-8)));
    if (tu) return { tuteur: tu, enfants: scolarite.lire().eleves.filter((x) => x.tuteurs.some((y) => y.telephone === tu.telephone)) };
  }
  return null;
}

/** Élèves connus d'autres écoles de la plateforme (démo) : leur identité peut être reprise. */
export interface EleveConnu {
  identifiant: string;
  nom: string;
  prenoms: string;
  sexe: 'M' | 'F';
  naissance: string;
  lieu: string;
  ecole: string;
  classe: string;
  annee: string;
}

export const ANNUAIRE_ELEVES_PLATEFORME: EleveConnu[] = [
  { identifiant: 'EL-4F8T-2KD7', nom: 'Hounkpè', prenoms: 'Sèdjro Arnaud', sexe: 'M', naissance: '2013-05-12', lieu: 'Cotonou', ecole: 'Collège Saint-Michel', classe: '5e C', annee: '2025-2026' },
  { identifiant: 'EL-9B2C-7PL4', nom: 'Agossa', prenoms: 'Merveille', sexe: 'F', naissance: '2016-09-03', lieu: 'Porto-Novo', ecole: 'CS Les Lauriers Porto-Novo', classe: 'CE2 A', annee: '2025-2026' },
  { identifiant: 'EL-3H6R-5WN8', nom: 'Dossou-Yovo', prenoms: 'Brice', sexe: 'M', naissance: '2010-01-27', lieu: 'Abomey', ecole: 'CEG Le Nokoué', classe: '2nde C', annee: '2025-2026' },
];

const sansAccents = (t: string) => t.normalize('NFD').replace(/[\u0300-\u036f]/g, '').trim().toLowerCase();

/** Même identifiant, ou même nom, même date de naissance et prénoms proches. Jamais un élève déjà dans l'école. */
export function elevesConnusPlateforme(nom: string, prenoms: string, naissance: string, identifiant = '') {
  const dejaIci = new Set(scolarite.lire().eleves.map((e) => e.identifiant));
  const id = identifiant.trim().toUpperCase();
  return ANNUAIRE_ELEVES_PLATEFORME.filter(
    (x) =>
      !dejaIci.has(x.identifiant) &&
      ((id.length >= 6 && x.identifiant === id) ||
        (sansAccents(nom) === sansAccents(x.nom) && !!naissance && naissance === x.naissance && sansAccents(x.prenoms).startsWith(sansAccents(prenoms).slice(0, 3)) && prenoms.trim().length >= 2)),
  );
}

export const telephoneBeninValide = (t: string) => /^(\+229)?01\d{8}$/.test(t.replace(/[\s.-]/g, ''));

export function erreurEtatCivil(e: { nom: string; prenoms: string; naissance: string; lieu: string }) {
  if (e.nom.trim().length < 2) return 'Le nom est obligatoire.';
  if (e.prenoms.trim().length < 2) return 'Les prénoms sont obligatoires.';
  if (!e.naissance) return 'La date de naissance est obligatoire.';
  if (e.naissance < '1995-01-01' || e.naissance > '2024-12-31') return 'Date de naissance improbable pour un élève.';
  if (e.lieu.trim().length < 2) return 'Le lieu de naissance est obligatoire.';
  return null;
}

const noter = (e: Eleve, quoi: string): Eleve => ({ ...e, modifications: [{ date: AUJOURDHUI, quoi }, ...(e.modifications ?? [])] });
const majEleve = (id: string, f: (e: Eleve) => Eleve) => scolarite.modifier((s) => ({ ...s, eleves: s.eleves.map((e) => (e.id === id ? f(e) : e)) }));

/** Contenu des pièces téléversées pendant la session (data URL), par « élève/nom ». */
export const FICHIERS_PIECES = new Map<string, string>();
export const MAX_PIECES = 20;

export const actionsScolarite = {
  ouvrirAnnee(a: Omit<AnneeScolaire, 'id' | 'statut'>) {
    scolarite.modifier((s) => ({ ...s, annees: [...s.annees, { ...a, id: nouvelId('a'), statut: 'preparation' }] }));
  },
  cloturerAnnee(id: string) {
    scolarite.modifier((s) => ({ ...s, annees: s.annees.map((a) => (a.id === id ? { ...a, statut: 'cloturee' } : a)) }));
  },
  activerAnnee(id: string) {
    scolarite.modifier((s) => ({ ...s, annees: s.annees.map((a) => (a.id === id ? { ...a, statut: 'ouverte' } : a)) }));
  },
  creerClasse(c: Omit<Classe, 'id' | 'statut'>) {
    scolarite.modifier((s) => ({ ...s, classes: [...s.classes, { ...c, id: nouvelId('c'), statut: 'ouverte' }] }));
  },
  modifierCapacite(id: string, capacite: number) {
    scolarite.modifier((s) => ({ ...s, classes: s.classes.map((c) => (c.id === id ? { ...c, capacite } : c)) }));
  },
  fermerClasse(id: string) {
    scolarite.modifier((s) => ({ ...s, classes: s.classes.map((c) => (c.id === id ? { ...c, statut: 'fermee' } : c)) }));
  },
  /** Avec identifiantRepris : l'élève garde l'identifiant qu'il a déjà sur la plateforme. */
  creerEleve(e: Omit<Eleve, 'id' | 'matricule' | 'identifiant'>, identifiantRepris?: string): string {
    const id = nouvelId('e');
    const n = scolarite.lire().eleves.length + 1;
    const identifiant = identifiantRepris ?? `EL-${id.toUpperCase().replace('-', '')}-NEW`;
    scolarite.modifier((s) => ({
      ...s,
      eleves: [...s.eleves, { ...e, id, matricule: `2026-${String(n).padStart(4, '0')}`, identifiant }],
    }));
    return id;
  },
  modifierEtatCivil(id: string, ec: Pick<Eleve, 'nom' | 'prenoms' | 'sexe' | 'naissance' | 'lieu'>) {
    if (erreurEtatCivil(ec)) return false;
    majEleve(id, (e) => noter({ ...e, nom: ec.nom.trim(), prenoms: ec.prenoms.trim(), sexe: ec.sexe, naissance: ec.naissance, lieu: ec.lieu.trim() }, 'État civil modifié'));
    return true;
  },
  definirPhoto(id: string, photo: string | undefined) {
    majEleve(id, (e) => noter({ ...e, photo }, photo ? 'Photo remplacée' : 'Photo retirée'));
  },
  /** Téléphone et contact d'urgence ; il reste toujours au moins un contact d'urgence. */
  modifierTuteurs(id: string, maj: Array<Pick<Tuteur, 'id' | 'telephone' | 'urgence'>>) {
    if (maj.some((t) => !telephoneBeninValide(t.telephone)) || !maj.some((t) => t.urgence)) return false;
    majEleve(id, (e) => noter({ ...e, tuteurs: e.tuteurs.map((t) => ({ ...t, ...maj.find((x) => x.id === t.id) })) }, 'Tuteurs mis à jour'));
    return true;
  },
  /** Refusé pour le dernier tuteur ; si le contact d'urgence part, le premier restant le devient. */
  detacherTuteur(id: string, tuteurId: string) {
    const e = scolarite.lire().eleves.find((x) => x.id === id);
    const t = e?.tuteurs.find((x) => x.id === tuteurId);
    if (!e || !t || e.tuteurs.length < 2) return false;
    majEleve(id, (x) => {
      const restants = x.tuteurs.filter((y) => y.id !== tuteurId);
      const tuteurs = restants.some((y) => y.urgence) ? restants : restants.map((y, i) => ({ ...y, urgence: i === 0 }));
      return noter({ ...x, tuteurs }, `${t.nom} détaché(e) du dossier`);
    });
    return true;
  },
  retirerPiece(id: string, nom: string) {
    FICHIERS_PIECES.delete(`${id}/${nom}`);
    majEleve(id, (e) => noter({ ...e, pieces: e.pieces.filter((p) => p !== nom) }, `Pièce « ${nom} » retirée`));
  },
  importer(nombre: number) {
    const r2 = generateur(nombre);
    const nouveaux: Eleve[] = Array.from({ length: nombre }, (_, i) => {
      const sexe = r2.vrai(0.5) ? 'F' : 'M';
      return {
        id: nouvelId('e'),
        matricule: `2026-I${String(i + 1).padStart(3, '0')}`,
        identifiant: `EL-IMP-${String(i + 1).padStart(4, '0')}`,
        nom: r2.choisir(NOMS),
        prenoms: sexe === 'F' ? r2.choisir(PRENOMS_F) : r2.choisir(PRENOMS_G),
        sexe,
        naissance: '2014-01-01',
        lieu: 'Cotonou',
        classeId: null,
        tuteurs: [],
        pieces: [],
        parcours: [],
      } satisfies Eleve;
    });
    scolarite.modifier((s) => ({ ...s, eleves: [...s.eleves, ...nouveaux] }));
  },
  /** Pièce jointe au dossier ; le contenu reste en mémoire (démo). */
  ajouterPiece(eleveId: string, nom: string, contenu: string) {
    FICHIERS_PIECES.set(`${eleveId}/${nom}`, contenu);
    scolarite.modifier((s) => ({ ...s, eleves: s.eleves.map((e) => (e.id === eleveId && !e.pieces.includes(nom) ? { ...e, pieces: [...e.pieces, nom] } : e)) }));
  },
  ajouterTuteur(eleveId: string, t: Omit<Tuteur, 'id'>) {
    scolarite.modifier((s) => ({ ...s, eleves: s.eleves.map((e) => (e.id === eleveId ? { ...e, tuteurs: [...e.tuteurs, { ...t, id: nouvelId('t') }] } : e)) }));
  },
  demanderInscription(eleveId: string, classeId: string, type: Inscription['type']) {
    scolarite.modifier((s) => ({
      ...s,
      inscriptions: [...s.inscriptions, { id: nouvelId('i'), eleveId, annee: '2026-2027', classeId, type, statut: 'demandee', date: AUJOURDHUI, fraisPayes: false }],
    }));
  },
  validerInscription(id: string) {
    scolarite.modifier((s) => {
      const ins = s.inscriptions.find((i) => i.id === id)!;
      return {
        ...s,
        inscriptions: s.inscriptions.map((i) => (i.id === id ? { ...i, statut: 'validee' } : i)),
        eleves: s.eleves.map((e) => (e.id === ins.eleveId ? { ...e, classeId: ins.classeId } : e)),
      };
    });
  },
  annulerInscription(id: string, motif: string) {
    scolarite.modifier((s) => ({ ...s, inscriptions: s.inscriptions.map((i) => (i.id === id ? { ...i, statut: 'annulee', motif } : i)) }));
  },
  changerClasse(id: string, classeId: string) {
    scolarite.modifier((s) => {
      const ins = s.inscriptions.find((i) => i.id === id)!;
      return {
        ...s,
        inscriptions: s.inscriptions.map((i) => (i.id === id ? { ...i, classeId } : i)),
        eleves: ins.statut === 'validee' ? s.eleves.map((e) => (e.id === ins.eleveId ? { ...e, classeId } : e)) : s.eleves,
      };
    });
  },
  confirmerPropositions(ids: string[]) {
    scolarite.modifier((s) => ({ ...s, propositions: s.propositions.map((p) => (ids.includes(p.eleveId) ? { ...p, confirmee: true } : p)) }));
  },
  demanderTransfert(eleveId: string, ecole: string, classe: string, memeGroupe: boolean, demandePar: 'ecole' | 'parent' = 'ecole') {
    const e = eleveParId(eleveId)!;
    const id = nouvelId('tr');
    scolarite.modifier((s) => ({
      ...s,
      transferts: [
        { id, eleveId, eleveNom: nomComplet(e), sens: 'sortant', ecoleAutre: ecole, classeSouhaitee: classe, date: AUJOURDHUI, etape: memeGroupe || demandePar === 'parent' ? 1 : 0, memeGroupe, demandePar },
        ...s.transferts,
      ],
    }));
    return id;
  },
  avancerTransfert(id: string, etape: number) {
    scolarite.modifier((s) => ({ ...s, transferts: s.transferts.map((t) => (t.id === id ? { ...t, etape, differe: undefined } : t)) }));
  },
  differerTransfert(id: string, motif: string) {
    scolarite.modifier((s) => ({ ...s, transferts: s.transferts.map((t) => (t.id === id ? { ...t, differe: motif } : t)) }));
  },
  refuserTransfert(id: string, motif: string) {
    scolarite.modifier((s) => ({ ...s, transferts: s.transferts.map((t) => (t.id === id ? { ...t, annule: motif } : t)) }));
  },
};

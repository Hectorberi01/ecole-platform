import type { Role } from '../domain/roles';

export type Periode = 'mois' | 'trimestre' | 'annee';

export interface EcoleResume {
  id: string;
  nom: string;
  ville: string;
  groupe?: string;
}

/** Une école et les rôles que l'utilisateur y détient. */
export interface Rattachement {
  ecole: EcoleResume;
  roles: Role[];
}

export interface Utilisateur {
  nom: string;
  rattachements: Rattachement[];
}

// Reporting : GET /api/reporting/v1/tableau-de-bord?ecoleIds=…
export interface IndicateursEcole {
  periode: Periode;
  encaisse: number;
  attendu: number;
  tauxRecouvrement: number;
  impayesTotal: number;
  impayesParClasse: Array<{ classe: string; eleves: number; montant: number }>;
  effectif: number;
  effectifParNiveau: Array<{ niveau: string; effectif: number }>;
  masseSalariale: number;
  ratioMasseSalarialeRecettes: number;
  tauxAssiduite: number;
  tauxReussite: number;
  moyenneGenerale: number;
  recouvrementParMois: Array<{ mois: string; encaisse: number; attendu: number }>;
}

// Reporting : GET /api/reporting/v1/comparaison-ecoles
export interface ComparaisonEcoles {
  periode: Periode;
  ecoles: Array<{ ecole: EcoleResume; indicateurs: IndicateursEcole }>;
}

export interface AccueilCenseur {
  tauxSaisieNotes: number;
  notesEnRetard: Array<{ classe: string; matiere: string; enseignant: string; joursRetard: number }>;
  sanctionsAValider: Array<{ id: string; eleve: string; classe: string; motif: string; proposePar: string; date: string }>;
  conseilsAVenir: Array<{ classe: string; date: string; heure: string }>;
  saisieParNiveau: Array<{ niveau: string; taux: number }>;
}

export interface AccueilSecretaire {
  inscriptionsEnAttente: Array<{ eleve: string; classe: string; date: string; piecesManquantes: string[] }>;
  demandesDocuments: Array<{ id: string; type: string; eleve: string; demandeur: string; date: string }>;
  transfertsEntrants: Array<{ eleve: string; ecoleOrigine: string; classe: string; date: string; statut: 'demande' | 'dossier-recu' }>;
  inscriptionsParJour: Array<{ jour: string; nombre: number }>;
}

export type ModePaiement = 'especes' | 'mtn-momo' | 'moov-money' | 'celtiis-cash' | 'cheque';

export interface AccueilCaissier {
  caisse: { ouverte: boolean; ouverteA?: string; fondInitial: number };
  totalDuJour: number;
  parMode: Array<{ mode: ModePaiement; montant: number; nombre: number }>;
  encaissements: Array<{ heure: string; recu: string; eleve: string; classe: string; montant: number; mode: ModePaiement }>;
}

export interface AccueilComptable {
  depensesMois: number;
  depensesParCategorie: Array<{ categorie: string; montant: number }>;
  depensesParMois: Array<{ mois: string; montant: number }>;
  paie: { mois: string; statut: 'preparee' | 'validee' | 'payee' | 'a-preparer'; masse: number; bulletins: number };
  rapprochement: { aConfirmer: number; inconnues: number; dernierReleve: string };
  impayesTotal: number;
  feuillesHeuresAValider: number;
}

export interface AccueilEnseignant {
  seancesDuJour: Array<{ seanceId: string; debut: string; fin: string; classe: string; matiere: string; salle: string; appelFait: boolean; annulee?: boolean }>;
  notesASaisir: Array<{ classe: string; evaluation: string; dateLimite: string; saisies: number; total: number }>;
  cahierDeTextes: Array<{ seanceId: string; classe: string; date: string; matiere: string }>;
  heuresMois: number;
}

export interface AccueilSurveillant {
  absentsDuJour: Array<{ absenceId: string; eleve: string; classe: string; depuis: string; parentPrevenu: boolean }>;
  justificatifsATraiter: Array<{ absenceId: string; eleve: string; classe: string; date: string; motif: string }>;
  incidents: Array<{ date: string; eleve: string; classe: string; nature: string; gravite: 'mineur' | 'moyen' | 'grave' }>;
  absencesParJour: Array<{ jour: string; absences: number }>;
}

export interface EnfantResume {
  /** Absent pour un enfant transféré (historique en lecture seule). */
  eleveId?: string;
  nom: string;
  classe: string;
  ecole: string;
  moyenne: number | null;
  absencesMois: number;
  soldeAPayer: number;
  prochaineEcheance?: string;
  lectureSeule: boolean;
}

export interface AccueilParent {
  enfants: EnfantResume[];
  dernieresNotes: Array<{ enfant: string; matiere: string; note: number; sur: number; date: string }>;
}

export interface AccueilEleve {
  prochainCours: { matiere: string; debut: string; salle: string; enseignant: string };
  devoirs: Array<{ matiere: string; intitule: string; pour: string }>;
  dernieresNotes: Array<{ matiere: string; note: number; sur: number; date: string }>;
  moyennesParMatiere: Array<{ matiere: string; moyenne: number }>;
  moyenneGenerale: number;
  rang: string;
}

export type StatutEcoleCliente = 'prospect' | 'essai' | 'active' | 'suspendue' | 'resiliee';

export interface VueAdminPlateforme {
  ecolesParStatut: Array<{ statut: StatutEcoleCliente; nombre: number }>;
  elevesFactures: number;
  factureMois: number;
  facturesEnRetard: { nombre: number; montant: number };
  ticketsOuverts: Array<{ id: string; numero: string; ecole: string; sujet: string; priorite: 'basse' | 'normale' | 'haute'; depuis: string }>;
  essaisFinissant: Array<{ ecoleId: string; ecole: string; ville: string; finLe: string }>;
  factureParMois: Array<{ mois: string; montant: number }>;
}

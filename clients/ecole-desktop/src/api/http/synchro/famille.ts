import { elevesDuJeton } from '../authentification';
import { ErreurApi } from '../erreurs';
import { passerelle } from '../passerelle';
import { administratif, type DemandeDocument, type DocumentDelivre, type TypeDocument } from '../../../demo/administratif';
import { evaluation, LIBELLE_TYPE, type BulletinServeur, type Evaluation, type TypeEval } from '../../../demo/evaluation';
import { finance, type Tranche } from '../../../demo/finance';
import { definirEnfants, scolarite, type Eleve, type Transfert } from '../../../demo/scolarite';
import { definirDevoirs, JOURS, vieScolaire, type Cours } from '../../../demo/vieScolaire';
import { chargerPlans, periodeCourante } from './evaluation';
import { STATUTS_ECHEANCE, versRecu, type RecuApi } from './finance';
import { matiereDe } from './rh';
import { versAnnee, versClasse, versTuteurs, type AnneeApi, type ClasseApi, type FicheApi } from './scolarite';
import { enregistrerAbsences, type AbsenceApi } from './vieScolaire';

interface NoteApi {
  evaluationId: string;
  matiere: string;
  type: 'Interrogation' | 'Devoir' | 'Composition';
  date: string;
  valeur: number | null;
  bareme: number;
}

interface BulletinApi {
  classeId: string;
  statut: string;
  moyenneGenerale: number | null;
  rang: number | null;
  effectif: number | null;
  appreciation: string | null;
}

interface EmploiApi {
  classeId: string;
  creneaux: Array<{ jour: string; debut: string; fin: string; matiere: string; salle: string | null }>;
}

const TYPES: Record<NoteApi['type'], TypeEval> = { Interrogation: 'interrogation', Devoir: 'devoir', Composition: 'composition' };
const hm = (t: string) => t.slice(0, 5);
const minutes = (t: string) => Number(t.slice(0, 2)) * 60 + Number(t.slice(3, 5));

/** Lecture tolérante : 404 (rien de publié pour l'instant) donne null. */
async function siPublie<T>(chemin: string): Promise<T | null> {
  try {
    return await passerelle.get<T>(chemin);
  } catch (e) {
    if (e instanceof ErreurApi && e.statut === 404) return null;
    throw e;
  }
}

/** Années, classes de l'année ouverte et fiches des élèves du jeton. */
async function chargerEnfants(ids: string[]) {
  const annees = (await passerelle.get<AnneeApi[]>('/api/scolarite/v1/annees-scolaires')).map(versAnnee);
  const ouverte = annees.find((a) => a.statut === 'ouverte');
  const classes = ouverte ? (await passerelle.get<ClasseApi[]>(`/api/scolarite/v1/classes?anneeScolaireId=${ouverte.id}`)).map(versClasse) : [];
  const fiches = await Promise.all(ids.map((id) => passerelle.get<FicheApi>(`/api/scolarite/v1/eleves/${id}`)));
  const eleves: Eleve[] = fiches.map((f) => ({
    id: f.id,
    matricule: f.matricule,
    identifiant: f.identifiantPlateforme,
    nom: f.nom,
    prenoms: f.prenoms,
    sexe: f.sexe === 'Feminin' ? 'F' : 'M',
    naissance: f.dateNaissance,
    lieu: f.lieuNaissance ?? '',
    classeId: classes.find((c) => c.nom === f.classe)?.id ?? null,
    tuteurs: versTuteurs(f),
    photoVersion: f.photo ?? undefined,
    pieces: [],
    parcours: [],
  }));
  definirEnfants(ids);
  scolarite.modifier((s) => ({ ...s, annees, classes, eleves }));
}

/** Notes publiées de la période : une évaluation par note, partagée entre frères et sœurs d'une même classe. */
async function chargerNotes(eleves: Eleve[], periode: string) {
  const parEvaluation = new Map<string, Evaluation>();
  for (const e of eleves) {
    if (!e.classeId) continue;
    for (const n of await passerelle.get<NoteApi[]>(`/api/evaluation/v1/eleves/${e.id}/notes?periodeId=${periode}`)) {
      const ev = parEvaluation.get(n.evaluationId) ?? {
        id: n.evaluationId,
        classeId: e.classeId,
        matiere: matiereDe(n.matiere),
        type: TYPES[n.type],
        intitule: `${LIBELLE_TYPE[TYPES[n.type]]} du ${n.date.slice(8, 10)}/${n.date.slice(5, 7)}`,
        date: n.date,
        bareme: n.bareme,
        statut: 'publiee',
        enseignantId: '',
        notes: {},
      };
      ev.notes[e.id] = n.valeur ?? 'abs';
      parEvaluation.set(n.evaluationId, ev);
    }
  }
  evaluation.modifier((s) => ({ ...s, evaluations: [...parEvaluation.values()] }));
}

/** Bulletins publiés de la période : moyenne et rang viennent du serveur. */
async function chargerBulletins(eleves: Eleve[], periode: string) {
  const bulletins: Record<string, 'publie'> = {};
  const serveur: Record<string, BulletinServeur> = {};
  for (const e of eleves) {
    const b = await siPublie<BulletinApi>(`/api/evaluation/v1/eleves/${e.id}/bulletins/${periode}`);
    if (b?.statut !== 'Publie') continue;
    bulletins[b.classeId] = 'publie';
    serveur[e.id] = { moyenne: b.moyenneGenerale, rang: b.rang, effectif: b.effectif, appreciation: b.appreciation };
  }
  evaluation.modifier((s) => ({ ...s, bulletins, bulletinsServeur: serveur }));
}

async function chargerEmplois(eleves: Eleve[]) {
  const classes = [...new Set(eleves.map((e) => e.classeId).filter((c): c is string => !!c))];
  const emplois = await Promise.all(classes.map((c) => siPublie<EmploiApi>(`/api/vie-scolaire/v1/emploi-du-temps?classeId=${c}`)));
  const cours: Cours[] = emplois.flatMap((edt) =>
    (edt?.creneaux ?? []).map((c) => {
      const jour = JOURS.indexOf(c.jour);
      return {
        id: `${edt!.classeId}|${jour}|${hm(c.debut)}`,
        classeId: edt!.classeId,
        jour,
        debut: hm(c.debut),
        duree: Math.max(1, Math.round((minutes(c.fin) - minutes(c.debut)) / 60)),
        matiere: matiereDe(c.matiere),
        enseignantId: null,
        salle: c.salle ?? '',
      };
    }),
  );
  vieScolaire.modifier((s) => ({ ...s, cours, publie: Object.fromEntries(classes.map((c) => [c, true])) }));
}

async function chargerAbsences(eleves: Eleve[]) {
  const listes = await Promise.all(eleves.map((e) => passerelle.get<AbsenceApi[]>(`/api/vie-scolaire/v1/eleves/${e.id}/absences`)));
  enregistrerAbsences(listes.flat());
}

async function chargerDevoirs(eleves: Eleve[]) {
  // 404 : élève pas encore connu de la vie scolaire (sans classe), donc sans devoirs.
  const listes = await Promise.all(eleves.map((e) => siPublie<Array<{ matiere: string; consigne: string; remise: string }>>(`/api/vie-scolaire/v1/devoirs?eleveId=${e.id}`)));
  definirDevoirs(listes.flatMap((l) => l ?? []).map((d) => ({ matiere: matiereDe(d.matiere), intitule: d.consigne, pour: d.remise })));
}

/** Solde du parent (ObtenirSoldeEleveQuery : parent seulement). */
async function chargerSoldes(eleves: Eleve[]) {
  const soldes = await Promise.all(eleves.map((e) => passerelle.get<{ echeances: Array<{ echeancierId: string; libelle: string; montant: number; paye: number; dateLimite: string; statut: string }> }>(`/api/finance/v1/eleves/${e.id}/solde`)));
  const echeancesApi: Record<string, Tranche[]> = {};
  const echeanciers: Record<string, string> = {};
  eleves.forEach((e, i) => {
    echeancesApi[e.id] = soldes[i].echeances.map((t) => ({ libelle: t.libelle, echeance: t.dateLimite, montant: t.montant, paye: t.paye, statut: STATUTS_ECHEANCE[t.statut] ?? 'a-venir' }));
    if (soldes[i].echeances[0]) echeanciers[e.id] = soldes[i].echeances[0].echeancierId;
  });
  finance.modifier((f) => ({ ...f, echeancesApi, echeanciers }));
}

interface DocumentsApi {
  demandes: Array<{ id: string; type: string; demandeeLe: string; statut: 'EnAttente' | 'Delivree' | 'Refusee'; motifRefus: string | null }>;
  documents: Array<{ id: string; numero: string; type: string; delivreLe: string; statut: 'Delivre' | 'Annule'; motifAnnulation: string | null }>;
}

interface TransfertApi {
  id: string;
  eleveId: string;
  ecoleAccueilId: string;
  statut: 'Demande' | 'Consenti' | 'Accepte' | 'Differe' | 'Libere' | 'DossierTransfere' | 'Transfere' | 'Accueilli' | 'Annule';
  demandeeLe: string;
  motifReport: string | null;
  motifAnnulation: string | null;
}

const TYPES_DOCUMENT: Record<string, TypeDocument> = {
  CertificatScolarite: 'Certificat de scolarité',
  AttestationFrequentation: 'Attestation de fréquentation',
  CertificatRadiation: 'Certificat de radiation',
};
/** Types que le serveur délivre sur demande d'un parent. */
export const TYPES_DOCUMENT_API: Partial<Record<TypeDocument, string>> = { 'Certificat de scolarité': 'CertificatScolarite', 'Attestation de fréquentation': 'AttestationFrequentation' };
const ETAPES: Record<TransfertApi['statut'], number> = { Demande: 0, Consenti: 1, Accepte: 2, Differe: 2, Libere: 3, DossierTransfere: 4, Transfere: 5, Accueilli: 6, Annule: 0 };
const OPERATEURS_API: Record<string, string> = { 'mtn-momo': 'Mtn', 'moov-money': 'Moov', 'celtiis-cash': 'Celtiis' };

async function chargerRecus(eleves: Eleve[]) {
  const listes = await Promise.all(eleves.map((e) => passerelle.get<RecuApi[]>(`/api/finance/v1/eleves/${e.id}/recus`)));
  finance.modifier((f) => ({ ...f, recus: listes.flat().map(versRecu).sort((a, b) => `${b.date}${b.heure}`.localeCompare(`${a.date}${a.heure}`)) }));
}

async function chargerDocuments(eleves: Eleve[]) {
  const dossiers = await Promise.all(eleves.map((e) => passerelle.get<DocumentsApi>(`/api/administratif/v1/eleves/${e.id}/documents`)));
  const demandes: DemandeDocument[] = [];
  const registre: DocumentDelivre[] = [];
  eleves.forEach((e, i) => {
    for (const d of dossiers[i].demandes)
      demandes.push({
        id: d.id,
        eleveId: e.id,
        type: TYPES_DOCUMENT[d.type] ?? 'Certificat de scolarité',
        demandeur: 'Parent',
        motif: '',
        date: d.demandeeLe.slice(0, 10),
        statut: d.statut === 'Delivree' ? 'delivree' : d.statut === 'Refusee' ? 'refusee' : 'demandee',
        ...(d.motifRefus ? { motifRefus: d.motifRefus } : {}),
      });
    for (const d of dossiers[i].documents)
      registre.push({
        id: d.id,
        numero: d.numero,
        type: TYPES_DOCUMENT[d.type] ?? 'Certificat de scolarité',
        eleveId: e.id,
        date: d.delivreLe.slice(0, 10),
        statut: d.statut === 'Annule' ? 'annule' : 'valide',
        ...(d.motifAnnulation ? { motifAnnulation: d.motifAnnulation } : {}),
      });
  });
  administratif.modifier((a) => ({ ...a, demandes, registre }));
}

/** Écoles de la plateforme où demander un transfert (annuaire de Scolarité). */
export interface EcoleAccueil {
  id: string;
  nom: string;
  memeGroupe: boolean;
}

let annuaire: EcoleAccueil[] = [];
export const ecolesAccueil = () => annuaire;

/** Départs par transfert, avec le nom de l'école d'accueil. */
async function chargerTransferts(eleves: Eleve[]) {
  annuaire = await passerelle.get<EcoleAccueil[]>('/api/scolarite/v1/transferts/ecoles');
  const listes = await Promise.all(eleves.map((e) => passerelle.get<TransfertApi[]>(`/api/scolarite/v1/transferts?eleveId=${e.id}`)));
  const transferts: Transfert[] = listes.flat().map((t) => {
    const e = eleves.find((x) => x.id === t.eleveId);
    return {
      id: t.id,
      eleveId: t.eleveId,
      eleveNom: e ? `${e.prenoms} ${e.nom}` : '',
      sens: 'sortant',
      ecoleAutre: annuaire.find((x) => x.id === t.ecoleAccueilId)?.nom ?? 'École d’accueil',
      classeSouhaitee: '',
      date: t.demandeeLe.slice(0, 10),
      etape: ETAPES[t.statut],
      ...(t.statut === 'Differe' ? { differe: t.motifReport ?? 'Différé' } : {}),
      ...(t.statut === 'Annule' ? { annule: t.motifAnnulation ?? 'Annulé' } : {}),
      memeGroupe: annuaire.find((x) => x.id === t.ecoleAccueilId)?.memeGroupe ?? false,
    };
  });
  scolarite.modifier((s) => ({ ...s, transferts }));
}

/** Parent ou élève : tout part des élèves du jeton. Les plans d'évaluation donnent les coefficients des moyennes. */
export async function chargerFamille(role: string) {
  const ids = elevesDuJeton();
  await chargerEnfants(ids);
  const eleves = scolarite.lire().eleves;
  if (eleves.length === 0) return;
  const periode = periodeCourante();
  await Promise.all([
    chargerPlans(),
    chargerNotes(eleves, periode),
    chargerBulletins(eleves, periode),
    chargerEmplois(eleves),
    chargerAbsences(eleves),
    chargerDevoirs(eleves),
    ...(role === 'parent' ? [chargerSoldes(eleves), chargerRecus(eleves), chargerDocuments(eleves), chargerTransferts(eleves)] : []),
  ]);
}

/** Écritures de la famille ; les données touchées sont relues. */
export const familleHttp = {
  /** Un justificatif par séance manquée de la demi-journée. */
  async justifierAbsence(id: string, motif: string) {
    for (const absence of vieScolaire.lire().absenceIds[id] ?? [id]) {
      const corps = new FormData();
      corps.append('motif', motif);
      await passerelle.formulaire(`/api/vie-scolaire/v1/absences/${absence}/justificatifs`, corps);
    }
    await chargerAbsences(scolarite.lire().eleves);
  },

  /** Mobile Money : la confirmation arrive par l'opérateur (simulateur local : 3 s) ; on suit le paiement jusqu'à l'issue. */
  async payer(eleveId: string, montant: number, operateur: string, numero: string): Promise<{ reussi: boolean; recu: string | null }> {
    const echeancier = finance.lire().echeanciers[eleveId];
    if (!echeancier) throw new ErreurApi(409, 'Aucun échéancier pour cet élève.');
    const id = await passerelle.post<string>('/api/finance/v1/paiements/mobile-money', { echeancierId: echeancier, montant, operateur: OPERATEURS_API[operateur] ?? 'Mtn', numeroPayeur: numero });
    for (let essai = 0; essai < 60; essai++) {
      await new Promise((r) => setTimeout(r, 1500));
      const p = await passerelle.get<{ statut: string; numeroRecu: string | null }>(`/api/finance/v1/paiements/${id}`);
      if (p.statut === 'Initie') continue;
      const eleves = scolarite.lire().eleves;
      await Promise.all([chargerSoldes(eleves), chargerRecus(eleves)]);
      return { reussi: p.statut === 'Confirme', recu: p.numeroRecu };
    }
    return { reussi: false, recu: null };
  },

  async demanderDocument(eleveId: string, type: TypeDocument) {
    const api = TYPES_DOCUMENT_API[type];
    if (!api) throw new ErreurApi(422, 'Ce document se demande au secrétariat.');
    await passerelle.post('/api/administratif/v1/demandes-documents', { eleveId, type: api });
    await chargerDocuments(scolarite.lire().eleves);
  },

  /** Ouvre le PDF délivré dans une fenêtre du système. */
  async ouvrirDocument(id: string) {
    const pdf = await passerelle.fichier(`/api/administratif/v1/documents/${id}`);
    window.open(URL.createObjectURL(pdf), '_blank');
  },

  /** La demande n'emporte pas le consentement : le parent le donne ensuite avec un code SMS. */
  async demanderTransfert(eleveId: string, ecoleAccueilId: string) {
    await passerelle.post('/api/scolarite/v1/transferts', { eleveId, ecoleAccueilId });
    await chargerTransferts(scolarite.lire().eleves);
  },

  /** Refus avant consentement, ou annulation tant que l'élève n'est pas libéré. */
  async annulerTransfert(id: string, motif: string) {
    await passerelle.post(`/api/scolarite/v1/transferts/${id}/annulation`, { motif });
    await chargerTransferts(scolarite.lire().eleves);
  },

  /** Code envoyé au téléphone du compte (simulateur local : journaux de Communication). */
  demanderCodeConfirmation: () => passerelle.post('/api/identite/v1/auth/otp/moi'),

  async consentirTransfert(id: string, code: string) {
    await passerelle.post(`/api/scolarite/v1/transferts/${id}/consentement`, { code });
    await chargerTransferts(scolarite.lire().eleves);
  },
};

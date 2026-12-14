import { passerelle } from '../passerelle';
import { administratif, type DemandeDocument, type DocumentDelivre, type EtatCarteModifiee, type SessionExamen, type TypeDocument } from '../../../demo/administratif';
import { scolarite } from '../../../demo/scolarite';
import { NIVEAUX_API } from './scolarite';

const BASE = '/api/administratif/v1';

interface RegistreApi {
  demandes: Array<{ id: string; eleveId: string; type: string; demandeeLe: string; statut: 'EnAttente' | 'Delivree' | 'Refusee'; motifRefus: string | null; documentId: string | null; parLaFamille: boolean }>;
  documents: Array<{ id: string; eleveId: string; numero: string; type: string; delivreLe: string; statut: string; motifAnnulation: string | null }>;
}

interface SessionApi {
  id: string;
  type: 'Cep' | 'Bepc' | 'Bac';
  annee: number;
  dateLimite: string;
  listeClose: boolean;
}

interface CandidatApi {
  candidatureId: string;
  eleveId: string;
  serie: string | null;
  statut: string;
  admis: boolean | null;
  mention: string | null;
}

export const TYPE_DOCUMENT_DE: Record<string, TypeDocument> = {
  CertificatScolarite: 'Certificat de scolarité',
  AttestationFrequentation: 'Attestation de fréquentation',
  AttestationReussite: 'Relevé de notes',
  CertificatRadiation: 'Certificat de radiation',
  DossierTransfert: 'Certificat de radiation',
};
const TYPE_API: Partial<Record<TypeDocument, string>> = {
  'Certificat de scolarité': 'CertificatScolarite',
  'Attestation de fréquentation': 'AttestationFrequentation',
  'Certificat de radiation': 'CertificatRadiation',
};
const TYPE_EXAMEN: Record<SessionApi['type'], SessionExamen['type']> = { Cep: 'CEP', Bepc: 'BEPC', Bac: 'BAC' };
const TYPE_EXAMEN_API: Record<SessionExamen['type'], SessionApi['type']> = { CEP: 'Cep', BEPC: 'Bepc', BAC: 'Bac' };
const MENTIONS: Record<string, string> = { Passable: 'Passable', AssezBien: 'Assez bien', Bien: 'Bien', TresBien: 'Très bien' };

/** Identifiant serveur d'un candidat, pour le retirer. */
const candidatures = new Map<string, string>();

const anneeOuverte = () => scolarite.lire().annees.find((a) => a.statut === 'ouverte')?.id;

async function chargerRegistre() {
  const r = await passerelle.get<RegistreApi>(`${BASE}/documents`);
  const numeros = new Map(r.documents.map((d) => [d.id, d.numero]));
  const demandes: DemandeDocument[] = r.demandes.map((d) => ({
    id: d.id,
    eleveId: d.eleveId,
    type: TYPE_DOCUMENT_DE[d.type] ?? 'Certificat de scolarité',
    demandeur: d.parLaFamille ? 'Parent' : 'Secrétariat',
    motif: '',
    date: d.demandeeLe.slice(0, 10),
    statut: d.statut === 'EnAttente' ? 'demandee' : d.statut === 'Delivree' ? 'delivree' : 'refusee',
    numero: d.documentId ? numeros.get(d.documentId) : undefined,
    motifRefus: d.motifRefus ?? undefined,
  }));
  const registre: DocumentDelivre[] = r.documents.map((d) => ({
    id: d.id,
    numero: d.numero,
    type: TYPE_DOCUMENT_DE[d.type] ?? 'Certificat de scolarité',
    eleveId: d.eleveId,
    date: d.delivreLe.slice(0, 10),
    statut: d.statut === 'Annule' ? 'annule' : 'valide',
    motifAnnulation: d.motifAnnulation ?? undefined,
  }));
  administratif.modifier((s) => ({ ...s, demandes, registre }));
}

async function chargerCartes() {
  const annee = anneeOuverte();
  if (!annee) return;
  const cartes = await passerelle.get<Array<{ eleveId: string; edition: number; statut: 'Active' | 'Revoquee' }>>(`${BASE}/cartes?anneeScolaireId=${annee}`);
  const eleves = scolarite.lire().eleves;
  const parEleve: Record<string, EtatCarteModifiee> = Object.fromEntries(
    cartes.map((c) => [c.eleveId, { version: c.edition, statut: c.statut === 'Revoquee' ? 'revoquee' : 'active', historique: [] }]),
  );
  const classes = new Set(cartes.map((c) => eleves.find((e) => e.id === c.eleveId)?.classeId).filter((c): c is string => !!c));
  administratif.modifier((s) => ({ ...s, cartes: parEleve, cartesEmises: Object.fromEntries([...classes].map((c) => [c, true])) }));
}

async function chargerSessions() {
  const sessions = await passerelle.get<SessionApi[]>(`${BASE}/sessions-examen`);
  const lues: SessionExamen[] = await Promise.all(
    sessions.map(async (s) => {
      const candidats = await passerelle.get<CandidatApi[]>(`${BASE}/sessions-examen/${s.id}/candidats`);
      candidats.forEach((c) => candidatures.set(`${s.id}:${c.eleveId}`, c.candidatureId));
      const resultats = candidats.some((c) => c.admis !== null);
      return {
        id: s.id,
        type: TYPE_EXAMEN[s.type],
        annee: String(s.annee),
        dateLimite: s.dateLimite,
        statut: resultats ? 'resultats' : s.listeClose ? 'liste-close' : 'ouverte',
        candidats: candidats
          .filter((c) => c.statut !== 'Retiree')
          .map((c) => ({
            eleveId: c.eleveId,
            serie: c.serie ?? undefined,
            statut: c.statut === 'Deposee' ? 'deposee' : 'inscrite',
            resultat: c.admis === null ? undefined : c.admis ? 'admis' : 'ajourne',
            mention: c.mention ? (MENTIONS[c.mention] ?? c.mention) : undefined,
          })),
      } satisfies SessionExamen;
    }),
  );
  administratif.modifier((s) => ({ ...s, sessions: lues }));
}

/** Registre, cartes et examens de l'école (secrétariat, direction). */
export async function chargerAdministratif() {
  await Promise.all([chargerRegistre(), chargerCartes(), chargerSessions()]);
}

export const administratifHttp = {
  async demander(eleveId: string, type: TypeDocument) {
    const api = TYPE_API[type];
    if (!api) throw new Error(`« ${type} » ne se délivre pas encore par le serveur.`);
    await passerelle.post(`${BASE}/demandes-documents`, { eleveId, type: api });
    await chargerRegistre();
  },

  /** Renvoie le numéro du document délivré. */
  async delivrer(demandeId: string): Promise<string> {
    const numero = await passerelle.post<string>(`${BASE}/demandes-documents/${demandeId}/delivrance`);
    await chargerRegistre();
    return numero;
  },

  async refuser(demandeId: string, motif: string) {
    await passerelle.post(`${BASE}/demandes-documents/${demandeId}/refus`, { motif });
    await chargerRegistre();
  },

  async annuler(numero: string, motif: string) {
    const document = administratif.lire().registre.find((d) => d.numero === numero);
    if (!document?.id) throw new Error('Document introuvable.');
    await passerelle.post(`${BASE}/documents/${document.id}/annulation`, { motif });
    await chargerRegistre();
  },

  /** Une carte par élève AYANT une photo ; renvoie le nombre d'élèves sans photo (pas de carte). */
  async emettreCartes(classeIds: string[]): Promise<number> {
    const annee = anneeOuverte();
    if (!annee) throw new Error('Aucune année scolaire ouverte.');
    const eleves = scolarite.lire().eleves.filter((e) => e.classeId && classeIds.includes(e.classeId));
    let sansPhoto = 0;
    for (const e of eleves) {
      if (!e.photoVersion) {
        sansPhoto++;
        continue;
      }
      await passerelle.post(`${BASE}/eleves/${e.id}/cartes`, { anneeScolaireId: annee, photo: e.photoVersion });
    }
    await chargerCartes();
    return sansPhoto;
  },

  async reimprimer(eleveId: string) {
    const annee = anneeOuverte();
    const e = scolarite.lire().eleves.find((x) => x.id === eleveId);
    if (!annee || !e?.photoVersion) throw new Error('L’élève n’a pas de photo : ajoutez-la depuis sa fiche.');
    await passerelle.post(`${BASE}/eleves/${eleveId}/cartes`, { anneeScolaireId: annee, photo: e.photoVersion });
    await chargerCartes();
  },

  async revoquer(eleveId: string) {
    await passerelle.post(`${BASE}/eleves/${eleveId}/cartes/revocation`, { anneeScolaireId: anneeOuverte() });
    await chargerCartes();
  },

  async ouvrirSession(type: SessionExamen['type'], dateLimite: string) {
    await passerelle.post(`${BASE}/sessions-examen`, { type: TYPE_EXAMEN_API[type], annee: Number(dateLimite.slice(0, 4)), dateLimiteInscription: dateLimite });
    await chargerSessions();
  },

  async ajouterCandidat(sessionId: string, eleveId: string, serie?: string) {
    const sco = scolarite.lire();
    const niveau = sco.classes.find((c) => c.id === sco.eleves.find((e) => e.id === eleveId)?.classeId)?.niveau;
    await passerelle.post(`${BASE}/sessions-examen/${sessionId}/candidatures`, { eleveId, niveau: niveau ? NIVEAUX_API[niveau] : '', serie: serie ?? null });
    await chargerSessions();
  },

  async retirerCandidat(sessionId: string, eleveId: string) {
    const id = candidatures.get(`${sessionId}:${eleveId}`);
    if (!id) throw new Error('Candidature introuvable.');
    await passerelle.delete(`${BASE}/candidatures/${id}`);
    await chargerSessions();
  },

  async clore(sessionId: string) {
    await passerelle.post(`${BASE}/sessions-examen/${sessionId}/cloture`);
    await chargerSessions();
  },

  /** Moyennes sur 20 ; le serveur en déduit admis et mention. */
  async publierResultats(sessionId: string, moyennes: Record<string, number>) {
    await passerelle.put(`${BASE}/sessions-examen/${sessionId}/resultats`, { resultats: Object.entries(moyennes).map(([eleveId, moyenne]) => ({ eleveId, moyenne })) });
    await chargerSessions();
  },
};

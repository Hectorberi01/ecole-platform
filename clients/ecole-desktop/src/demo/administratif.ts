import { AUJOURDHUI } from '../domain/format';
import { scolarite } from './scolarite';
import { creerStore, nouvelId } from './store';

export const TYPES_DOCUMENT = ['Certificat de scolarité', 'Attestation de fréquentation', 'Certificat de radiation', 'Duplicata de carte', 'Relevé de notes'] as const;
export type TypeDocument = (typeof TYPES_DOCUMENT)[number];

export interface DemandeDocument {
  id: string;
  eleveId: string;
  type: TypeDocument;
  demandeur: 'Parent' | 'Élève' | 'Secrétariat';
  motif: string;
  date: string;
  statut: 'demandee' | 'delivree' | 'refusee';
  numero?: string;
}

export interface DocumentDelivre {
  numero: string;
  type: TypeDocument;
  eleveId: string;
  date: string;
  statut: 'valide' | 'annule';
  motifAnnulation?: string;
}

export interface SessionExamen {
  id: string;
  type: 'CEP' | 'BEPC' | 'BAC';
  annee: string;
  dateLimite: string;
  statut: 'ouverte' | 'liste-close' | 'resultats';
  candidats: Array<{ eleveId: string; serie?: string; statut: 'deposee' | 'inscrite'; resultat?: 'admis' | 'ajourne'; mention?: string }>;
}

const sco = scolarite.lire();
const eleveDe = (classeId: string, n: number) => sco.eleves.filter((e) => e.classeId === classeId).slice(0, n);

let numDoc = 152;
const registre: DocumentDelivre[] = sco.eleves.slice(0, 14).map((e, i) => ({
  numero: `DOC-2026-${String(++numDoc).padStart(6, '0')}`,
  type: TYPES_DOCUMENT[i % 3],
  eleveId: e.id,
  date: `2026-1${i < 8 ? 1 : 0}-${String(3 + i).padStart(2, '0')}`,
  statut: i === 5 ? 'annule' : 'valide',
  motifAnnulation: i === 5 ? 'Erreur sur la date de naissance' : undefined,
}));

export const administratif = creerStore({
  demandes: [
    { id: 'dd1', eleveId: sco.eleves[40].id, type: 'Certificat de scolarité', demandeur: 'Parent', motif: 'Dossier de bourse', date: '2026-12-10', statut: 'demandee' },
    { id: 'dd2', eleveId: sco.eleves[77].id, type: 'Attestation de fréquentation', demandeur: 'Parent', motif: 'Employeur du parent', date: '2026-12-09', statut: 'demandee' },
    { id: 'dd3', eleveId: sco.eleves[150].id, type: 'Duplicata de carte', demandeur: 'Élève', motif: 'Carte perdue', date: '2026-12-09', statut: 'demandee' },
    { id: 'dd4', eleveId: sco.eleves[201].id, type: 'Certificat de scolarité', demandeur: 'Secrétariat', motif: 'Inscription au BEPC', date: '2026-12-05', statut: 'delivree', numero: registre[2].numero },
  ] as DemandeDocument[],
  registre,
  cartesEmises: Object.fromEntries(sco.classes.slice(0, 12).map((c) => [c.id, true])) as Record<string, boolean>,
  sessions: [
    {
      id: 'ex1',
      type: 'BEPC',
      annee: '2027',
      dateLimite: '2027-01-31',
      statut: 'ouverte',
      candidats: [...eleveDe('c15', 30), ...eleveDe('c16', 18)].map((e, i) => ({ eleveId: e.id, statut: i < 34 ? 'inscrite' : 'deposee' })),
    },
    {
      id: 'ex2',
      type: 'BAC',
      annee: '2027',
      dateLimite: '2027-02-15',
      statut: 'ouverte',
      candidats: [...eleveDe('c19', 20).map((e) => ({ e, serie: 'C' })), ...eleveDe('c20', 22).map((e) => ({ e, serie: 'D' }))].map(({ e, serie }, i) => ({ eleveId: e.id, serie, statut: i % 5 === 0 ? 'deposee' : 'inscrite' })),
    },
    {
      id: 'ex0',
      type: 'CEP',
      annee: '2026',
      dateLimite: '2026-02-28',
      statut: 'resultats',
      candidats: eleveDe('c8', 26).map((e, i) => ({ eleveId: e.id, statut: 'inscrite', resultat: i % 9 === 4 ? 'ajourne' : 'admis', mention: i % 4 === 0 ? 'Bien' : undefined })),
    },
  ] as SessionExamen[],
});

export const actionsAdministratif = {
  demander(d: Omit<DemandeDocument, 'id' | 'statut' | 'date'>) {
    administratif.modifier((s) => ({ ...s, demandes: [{ ...d, id: nouvelId('dd'), statut: 'demandee', date: AUJOURDHUI }, ...s.demandes] }));
  },
  delivrer(id: string) {
    const numero = `DOC-2026-${String(++numDoc).padStart(6, '0')}`;
    administratif.modifier((s) => {
      const d = s.demandes.find((x) => x.id === id)!;
      return {
        ...s,
        demandes: s.demandes.map((x) => (x.id === id ? { ...x, statut: 'delivree', numero } : x)),
        registre: [{ numero, type: d.type, eleveId: d.eleveId, date: AUJOURDHUI, statut: 'valide' }, ...s.registre],
      };
    });
    return numero;
  },
  annulerDocument(numero: string, motif: string) {
    administratif.modifier((s) => ({ ...s, registre: s.registre.map((d) => (d.numero === numero ? { ...d, statut: 'annule', motifAnnulation: motif } : d)) }));
  },
  emettreCartes(classeIds: string[]) {
    administratif.modifier((s) => ({ ...s, cartesEmises: { ...s.cartesEmises, ...Object.fromEntries(classeIds.map((c) => [c, true])) } }));
  },
  ouvrirSession(type: SessionExamen['type'], dateLimite: string) {
    administratif.modifier((s) => ({ ...s, sessions: [{ id: nouvelId('ex'), type, annee: dateLimite.slice(0, 4), dateLimite, statut: 'ouverte', candidats: [] }, ...s.sessions] }));
  },
  majCandidat(sessionId: string, eleveId: string, maj: Partial<SessionExamen['candidats'][number]> | null) {
    administratif.modifier((s) => ({
      ...s,
      sessions: s.sessions.map((x) =>
        x.id !== sessionId
          ? x
          : {
              ...x,
              candidats:
                maj === null
                  ? x.candidats.filter((c) => c.eleveId !== eleveId)
                  : x.candidats.some((c) => c.eleveId === eleveId)
                    ? x.candidats.map((c) => (c.eleveId === eleveId ? { ...c, ...maj } : c))
                    : [...x.candidats, { eleveId, statut: 'deposee', ...maj }],
            },
      ),
    }));
  },
  changerStatutSession(id: string, statut: SessionExamen['statut']) {
    administratif.modifier((s) => ({ ...s, sessions: s.sessions.map((x) => (x.id === id ? { ...x, statut } : x)) }));
  },
};

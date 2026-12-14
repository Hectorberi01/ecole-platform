import { passerelle } from '../passerelle';
import { scolarite, type Transfert } from '../../../demo/scolarite';

const BASE = '/api/scolarite/v1/transferts';

interface TransfertEcoleApi {
  id: string;
  arrivee: boolean;
  eleveId: string;
  nomEleve: string | null;
  ecoleOrigineId: string;
  ecoleAccueilId: string;
  statut: 'Demande' | 'Consenti' | 'Accepte' | 'Differe' | 'Libere' | 'DossierTransfere' | 'Transfere' | 'Accueilli' | 'Annule';
  demandeeLe: string;
  memeGroupe: boolean;
  eleveAccueilId: string | null;
  motifReport: string | null;
  motifAnnulation: string | null;
}

const ETAPES: Record<TransfertEcoleApi['statut'], number> = { Demande: 0, Consenti: 1, Accepte: 2, Differe: 2, Libere: 3, DossierTransfere: 4, Transfere: 5, Accueilli: 6, Annule: 0 };

/** Départs et arrivées de l'école (secrétariat, direction). */
export async function chargerTransfertsEcole() {
  const [liste, annuaire] = await Promise.all([
    passerelle.get<TransfertEcoleApi[]>(`${BASE}/ecole`),
    passerelle.get<Array<{ id: string; nom: string }>>(`${BASE}/ecoles`),
  ]);
  const nomEcole = (id: string) => annuaire.find((e) => e.id === id)?.nom ?? 'Autre école';
  const transferts: Transfert[] = liste.map((t) => ({
    id: t.id,
    // À l'arrivée, la fiche locale n'existe qu'une fois l'élève accueilli.
    eleveId: t.arrivee ? t.eleveAccueilId : t.eleveId,
    eleveNom: t.nomEleve ?? 'Élève (nom transmis avec le dossier)',
    sens: t.arrivee ? 'entrant' : 'sortant',
    ecoleAutre: nomEcole(t.arrivee ? t.ecoleOrigineId : t.ecoleAccueilId),
    classeSouhaitee: '',
    date: t.demandeeLe.slice(0, 10),
    etape: ETAPES[t.statut],
    ...(t.statut === 'Differe' ? { differe: t.motifReport ?? 'Différé' } : {}),
    ...(t.statut === 'Annule' ? { annule: t.motifAnnulation ?? 'Annulé' } : {}),
    memeGroupe: t.memeGroupe,
  }));
  scolarite.modifier((s) => ({ ...s, transferts }));
}

export const transfertsHttp = {
  async accepter(id: string, classeId: string) {
    await passerelle.post(`${BASE}/${id}/acceptation`, { classeId });
    await chargerTransfertsEcole();
  },
  async refuser(id: string, motif: string) {
    await passerelle.post(`${BASE}/${id}/refus`, { motif });
    await chargerTransfertsEcole();
  },
  async liberer(id: string) {
    await passerelle.post(`${BASE}/${id}/liberation`);
    await chargerTransfertsEcole();
  },
  async differer(id: string, motif: string) {
    await passerelle.post(`${BASE}/${id}/report`, { motif });
    await chargerTransfertsEcole();
  },
};

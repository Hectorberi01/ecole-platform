import { passerelle } from '../passerelle';
import type { MoyenMobile } from '../../../demo/paiements';

/** Réglage Mobile Money de l'école (Finance). */
export interface MoyenPaiementApi {
  operateur: 'Mtn' | 'Moov' | 'Celtiis';
  ouvertParents: boolean;
  ouvertCaisse: boolean;
  tauxFrais: number;
  fraisAuParent: boolean;
}

export const MOYEN_DE_OPERATEUR: Record<MoyenPaiementApi['operateur'], MoyenMobile> = { Mtn: 'mtn-momo', Moov: 'moov-money', Celtiis: 'celtiis-cash' };

/** Même calcul que le serveur : arrondi aux 5 FCFA supérieurs, zéro si l'école paie les frais. */
export const fraisDuParent = (m: MoyenPaiementApi | undefined, montant: number) =>
  m && m.fraisAuParent && m.tauxFrais > 0 ? Math.ceil((montant * m.tauxFrais) / 100 / 5) * 5 : 0;

export const moyensPaiementHttp = {
  lire: () => passerelle.get<MoyenPaiementApi[]>('/api/finance/v1/moyens-paiement'),
  regler: (moyens: MoyenPaiementApi[]) => passerelle.put('/api/finance/v1/moyens-paiement', { moyens }),
};

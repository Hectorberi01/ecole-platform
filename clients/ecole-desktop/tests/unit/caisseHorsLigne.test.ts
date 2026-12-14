import { beforeEach, describe, expect, it, vi } from 'vitest';
import type { Tranche } from '../../src/demo/finance';

const session = { utilisateur: 'u-caisse', ecole: 'ecole-1' };
const post = vi.fn();

vi.mock('../../src/api/http/authentification', () => ({
  auth: {
    identifiant: () => ({ id: session.utilisateur, nom: 'Prisca Agossou' }),
    session: () => ({ ecoleId: session.ecole }),
  },
}));
vi.mock('../../src/api/http/passerelle', () => ({ passerelle: { post: (...a: unknown[]) => post(...a) } }));

const { abandonner, enAttenteDuCaissier, fileCaisse, imputer, mettreEnAttente, rejouer } = await import('../../src/api/http/synchro/caisseHorsLigne');
const { finance } = await import('../../src/demo/finance');
const { ErreurApi } = await import('../../src/api/http/erreurs');
const { ErreurReseau } = await import('../../src/api/http/reseau');

const tranches: Tranche[] = [
  { libelle: 'Scolarité — tranche 2', echeance: '2027-01-15', montant: 50_000, paye: 0, statut: 'a-venir' },
  { libelle: 'Scolarité — tranche 1', echeance: '2026-10-15', montant: 50_000, paye: 20_000, statut: 'en-retard' },
];

const saisie = (cle: string, montant: number) => ({ cle, saisieLe: '2026-12-14T09:30:00Z', eleveId: 'e1', echeancierId: 'ech-1', montant, poste: 'P01' });

beforeEach(() => {
  post.mockReset();
  session.utilisateur = 'u-caisse';
  fileCaisse.modifier(() => ({ attente: [], remplaces: {}, enCours: false }));
  finance.modifier((f) => ({ ...f, recus: [], echeancesBase: { e1: tranches }, echeancesApi: { e1: tranches } }));
});

describe('caisse hors ligne', () => {
  it('impute de la plus ancienne échéance à la plus récente', () => {
    const { tranches: apres, imputations } = imputer(tranches, 40_000);
    expect(imputations).toEqual([
      { tranche: 'Scolarité — tranche 1', montant: 30_000 },
      { tranche: 'Scolarité — tranche 2', montant: 10_000 },
    ]);
    expect(apres[1].statut).toBe('payee');
    expect(apres[0].paye).toBe(10_000);
  });

  it('émet un reçu provisoire et baisse le solde sans attendre le serveur', () => {
    const numero = mettreEnAttente(saisie('c1', 30_000));
    const f = finance.lire();
    expect(numero).toMatch(/^PROV-P01-\d{6}$/);
    expect(f.recus[0]).toMatchObject({ numero, provisoire: true, montant: 30_000, caissier: 'Prisca Agossou' });
    expect(f.echeancesApi.e1.find((t) => t.statut === 'en-retard')).toBeUndefined();
    // Les données du serveur restent intactes, sous la file.
    expect(f.echeancesBase.e1[1].paye).toBe(20_000);
  });

  it('rejoue avec la clé d’origine et s’arrête à la première coupure', async () => {
    mettreEnAttente(saisie('c1', 10_000));
    mettreEnAttente(saisie('c2', 5_000));
    post.mockRejectedValueOnce(new ErreurReseau());
    const coupe = await rejouer();
    expect(coupe.horsLigne).toBe(true);
    expect(post).toHaveBeenCalledTimes(1);
    expect(enAttenteDuCaissier()).toHaveLength(2);

    post.mockResolvedValueOnce({ numeroRecu: 'REC-P01-2026-000101' }).mockResolvedValueOnce({ numeroRecu: 'REC-P01-2026-000102' });
    const bilan = await rejouer();
    expect(bilan.reussis.map((r) => r.definitif)).toEqual(['REC-P01-2026-000101', 'REC-P01-2026-000102']);
    expect(post.mock.calls[1][2]).toEqual({ cleIdempotence: 'c1' });
    expect(post.mock.calls[1][1]).toEqual({ saisieLe: '2026-12-14T09:30:00Z', echeancierId: 'ech-1', montant: 10_000 });
    expect(enAttenteDuCaissier()).toHaveLength(0);
    expect(Object.values(fileCaisse.lire().remplaces)).toHaveLength(2);
  });

  it('garde un encaissement refusé, avec le message du serveur, jusqu’à ce qu’on l’abandonne', async () => {
    mettreEnAttente(saisie('c1', 10_000));
    post.mockRejectedValueOnce(new ErreurApi(409, 'Aucune session de caisse ouverte.'));
    expect((await rejouer()).echecs).toBe(1);
    expect(enAttenteDuCaissier()[0].erreur).toBe('Aucune session de caisse ouverte.');

    abandonner('c1');
    expect(enAttenteDuCaissier()).toHaveLength(0);
    expect(finance.lire().recus.some((r) => r.provisoire)).toBe(false);
  });

  it('ne rejoue pas les encaissements d’un autre caissier', async () => {
    mettreEnAttente(saisie('c1', 10_000));
    session.utilisateur = 'u-autre';
    expect(enAttenteDuCaissier()).toHaveLength(0);
    await rejouer();
    expect(post).not.toHaveBeenCalled();
  });
});

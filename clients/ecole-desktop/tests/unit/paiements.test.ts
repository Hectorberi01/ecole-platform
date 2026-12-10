import { describe, expect, it } from 'vitest';
import { actionsPaiements, configDe, fraisParent, masquer, moyensDisponibles, paiements } from '../../src/demo/paiements';

const moyens = (ecoleId: string, canal: 'parent' | 'caisse') => moyensDisponibles(ecoleId, canal).map((x) => x.moyen);

describe('moyens de paiement', () => {
  it('seuls les moyens routés vers une configuration vérifiée et un opérateur actif sont proposés', () => {
    expect(moyens('e-calavi', 'parent')).toEqual(['mtn-momo', 'moov-money']);
    // Porto-Novo : Moov en erreur.
    expect(moyens('e-porto', 'parent')).toEqual(['mtn-momo']);
    // Cotonou : FedaPay ouvert aux parents seulement.
    expect(moyens('e-cotonou', 'caisse')).toEqual([]);
    // Saint-Michel : Celtiis Cash en maintenance chez l'opérateur.
    expect(moyens('ec4', 'parent')).toEqual(['mtn-momo']);
  });

  it('frais ajoutés au parent seulement si l’école le décide', () => {
    expect(fraisParent('e-calavi', 'mtn-momo', 50_000)).toBe(0);
    // Moov via la plateforme : 1 % opérateur + 0,5 % commission, arrondi aux 5 FCFA.
    expect(fraisParent('e-calavi', 'moov-money', 50_000)).toBe(750);
  });

  it('les secrets ne sont jamais conservés en clair', () => {
    expect(masquer('sk_live_abcdef1234')).toBe('•••• 1234');
    const c = actionsPaiements.enregistrerConfig(
      'e-calavi',
      'fedapay',
      { actif: true, compte: 'ecole', canaux: { parent: true, caisse: true }, fraisPayesPar: 'ecole' },
      { publicKey: 'pk_live_0000111122223333', secretKey: 'sk_live_tressecret42' },
      'Test',
    );
    expect(JSON.stringify(paiements.lire())).not.toContain('sk_live_tressecret42');
    expect(c.identifiants.secretKey).toBe('•••• et42');
    expect(c.statut).toBe('verifie');
  });

  it('opérateur en maintenance : à vérifier ; un nouveau test peut valider une config en erreur', () => {
    const c = actionsPaiements.enregistrerConfig(
      'e-calavi',
      'celtiis-cash',
      { actif: true, compte: 'plateforme', reversement: { moyen: 'mtn-momo', numero: '+229 01 97 00 10 01', frequence: 'quotidien' }, canaux: { parent: true, caisse: true }, fraisPayesPar: 'ecole' },
      {},
      'Test',
    );
    // Opérateur en maintenance : la configuration reste « à vérifier ».
    expect(c.statut).toBe('a-verifier');
    const v = actionsPaiements.testerEcole('e-porto', 'moov-money', 'Test');
    expect(v.ok).toBe(true);
    expect(configDe('e-porto', 'moov-money')!.statut).toBe('verifie');
  });

  it('désactiver un opérateur côté école retire ses moyens', () => {
    actionsPaiements.desactiverEcole('e-porto', 'mtn-momo', 'Test');
    expect(moyens('e-porto', 'parent')).toEqual(['moov-money']);
  });
});

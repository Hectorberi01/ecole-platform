import { describe, expect, it } from 'vitest';
import { actionsComptes, compteParTelephone, comptesStore, creerCompte } from '../../src/demo/comptes';
import { rolesAttribuables } from '../../src/ecrans/comptes';

describe('création de comptes', () => {
  it('le directeur ne donne ni le rôle Fondateur ni Directeur', () => {
    expect(rolesAttribuables('directeur', 'e-calavi')).not.toContain('fondateur');
    expect(rolesAttribuables('directeur', 'e-calavi')).not.toContain('directeur');
    expect(rolesAttribuables('fondateur', 'e-calavi')).toContain('directeur');
    expect(rolesAttribuables('secretaire', 'e-calavi')).toEqual([]);
    expect(rolesAttribuables('admin-plateforme', 'plateforme')).toEqual(['admin-plateforme']);
  });

  it('un nouveau téléphone crée un compte invité', () => {
    const avant = comptesStore.lire().comptes.length;
    const r = creerCompte({ nom: 'Test Un', telephone: '+229 01 61 00 00 01', poste: 'Enseignant', ecoleId: 'e-calavi', roles: ['enseignant'], envoi: 'sms', creePar: 'test' });
    expect(r.existant).toBe(false);
    expect(r.compte.statut).toBe('invite');
    expect(comptesStore.lire().comptes.length).toBe(avant + 1);
  });

  it('un téléphone connu ajoute les rôles au compte existant, sans doublon', () => {
    const avant = comptesStore.lire().comptes.length;
    const r = creerCompte({ nom: 'Autre nom', telephone: '01 97 12 34 56', poste: 'Parent', ecoleId: 'e-cotonou', roles: ['parent'], eleves: ['e1'], envoi: 'sms', creePar: 'test' });
    expect(r.existant).toBe(true);
    expect(comptesStore.lire().comptes.length).toBe(avant);
    expect(compteParTelephone('+229 01 97 12 34 56')!.rattachements.map((x) => x.ecoleId)).toEqual(['e-calavi', 'e-cotonou']);
  });

  it('le mot de passe provisoire doit être changé à la première connexion', () => {
    const r = creerCompte({ nom: 'Test Deux', telephone: '+229 01 61 00 00 02', email: 'deux@test.bj', poste: 'Comptable', ecoleId: 'e-calavi', roles: ['comptable'], envoi: 'provisoire', creePar: 'test' });
    expect(r.motDePasse).toMatch(/^[A-Z]{2}-\d{4}$/);
    expect(r.compte.provisoire).toBe(true);
    actionsComptes.changerMotDePasse(r.compte.id, 'NouveauMdp1');
    const apres = comptesStore.lire().comptes.find((c) => c.id === r.compte.id)!;
    expect(apres.provisoire).toBe(false);
    expect(apres.motDePasse).toBe('NouveauMdp1');
  });

  it('retirer le dernier rôle d’une école retire le rattachement', () => {
    const c = compteParTelephone('+229 01 97 00 10 05')!;
    actionsComptes.retirerRole(c.id, 'e-calavi', 'caissier');
    expect(comptesStore.lire().comptes.find((x) => x.id === c.id)!.rattachements).toEqual([]);
  });
});

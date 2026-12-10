import { describe, expect, it } from 'vitest';
import { autorise } from '../../src/ecrans/acces';

describe('accès par rôle', () => {
  it('ouvre les écrans du menu du rôle', () => {
    expect(autorise('caissier', '/caisse')).toBe(true);
    expect(autorise('caissier', '/caisse/recu/REC-1')).toBe(true);
    expect(autorise('censeur', '/conseils/c15')).toBe(true);
  });
  it('refuse les écrans hors menu', () => {
    expect(autorise('caissier', '/classes')).toBe(false);
    expect(autorise('enseignant', '/paie')).toBe(false);
    expect(autorise('parent', '/eleves/e1')).toBe(false);
  });
  it('ouvre toujours le tableau de bord et le compte', () => {
    expect(autorise('eleve', '/')).toBe(true);
    expect(autorise('surveillant', '/compte')).toBe(true);
    expect(autorise('admin-plateforme', '/verifier')).toBe(true);
  });
});

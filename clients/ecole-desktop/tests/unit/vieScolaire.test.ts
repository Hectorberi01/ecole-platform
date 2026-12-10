import { describe, expect, it } from 'vitest';
import { actionsVieScolaire, conflits, vieScolaire } from '../../src/demo/vieScolaire';

describe('emploi du temps', () => {
  it('détecte le conflit d’enseignant planté en 4e B', () => {
    expect(conflits().has('co-conflit')).toBe(true);
  });

  it('déplacer le cours sur un créneau libre lève le conflit', () => {
    const occupe = (jour: number, debut: string) =>
      vieScolaire.lire().cours.some((c) => c.jour === jour && c.debut === debut && (c.classeId === 'c14' || c.enseignantId === vieScolaire.lire().cours.find((x) => x.id === 'co-conflit')!.enseignantId));
    const libre = [0, 1, 2, 3, 4].flatMap((j) => ['15:00', '16:00', '17:00'].map((h) => [j, h] as const)).find(([j, h]) => !occupe(j, h))!;
    actionsVieScolaire.deplacerCours('co-conflit', libre[0], libre[1]);
    expect(conflits().has('co-conflit')).toBe(false);
  });
});

describe('appel', () => {
  it('un absent à l’appel crée une absence non justifiée', () => {
    const seance = vieScolaire.lire().seances.find((s) => s.appel === 'a-faire')!;
    const avant = vieScolaire.lire().absences.length;
    actionsVieScolaire.validerAppel(seance.id, { e1: { statut: 'absent' }, e2: { statut: 'present' }, e3: { statut: 'retard', minutes: 10 } }, false);
    const etat = vieScolaire.lire();
    expect(etat.absences.length).toBe(avant + 1);
    expect(etat.absences[0]).toMatchObject({ eleveId: 'e1', justification: 'non-justifiee' });
    expect(etat.seances.find((s) => s.id === seance.id)!.appel).toBe('fait');
  });
});

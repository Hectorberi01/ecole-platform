import { describe, expect, it } from 'vitest';
import { actionsEvaluation, classement, decisionProposee, evaluation, moyenneMatiere } from '../../src/demo/evaluation';
import { scolarite } from '../../src/demo/scolarite';

describe('moyennes', () => {
  it('pondère par type selon le plan du niveau', () => {
    // Classe et matière isolées : une interrogation à 10, un devoir à 16, pas de composition.
    const eleve = scolarite.lire().eleves.find((e) => e.classeId === 'c10')!;
    evaluation.modifier((s) => ({
      ...s,
      evaluations: [
        ...s.evaluations.filter((e) => !(e.classeId === 'c10' && e.matiere === 'EPS')),
        { id: 't1', classeId: 'c10', matiere: 'EPS', type: 'interrogation', intitule: 'I', date: '2026-10-01', bareme: 20, statut: 'publiee', enseignantId: 'p1', notes: { [eleve.id]: 10 } },
        { id: 't2', classeId: 'c10', matiere: 'EPS', type: 'devoir', intitule: 'D', date: '2026-10-02', bareme: 10, statut: 'publiee', enseignantId: 'p1', notes: { [eleve.id]: 8 } },
      ],
    }));
    // Plan 6e : interrogation 30 %, devoir 30 % -> (10 × 30 + 16 × 30) / 60 = 13.
    expect(moyenneMatiere(eleve.id, 'c10', 'EPS')).toBe(13);
  });

  it('ignore les évaluations en brouillon et les absences', () => {
    const eleve = scolarite.lire().eleves.find((e) => e.classeId === 'c10')!;
    actionsEvaluation.creerEvaluation({ classeId: 'c10', matiere: 'EPS', type: 'composition', intitule: 'C', date: '2026-12-01', bareme: 20, enseignantId: 'p1' });
    expect(moyenneMatiere(eleve.id, 'c10', 'EPS')).toBe(13);
  });

  it('classe les élèves par moyenne décroissante', () => {
    const rangs = classement('c15');
    const moyennes = rangs.map((r) => r.moyenne ?? -1);
    expect([...moyennes].sort((a, b) => b - a)).toEqual(moyennes);
    expect(rangs[0].rang).toBe(1);
  });

  it('propose la décision du conseil selon la moyenne', () => {
    expect(decisionProposee(12)).toBe('passage');
    expect(decisionProposee(9.5)).toBe('passage-conditionnel');
    expect(decisionProposee(7)).toBe('redoublement');
  });

  it('une modification approuvée remplace la note publiée', () => {
    const d = evaluation.lire().demandes[0];
    actionsEvaluation.deciderModification(d.id, 'approuvee');
    const e = evaluation.lire().evaluations.find((x) => x.id === d.evaluationId)!;
    expect(e.notes[d.eleveId]).toBe(d.nouvelle);
  });
});

import { describe, expect, it } from 'vitest';
import { actionsFinance, soldeEleve } from '../../src/demo/finance';
import { relancesDemo } from '../../src/demo/relances';

describe('relances d’impayés (démo)', () => {
  it('un dossier par élève en retard, du palier le plus avancé au moins avancé', async () => {
    const dossiers = await relancesDemo.lister();
    expect(dossiers.length).toBeGreaterThan(0);
    for (const d of dossiers) expect(d.reste).toBe(soldeEleve(d.eleveId).retard);
    const rangs = dossiers.map((d) => ['rappel', 'relance', 'appel', 'mise-en-demeure'].indexOf(d.palier));
    expect([...rangs].sort((a, b) => b - a)).toEqual(rangs);
  });

  it('une promesse suit un appel abouti, et suspend le dossier', async () => {
    const d = (await relancesDemo.lister()).find((x) => !x.promesseJusquau)!;
    await expect(relancesDemo.noterAppel(d.id, 'pas-de-reponse', '', '2026-12-20')).rejects.toThrow(/appel abouti/);
    await relancesDemo.noterAppel(d.id, 'joint', 'Paiera samedi', '2026-12-19');
    const apres = (await relancesDemo.lister()).find((x) => x.id === d.id)!;
    expect(apres.promesseJusquau).toBe('2026-12-19');
    expect((await relancesDemo.historique(d.eleveId))[0]).toMatchObject({ type: 'appel', resultat: 'joint', note: 'Paiera samedi' });
  });

  it('la mise en demeure attend son palier, et le dossier disparaît une fois le retard payé', async () => {
    const dossiers = await relancesDemo.lister();
    const tot = dossiers.find((x) => x.palier === 'relance')!;
    await expect(relancesDemo.noterCourrier(tot.id)).rejects.toThrow(/après l’appel/);
    const med = dossiers.find((x) => x.palier === 'mise-en-demeure')!;
    await relancesDemo.noterCourrier(med.id);
    expect((await relancesDemo.lister()).find((x) => x.id === med.id)?.courrierRemis).toBe(true);

    actionsFinance.encaisser(med.eleveId, med.reste, 'especes');
    expect((await relancesDemo.lister()).some((x) => x.id === med.id)).toBe(false);
  });
});

import { describe, expect, it } from 'vitest';
import { DemoApi } from '../../src/api/demo';
import { actionsFinance, soldeEleve } from '../../src/demo/finance';
import { scolarite } from '../../src/demo/scolarite';

const api = new DemoApi();
const GROUPE = ['e-calavi', 'e-cotonou', 'e-porto'];

describe('tableau de bord (Reporting)', () => {
  it('le groupe recalcule le taux sur les totaux, pas une moyenne des taux', async () => {
    const parts = await Promise.all(GROUPE.map((id) => api.tableauDeBord([id], 'annee')));
    const groupe = await api.tableauDeBord(GROUPE, 'annee');
    const encaisse = parts.reduce((s, p) => s + p.encaisse, 0);
    const attendu = parts.reduce((s, p) => s + p.attendu, 0);
    expect(groupe.tauxRecouvrement).toBe(Math.round((encaisse / attendu) * 1000) / 10);
    expect(groupe.effectif).toBe(parts.reduce((s, p) => s + p.effectif, 0));
  });

  it('Calavi suit les écrans : un encaissement réduit les impayés', async () => {
    const avant = await api.tableauDeBord(['e-calavi'], 'annee');
    const e = scolarite.lire().eleves.find((x) => x.classeId && soldeEleve(x.id).retard > 0)!;
    const retard = soldeEleve(e.id).retard;
    actionsFinance.encaisser(e.id, retard, 'especes');
    const apres = await api.tableauDeBord(['e-calavi'], 'annee');
    expect(apres.impayesTotal).toBe(avant.impayesTotal - retard);
    expect(apres.encaisse).toBe(avant.encaisse + retard);
  });

  it('l’effectif de Calavi est celui de la liste des élèves', async () => {
    const t = await api.tableauDeBord(['e-calavi'], 'mois');
    expect(t.effectif).toBe(scolarite.lire().eleves.filter((e) => e.classeId).length);
    expect(t.effectifParNiveau.reduce((s, n) => s + n.effectif, 0)).toBe(t.effectif);
  });

  it('l’accueil du caissier reprend les reçus du jour', async () => {
    const a = await api.accueilCaissier();
    expect(a.totalDuJour).toBe(a.encaissements.reduce((s, e) => s + e.montant, 0));
  });
});

import { describe, expect, it } from 'vitest';
import { actionsFinance, echeancier, finance, soldeEleve } from '../../src/demo/finance';
import { scolarite } from '../../src/demo/scolarite';

const enRetard = () => {
  const e = scolarite.lire().eleves.find((x) => x.classeId && soldeEleve(x.id).retard > 0);
  if (!e) throw new Error('aucun élève en retard dans la démo');
  return e;
};

describe('échéancier et encaissement', () => {
  it('impute un paiement sur les échéances les plus anciennes', () => {
    const e = enRetard();
    const avant = soldeEleve(e.id);
    const recu = actionsFinance.encaisser(e.id, avant.retard, 'especes');
    expect(recu.imputations.reduce((s, i) => s + i.montant, 0)).toBe(avant.retard);
    expect(soldeEleve(e.id).retard).toBe(0);
    expect(soldeEleve(e.id).reste).toBe(avant.reste - avant.retard);
  });

  it('un excédent devient une avance sur les échéances futures', () => {
    const e = enRetard();
    const s = soldeEleve(e.id);
    const recu = actionsFinance.encaisser(e.id, s.reste + 5_000, 'mtn-momo');
    expect(recu.numero).toMatch(/^REC-MM-2026-\d{6}$/);
    expect(recu.imputations.at(-1)).toEqual({ tranche: 'Avance sur échéances futures', montant: 5_000 });
  });

  it('annuler un reçu retire ses imputations', () => {
    const e = enRetard();
    const avant = soldeEleve(e.id);
    const recu = actionsFinance.encaisser(e.id, 10_000, 'especes');
    expect(soldeEleve(e.id).paye).toBe(avant.paye + 10_000);
    actionsFinance.annulerRecu(recu.numero, 'Erreur de saisie');
    expect(soldeEleve(e.id).paye).toBe(avant.paye);
  });

  it('une réduction diminue le total sur la dernière tranche', () => {
    const e = scolarite.lire().eleves.find((x) => x.classeId)!;
    const avant = echeancier(e.id);
    actionsFinance.accorderReduction(e.id, 12_000, 'Fratrie');
    const apres = echeancier(e.id);
    expect(apres.reduce((s, t) => s + t.montant, 0)).toBe(avant.reduce((s, t) => s + t.montant, 0) - 12_000);
    expect(apres.at(-1)!.montant).toBe(avant.at(-1)!.montant - 12_000);
  });

  it('les numéros de reçus sont uniques', () => {
    const numeros = finance.lire().recus.map((r) => r.numero);
    expect(new Set(numeros).size).toBe(numeros.length);
  });
});

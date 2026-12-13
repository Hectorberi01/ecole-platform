import { describe, expect, it } from 'vitest';
import {
  actionsFinance,
  budgetsParCategorie,
  contrePasseePar,
  echeancier,
  erreurEcriture,
  erreurFournisseur,
  finance,
  grilleDe,
  peutContrePasser,
  reductionRetenue,
  scolariteAnnuelle,
  toutesEcritures,
  totauxEcriture,
} from '../../src/demo/finance';
import { actionsRh, bulletinsNegatifs, calculerNet, rh } from '../../src/demo/rh';
import { scolarite } from '../../src/demo/scolarite';

const total = (eleveId: string) => echeancier(eleveId).reduce((t, x) => t + x.montant, 0);

describe('frais facultatifs et réductions (166)', () => {
  it('un frais facultatif choisi entre dans l’échéancier', () => {
    const e = scolarite.lire().eleves.filter((x) => x.classeId && !finance.lire().fraisChoisis[x.id]).at(-1)!;
    const avant = total(e.id);
    actionsFinance.choisirFrais(e.id, ['Cantine (trimestre)']);
    expect(total(e.id)).toBe(avant + 45_000);
    expect(echeancier(e.id).some((t) => t.libelle === 'Cantine (trimestre)')).toBe(true);
    actionsFinance.choisirFrais(e.id, []);
    expect(total(e.id)).toBe(avant);
  });

  it('les réductions ne se cumulent pas : seule la plus forte s’applique', () => {
    const g = grilleDe('CM1')!;
    const base = scolariteAnnuelle(g);
    const r = reductionRetenue(g, ['fratrie', 'personnel'])!;
    expect(r.motif).toBe('personnel');
    expect(r.montant).toBe(Math.round((base * 0.5) / 500) * 500);
    expect(reductionRetenue(g, ['bourse'])).toBeNull();
    expect(reductionRetenue(g, [])).toBeNull();
  });

  it('à l’inscription, enregistre les frais choisis et une seule réduction', () => {
    const e = scolarite.lire().eleves.find((x) => x.classeId && !finance.lire().reductions.some((r) => r.eleveId === x.id) && !finance.lire().fraisChoisis[x.id])!;
    const g = grilleDe(scolarite.lire().classes.find((c) => c.id === e.classeId)!.niveau)!;
    const r = actionsFinance.fixerFraisInscription(e.id, g, ['Tenue scolaire'], ['fratrie', 'personnel'])!;
    expect(r.motif).toBe('personnel');
    expect(finance.lire().fraisChoisis[e.id]).toEqual(['Tenue scolaire']);
    expect(finance.lire().reductions.filter((x) => x.eleveId === e.id)).toEqual([{ eleveId: e.id, montant: r.montant, motif: 'Enfant du personnel (50 %)' }]);
    expect(actionsFinance.fixerFraisInscription(e.id, g, [], ['fratrie'])).toBeNull();
    expect(finance.lire().reductions.filter((x) => x.eleveId === e.id)).toHaveLength(1);
  });
});

describe('fournisseurs (167)', () => {
  it('valide le nom, le doublon et le numéro béninois', () => {
    const existants = finance.lire().fournisseurs;
    expect(erreurFournisseur({ nom: 'SBEE', telephone: '+229 01 21 31 21 45', categorie: 'Divers' }, existants)).toMatch(/existe déjà/);
    expect(erreurFournisseur({ nom: 'Garage Akpakpa', telephone: '97 12 34 56', categorie: 'Transport' }, existants)).toMatch(/01 suivi de 8 chiffres/);
    expect(erreurFournisseur({ nom: 'Garage Akpakpa', telephone: '01 97 12 34 56', categorie: 'Transport' }, existants)).toBeNull();
    const id = actionsFinance.ajouterFournisseur({ nom: 'Garage Akpakpa', telephone: '01 97 12 34 56', categorie: 'Transport' });
    expect(id).toBeTruthy();
    expect(actionsFinance.ajouterFournisseur({ nom: 'garage akpakpa', telephone: '01 97 12 34 56', categorie: 'Transport' })).toBeNull();
  });
});

describe('budgets (168)', () => {
  it('signale un budget dépassé et suit les nouvelles dépenses', () => {
    expect(budgetsParCategorie().find((b) => b.categorie === 'Entretien')!.depasse).toBe(true);
    const com = budgetsParCategorie().find((b) => b.categorie === 'Communication')!;
    expect(com.depasse).toBe(false);
    actionsFinance.enregistrerDepense({ date: '2026-12-10', categorie: 'Communication', libelle: 'Forfait internet annuel', montant: com.plafond, auteur: 'Comptable' });
    const apres = budgetsParCategorie().find((b) => b.categorie === 'Communication')!;
    expect(apres.consomme).toBe(com.consomme + com.plafond);
    expect(apres.depasse).toBe(true);
    actionsFinance.fixerBudget('Communication', apres.consomme);
    expect(budgetsParCategorie().find((b) => b.categorie === 'Communication')!.depasse).toBe(false);
  });
});

describe('grand livre et écritures (169-170)', () => {
  it('chaque écriture, générée ou saisie, est équilibrée', () => {
    for (const e of toutesEcritures()) {
      const t = totauxEcriture(e.lignes);
      expect(t.debit).toBe(t.credit);
    }
  });

  it('refuse une écriture déséquilibrée ou incomplète', () => {
    const base = { date: '2026-12-10', libelle: 'Test' };
    expect(erreurEcriture({ ...base, lignes: [{ compte: '521', debit: 1000, credit: 0 }] })).toMatch(/deux lignes/);
    expect(erreurEcriture({ ...base, lignes: [{ compte: '521', debit: 1000, credit: 0 }, { compte: '71', debit: 0, credit: 900 }] })).toMatch(/déséquilibrée/);
    expect(erreurEcriture({ ...base, lignes: [{ compte: '999', debit: 1000, credit: 0 }, { compte: '71', debit: 0, credit: 1000 }] })).toMatch(/compte du plan/);
    expect(erreurEcriture({ ...base, lignes: [{ compte: '521', debit: 1000, credit: 1000 }, { compte: '71', debit: 0, credit: 0 }] })).toMatch(/soit un débit/);
    expect(actionsFinance.saisirEcriture({ ...base, lignes: [{ compte: '521', debit: 1000, credit: 0 }] })).toBeNull();
  });

  it('enregistre une écriture équilibrée puis la contre-passe une seule fois', () => {
    const numero = actionsFinance.saisirEcriture({
      date: '2026-12-10',
      libelle: 'Achat de matériel de bureau',
      lignes: [
        { compte: '2441', debit: 350_000, credit: 0 },
        { compte: '401', debit: 0, credit: 350_000 },
        { compte: '', debit: 0, credit: 0 },
      ],
    })!;
    expect(numero).toMatch(/^OD-2026-\d{4}$/);
    const e = finance.lire().ecritures.find((x) => x.numero === numero)!;
    expect(e.lignes).toHaveLength(2);
    expect(actionsFinance.contrePasser(e.id, '2026-12-01')).toBeNull();
    const inverse = actionsFinance.contrePasser(e.id, '2026-12-10')!;
    const ec = finance.lire().ecritures.find((x) => x.numero === inverse)!;
    expect(ec.lignes[0]).toEqual({ compte: '2441', debit: 0, credit: 350_000 });
    expect(contrePasseePar(e.id)?.numero).toBe(inverse);
    expect(peutContrePasser(e)).toBe(false);
    expect(peutContrePasser(ec)).toBe(false);
    expect(actionsFinance.contrePasser(e.id, '2026-12-10')).toBeNull();
  });

  it('une écriture générée ne se contre-passe pas', () => {
    const auto = toutesEcritures().find((x) => x.auto)!;
    expect(peutContrePasser(auto)).toBe(false);
  });
});

describe('primes et retenues (176)', () => {
  it('recalcule le net et bloque la validation si un net est négatif', () => {
    const p = rh.lire().periodes.find((x) => x.statut === 'preparee')!;
    const b = p.bulletins.find((x) => x.avances === 0 && !(x.elements ?? []).length)!;
    expect(actionsRh.ajouterElementPaie(p.id, b.employeId, { type: 'prime', libelle: 'Prime de rendement', montant: 10_000 })).toBe(true);
    let courant = rh.lire().periodes.find((x) => x.id === p.id)!.bulletins.find((x) => x.employeId === b.employeId)!;
    expect(courant.net).toBe(b.brut + 10_000);
    expect(actionsRh.ajouterElementPaie(p.id, b.employeId, { type: 'retenue', libelle: 'Trop-perçu', montant: b.brut + 20_000 })).toBe(true);
    courant = rh.lire().periodes.find((x) => x.id === p.id)!.bulletins.find((x) => x.employeId === b.employeId)!;
    expect(courant.net).toBe(calculerNet(courant));
    expect(courant.net).toBe(-10_000);
    expect(bulletinsNegatifs(rh.lire().periodes.find((x) => x.id === p.id)!)).toHaveLength(1);
    expect(actionsRh.changerStatutPaie(p.id, 'validee')).toBe(false);
    const retenue = courant.elements!.find((x) => x.type === 'retenue')!;
    actionsRh.retirerElementPaie(p.id, b.employeId, retenue.id);
    actionsRh.preparerPaie(p.id);
    courant = rh.lire().periodes.find((x) => x.id === p.id)!.bulletins.find((x) => x.employeId === b.employeId)!;
    expect(courant.net).toBe(b.brut + 10_000);
    expect(actionsRh.changerStatutPaie(p.id, 'validee')).toBe(true);
    expect(actionsRh.ajouterElementPaie(p.id, b.employeId, { type: 'prime', libelle: 'Trop tard', montant: 1_000 })).toBe(false);
  });

  it('marquer la paie payée enregistre la dépense et solde les avances', () => {
    const p = rh.lire().periodes.find((x) => x.statut === 'validee')!;
    const nbDepenses = finance.lire().depenses.length;
    expect(actionsRh.changerStatutPaie(p.id, 'payee')).toBe(true);
    const d = finance.lire().depenses[0];
    expect(finance.lire().depenses.length).toBe(nbDepenses + 1);
    expect(d.origine).toBe('Paie');
    expect(d.montant).toBe(p.bulletins.reduce((t, b) => t + b.net, 0));
    for (const b of p.bulletins.filter((x) => x.avances > 0)) {
      expect(rh.lire().avances.filter((a) => a.employeId === b.employeId).every((a) => a.restant === 0)).toBe(true);
    }
  });
});

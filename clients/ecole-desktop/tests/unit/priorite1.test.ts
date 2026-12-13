import { describe, expect, it } from 'vitest';
import { actionsAdministratif, administratif } from '../../src/demo/administratif';
import { actionsPlateforme, finRenouvellement, montantFacture, plateforme, resteDu, statutFacture } from '../../src/demo/plateforme';
import { actionsScolarite, ENFANTS_DEMO, erreurMotifReport, scolarite } from '../../src/demo/scolarite';

const facture = (n: string) => plateforme.lire().factures.find((f) => f.numero === n)!;

describe('factures SaaS', () => {
  it('statut calculé : acompte, avoir, retard, soldée', () => {
    expect(statutFacture(facture('FAC-SAAS-2026-12-001'))).toBe('partielle');
    expect(statutFacture(facture('FAC-SAAS-2026-11-001'))).toBe('soldee');
    // Avoir partiel sur une facture échue : toujours en retard.
    const nov4 = facture('FAC-SAAS-2026-11-004');
    expect(statutFacture(nov4)).toBe('en-retard');
    expect(resteDu(nov4)).toBe(montantFacture(nov4) - 60_300);
  });

  it('un paiement ou un avoir ne dépasse jamais le reste dû', () => {
    const f = facture('FAC-SAAS-2026-12-002');
    expect(actionsPlateforme.enregistrerPaiement(f.numero, { montant: resteDu(f) + 1, date: '2026-12-10', mode: 'virement', reference: 'VIR-1' })).toBe(false);
    expect(actionsPlateforme.emettreAvoir(f.numero, resteDu(f) + 1, 'Trop grand pour être accepté')).toBeNull();
    expect(actionsPlateforme.enregistrerPaiement(f.numero, { montant: 100_000, date: '2026-12-10', mode: 'virement', reference: 'VIR-2' })).toBe(true);
    expect(statutFacture(facture(f.numero))).toBe('partielle');
    expect(actionsPlateforme.emettreAvoir(f.numero, resteDu(facture(f.numero)), 'Geste commercial complet')).toMatch(/^AV-SAAS-2026-\d{3}$/);
    expect(statutFacture(facture(f.numero))).toBe('soldee');
  });

  it('préparer puis émettre : brouillon modifiable, numéro définitif à l’émission', () => {
    const n = actionsPlateforme.preparerFactures();
    expect(n).toBeGreaterThan(0);
    expect(actionsPlateforme.preparerFactures()).toBe(0);
    const brouillon = plateforme.lire().factures.find((f) => f.etat === 'brouillon')!;
    actionsPlateforme.majLignes(brouillon.numero, [...brouillon.lignes, { libelle: 'Pack SMS 1 000', quantite: 1, prixUnitaire: 15_000 }]);
    // Un brouillon n'accepte pas de paiement.
    expect(actionsPlateforme.enregistrerPaiement(brouillon.numero, { montant: 1, date: '2026-12-10', mode: 'especes', reference: 'X-1' })).toBe(false);
    const numero = actionsPlateforme.emettre(brouillon.numero);
    expect(numero).toMatch(/^FAC-SAAS-2027-01-\d{3}$/);
    const emise = facture(numero);
    expect(emise.etat).toBe('emise');
    actionsPlateforme.majLignes(numero, []);
    expect(facture(numero).lignes).toHaveLength(2);
  });
});

describe('abonnement d’une école', () => {
  it('renouveler : un an après la fin, ou après aujourd’hui si elle est passée', () => {
    expect(finRenouvellement('2027-08-31')).toBe('2028-08-31');
    expect(finRenouvellement('2026-10-31')).toBe('2027-12-10');
    expect(finRenouvellement('2027-02-28')).toBe('2028-02-28');
    expect(actionsPlateforme.renouveler('ec4')).toBe('2028-06-30');
    expect(actionsPlateforme.renouveler('ec10')).toBeNull();
  });

  it('résilier est définitif et supprime les brouillons', () => {
    actionsPlateforme.preparerFactures();
    actionsPlateforme.resilier('ec5', 'Changement de logiciel');
    const e = plateforme.lire().ecoles.find((x) => x.id === 'ec5')!;
    expect(e.statut).toBe('resiliee');
    expect(e.resiliation?.motif).toBe('Changement de logiciel');
    expect(plateforme.lire().factures.some((f) => f.ecoleId === 'ec5' && f.etat === 'brouillon')).toBe(false);
    actionsPlateforme.changerStatut('ec5', 'active', '2027-08-31');
    expect(plateforme.lire().ecoles.find((x) => x.id === 'ec5')!.statut).toBe('resiliee');
  });
});

describe('transfert et documents', () => {
  it('une demande du parent vaut consentement', () => {
    const id = actionsScolarite.demanderTransfert(ENFANTS_DEMO[0], 'Collège Saint-Michel', '3e', false, 'parent');
    expect(scolarite.lire().transferts.find((t) => t.id === id)!.etape).toBe(1);
  });

  it('motif de report : sans chiffre, 5 à 300 caractères', () => {
    expect(erreurMotifReport('Frais non soldés : 45 000 FCFA')).toMatch(/chiffre/);
    expect(erreurMotifReport('abc')).toMatch(/5 caractères/);
    expect(erreurMotifReport('Frais du premier trimestre non soldés.')).toBeNull();
  });

  it('refuser une demande de document garde le motif', () => {
    const d = administratif.lire().demandes.find((x) => x.statut === 'demandee')!;
    actionsAdministratif.refuserDemande(d.id, 'Élève non inscrit cette année');
    const apres = administratif.lire().demandes.find((x) => x.id === d.id)!;
    expect(apres.statut).toBe('refusee');
    expect(apres.motifRefus).toBe('Élève non inscrit cette année');
  });
});

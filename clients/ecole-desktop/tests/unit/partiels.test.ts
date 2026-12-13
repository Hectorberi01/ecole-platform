import { describe, expect, it } from 'vitest';
import { comptesStore } from '../../src/demo/comptes';
import { actionsEvaluation, appreciationGenerale, appreciationMatiere, evaluation } from '../../src/demo/evaluation';
import { actionsPlateforme, plateforme } from '../../src/demo/plateforme';
import { actionsRh, contratActuel, contratVacataire, employeParId, impactSortie, MOI_ENSEIGNANT, rh } from '../../src/demo/rh';
import { actionsVieScolaire, vieScolaire } from '../../src/demo/vieScolaire';

const sanction = (id: string) => vieScolaire.lire().sanctions.find((s) => s.id === id)!;
const ticket = (id: string) => plateforme.lire().tickets.find((t) => t.id === id)!;

describe('sanctions', () => {
  it('seule une sanction prononcée s’exécute ou s’annule', () => {
    actionsVieScolaire.executerSanction('sa1'); // encore proposée
    expect(sanction('sa1').statut).toBe('proposee');
    actionsVieScolaire.executerSanction('sa3');
    expect(sanction('sa3').statut).toBe('executee');
    actionsVieScolaire.annulerSanction('sa3', 'Trop tard');
    expect(sanction('sa3').statut).toBe('executee');
    actionsVieScolaire.annulerSanction('sa4', 'Tenue régularisée');
    expect(sanction('sa4')).toMatchObject({ statut: 'annulee', annulation: { motif: 'Tenue régularisée' } });
  });
});

describe('appréciations du bulletin', () => {
  it('modifiables seulement quand les bulletins sont générés (brouillon)', () => {
    const ev = evaluation.lire();
    const [genere] = Object.entries(ev.bulletins).find(([, s]) => s === 'genere')!;
    const [valide] = Object.entries(ev.bulletins).find(([, s]) => s === 'valide')!;
    expect(actionsEvaluation.ecrireAppreciations(genere, 'eleve-x', { generale: 'Bon trimestre, continuez.', matieres: { Français: 'Expression soignée' } })).toBe(true);
    expect(appreciationGenerale('eleve-x', 12)).toBe('Bon trimestre, continuez.');
    expect(appreciationMatiere('eleve-x', 'Français', 12)).toBe('Expression soignée');
    // Champ vidé : retour à la proposition d'après la moyenne.
    expect(appreciationMatiere('eleve-x', 'Anglais', 12)).toBe('Bien');
    expect(actionsEvaluation.ecrireAppreciations(valide, 'eleve-y', { generale: 'Refusé', matieres: {} })).toBe(false);
    expect(evaluation.lire().appreciations['eleve-y']).toBeUndefined();
  });
});

describe('sortie et contrats', () => {
  it('le contrat principal reste le mensuel ; signer un vacataire ne termine pas le mensuel', () => {
    const moi = employeParId(MOI_ENSEIGNANT)!;
    expect(contratActuel(moi).type).toBe('mensuel');
    expect(contratVacataire(moi)?.salaire).toBe(3_000);
    actionsRh.signerContrat('p2', { type: 'vacataire', salaire: 2_500, debut: '2027-01-04', poste: 'Études surveillées' });
    const p2 = employeParId('p2')!;
    expect(p2.contrats.filter((c) => !c.fin).map((c) => c.type).sort()).toEqual(['mensuel', 'vacataire']);
  });

  it('la sortie termine tous les contrats, libère les affectations et retire l’accès à l’école', () => {
    const impact = impactSortie(MOI_ENSEIGNANT);
    expect(impact.contrats).toHaveLength(2);
    expect(impact.affectations.length).toBeGreaterThan(0);
    expect(impact.compte?.id).toBe('c-enseignant');
    actionsRh.enregistrerSortie(MOI_ENSEIGNANT, '2026-12-10', 'Démission', 'e-calavi');
    const e = employeParId(MOI_ENSEIGNANT)!;
    expect(e.statut).toBe('sorti');
    expect(e.contrats.every((c) => c.fin === '2026-12-10' || (c.fin && c.fin < '2026-12-10'))).toBe(true);
    expect(Object.values(rh.lire().affectations).some((m) => Object.values(m).includes(MOI_ENSEIGNANT))).toBe(false);
    expect(comptesStore.lire().comptes.find((c) => c.id === 'c-enseignant')!.rattachements.some((r) => r.ecoleId === 'e-calavi')).toBe(false);
    // Le brouillon de feuille d'heures disparaît, la feuille rejetée reste à l'historique.
    expect(rh.lire().feuilles.some((f) => f.id === 'f-p1-12')).toBe(false);
  });
});

describe('feuille d’heures', () => {
  it('soumettre après correction efface le motif de rejet ; plus de modification ensuite', () => {
    const id = 'f-p1-11';
    const f = rh.lire().feuilles.find((x) => x.id === id)!;
    actionsRh.majSeances(id, f.seances.slice(0, 3));
    expect(actionsRh.soumettreFeuille(id)).toBe(true);
    const apres = rh.lire().feuilles.find((x) => x.id === id)!;
    expect(apres).toMatchObject({ statut: 'a-valider', motif: undefined, soumiseLe: '2026-12-10' });
    actionsRh.majSeances(id, []);
    expect(rh.lire().feuilles.find((x) => x.id === id)!.seances).toHaveLength(3);
  });
});

describe('tickets', () => {
  it('pris en charge à la première réponse du support, rouvert si l’école répond après résolution, fermé définitivement', () => {
    actionsPlateforme.repondre('tk3', 'support', 'Paramètres de l’école, Utilisateurs.');
    expect(ticket('tk3').statut).toBe('pris-en-charge');
    actionsPlateforme.resoudre('tk3');
    actionsPlateforme.repondre('tk3', 'ecole', 'Le bouton est grisé.');
    expect(ticket('tk3').statut).toBe('ouvert');
    actionsPlateforme.fermer('tk3');
    const n = ticket('tk3').echanges.length;
    actionsPlateforme.repondre('tk3', 'ecole', 'Encore une question');
    actionsPlateforme.resoudre('tk3');
    expect(ticket('tk3')).toMatchObject({ statut: 'ferme' });
    expect(ticket('tk3').echanges).toHaveLength(n);
  });
});

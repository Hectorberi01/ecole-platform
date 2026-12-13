import { administratif } from '../../../demo/administratif';
import { communication } from '../../../demo/communication';
import { comptesStore } from '../../../demo/comptes';
import { envois } from '../../../demo/envois';
import { evaluation } from '../../../demo/evaluation';
import { finance } from '../../../demo/finance';
import { identite } from '../../../demo/identite';
import { paiements } from '../../../demo/paiements';
import { plateforme } from '../../../demo/plateforme';
import { rh } from '../../../demo/rh';
import { definirEnfants, scolarite } from '../../../demo/scolarite';
import type { Store } from '../../../demo/store';
import { definirDevoirs, vieScolaire } from '../../../demo/vieScolaire';

/** Données par identifiant (élève, classe, employé...) : vidées avec les listes. */
const DICTIONNAIRES = new Set(['payes', 'fraisChoisis', 'affectations', 'bulletins', 'decisions', 'appreciations', 'appels', 'publie', 'cartes', 'cartesEmises', 'budgets', 'echeancesApi', 'echeanciers', 'affectationIds', 'absenceIds', 'bulletinsServeur']);

function vider<T extends object>(store: Store<T>) {
  store.modifier((etat) => {
    const vide = { ...etat } as Record<string, unknown>;
    for (const [cle, valeur] of Object.entries(etat)) {
      if (Array.isArray(valeur)) vide[cle] = [];
      else if (DICTIONNAIRES.has(cle)) vide[cle] = {};
    }
    return vide as T;
  });
}

/**
 * Mode http : le jeu de démonstration embarqué ne doit pas se mêler aux données réelles.
 * Les listes sont vidées au démarrage puis remplies par la synchronisation des modules branchés ;
 * les écrans encore non branchés restent vides.
 */
export function viderDonneesDemo() {
  definirEnfants([]);
  definirDevoirs([]);
  [administratif, communication, comptesStore, envois, evaluation, finance, identite, paiements, plateforme, rh, scolarite, vieScolaire].forEach((s) => vider(s as Store<object>));
}

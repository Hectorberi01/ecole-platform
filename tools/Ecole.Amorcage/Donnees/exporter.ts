// Exporte le jeu de démonstration du client (src/demo) en JSON : cd tools/Ecole.Amorcage/Donnees && npx tsx exporter.ts
import { writeFileSync } from 'node:fs';
import { administratif } from '../../../clients/ecole-desktop/src/demo/administratif';
import { communication } from '../../../clients/ecole-desktop/src/demo/communication';
import { comptesStore } from '../../../clients/ecole-desktop/src/demo/comptes';
import { envois } from '../../../clients/ecole-desktop/src/demo/envois';
import { evaluation } from '../../../clients/ecole-desktop/src/demo/evaluation';
import { finance } from '../../../clients/ecole-desktop/src/demo/finance';
import { identite } from '../../../clients/ecole-desktop/src/demo/identite';
import { paiements } from '../../../clients/ecole-desktop/src/demo/paiements';
import { plateforme } from '../../../clients/ecole-desktop/src/demo/plateforme';
import { rh } from '../../../clients/ecole-desktop/src/demo/rh';
import { scolarite, ENFANTS_DEMO, ECOLE_COURANTE } from '../../../clients/ecole-desktop/src/demo/scolarite';
import { vieScolaire } from '../../../clients/ecole-desktop/src/demo/vieScolaire';
const stores = { administratif, communication, comptes: comptesStore, envois, evaluation, finance, identite, paiements, plateforme, rh, scolarite, vieScolaire };
for (const [nom, s] of Object.entries(stores)) writeFileSync('./' + nom + '.json', JSON.stringify(s.lire(), null, 1));
writeFileSync('out/meta.json', JSON.stringify({ ENFANTS_DEMO, ECOLE_COURANTE }));

import { useState } from 'react';
import type { ComparaisonEcoles as Donnees, Periode } from '../api/types';
import { Barres } from '../components/charts';
import { Badge, Card, Chargement, Erreur, PageHeader, Segmente, Tableau } from '../components/ui';
import { entier, fcfa, fcfaCompact, note, pourcent } from '../domain/format';
import { useDonnees } from '../domain/useDonnees';
import { useSession } from '../session/SessionContext';
import { PERIODES, tonRecouvrement } from './Indicateurs';

type Ligne = Donnees['ecoles'][number];

export function ComparaisonEcoles() {
  const { api } = useSession();
  const [periode, setPeriode] = useState<Periode>('trimestre');
  const { donnees, erreur, horsLigne, recharger } = useDonnees(() => api.comparaisonEcoles(periode), [periode]);

  return (
    <>
      <PageHeader titre="Comparer mes écoles" sousTitre="Mêmes indicateurs, côte à côte" actions={<Segmente libelle="Période" valeur={periode} onChange={setPeriode} options={PERIODES} />} />
      {erreur ? (
        <Erreur message={erreur} horsLigne={horsLigne} reessayer={recharger} />
      ) : !donnees ? (
        <Chargement />
      ) : (
        <div className="stack">
          <Card titre="Indicateurs par école">
            <Tableau<Ligne>
              lignes={donnees.ecoles}
              colonnes={[
                { cle: 'ecole', libelle: 'École', rendu: (l) => <strong>{l.ecole.nom}</strong> },
                { cle: 'effectif', libelle: 'Effectif', align: 'droite', rendu: (l) => entier(l.indicateurs.effectif) },
                { cle: 'encaisse', libelle: 'Encaissé', align: 'droite', rendu: (l) => fcfa(l.indicateurs.encaisse) },
                {
                  cle: 'taux',
                  libelle: 'Recouvrement',
                  align: 'droite',
                  rendu: (l) => (
                    <span className="cell-status">
                      {pourcent(l.indicateurs.tauxRecouvrement)}
                      <Badge ton={tonRecouvrement(l.indicateurs.tauxRecouvrement).ton}>{tonRecouvrement(l.indicateurs.tauxRecouvrement).texte}</Badge>
                    </span>
                  ),
                },
                { cle: 'impayes', libelle: 'Impayés', align: 'droite', rendu: (l) => fcfa(l.indicateurs.impayesTotal) },
                { cle: 'masse', libelle: 'Masse sal. / recettes', align: 'droite', rendu: (l) => pourcent(l.indicateurs.ratioMasseSalarialeRecettes) },
                { cle: 'assiduite', libelle: 'Assiduité', align: 'droite', rendu: (l) => pourcent(l.indicateurs.tauxAssiduite) },
                { cle: 'moyenne', libelle: 'Moyenne', align: 'droite', rendu: (l) => note(l.indicateurs.moyenneGenerale) },
                { cle: 'reussite', libelle: 'Réussite', align: 'droite', rendu: (l) => pourcent(l.indicateurs.tauxReussite) },
              ]}
            />
          </Card>
          <div className="grid grid-2">
            <Card titre="Taux de recouvrement" sousTitre="Encaissé / attendu sur la période">
              <Barres
                donnees={donnees.ecoles.map((l) => ({ ecole: l.ecole.ville, taux: l.indicateurs.tauxRecouvrement }))}
                cleX="ecole"
                libelleX="École"
                series={[{ cle: 'taux', libelle: 'Recouvrement' }]}
                format={pourcent}
              />
            </Card>
            <Card titre="Impayés" sousTitre="Montant dû (FCFA)">
              <Barres
                donnees={donnees.ecoles.map((l) => ({ ecole: l.ecole.ville, montant: l.indicateurs.impayesTotal }))}
                cleX="ecole"
                libelleX="École"
                series={[{ cle: 'montant', libelle: 'Impayés' }]}
                format={fcfa}
                formatEtiquette={fcfaCompact}
              />
            </Card>
          </div>
        </div>
      )}
    </>
  );
}

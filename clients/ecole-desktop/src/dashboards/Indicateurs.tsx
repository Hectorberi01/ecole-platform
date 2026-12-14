import { useState } from 'react';
import { CalendarCheck, GraduationCap, Landmark, PiggyBank, TrendingUp, Users, Download } from 'lucide-react';
import type { IndicateursEcole, Periode } from '../api/types';
import { Barres, Colonnes } from '../components/charts';
import { Bouton, Card, Chargement, Erreur, Grille, PageHeader, Segmente, StatTile, type Ton } from '../components/ui';
import { axeCompact, entier, fcfa, fcfaCompact, montantCompact, note, pourcent } from '../domain/format';
import { useDonnees } from '../domain/useDonnees';
import { telechargerCsv } from '../components/export';
import { notifier } from '../components/toast';
import { useSession } from '../session/SessionContext';

export const PERIODES: Array<{ valeur: Periode; libelle: string }> = [
  { valeur: 'mois', libelle: 'Ce mois' },
  { valeur: 'trimestre', libelle: 'Trimestre' },
  { valeur: 'annee', libelle: 'Année scolaire' },
];

export function tonRecouvrement(t: number): { ton: Ton; texte: string } {
  if (t >= 85) return { ton: 'bon', texte: 'Bon niveau' };
  if (t >= 70) return { ton: 'attention', texte: 'À surveiller' };
  return { ton: 'critique', texte: 'Faible' };
}

export function tonMasseSalariale(ratio: number): { ton: Ton; texte: string } {
  if (ratio <= 60) return { ton: 'bon', texte: 'Maîtrisée' };
  if (ratio <= 80) return { ton: 'attention', texte: 'Élevée' };
  return { ton: 'critique', texte: 'Dépasse le seuil' };
}

/** Tableau de bord Fondateur / Directeur (Reporting : IndicateursEcole). */
export function TableauIndicateurs({ consolidable }: { consolidable: boolean }) {
  const { api, ecole, utilisateur } = useSession();
  const [periode, setPeriode] = useState<Periode>('mois');
  const [portee, setPortee] = useState<'ecole' | 'groupe'>(consolidable ? 'groupe' : 'ecole');

  const ecolesDuGroupe = utilisateur?.rattachements.filter((r) => r.ecole.groupe && r.ecole.groupe === ecole?.groupe).map((r) => r.ecole.id) ?? [];
  const groupe = consolidable && portee === 'groupe' && ecolesDuGroupe.length > 1;
  const ecoleIds = groupe ? ecolesDuGroupe : ecole ? [ecole.id] : [];

  const { donnees, erreur, horsLigne, chargement, recharger } = useDonnees(() => api.tableauDeBord(ecoleIds, periode), [ecoleIds.join(','), periode]);

  return (
    <>
      <PageHeader
        titre="Tableau de bord"
        sousTitre={groupe ? `${ecole?.groupe} · ${ecolesDuGroupe.length} écoles` : ecole?.nom}
        actions={
          <>
            {consolidable && ecolesDuGroupe.length > 1 && (
              <Segmente
                libelle="Portée"
                valeur={portee}
                onChange={setPortee}
                options={[
                  { valeur: 'groupe', libelle: 'Tout le groupe' },
                  { valeur: 'ecole', libelle: 'Cette école' },
                ]}
              />
            )}
            <Segmente libelle="Période" valeur={periode} onChange={setPeriode} options={PERIODES} />
            <Bouton
              icone={Download}
              desactive={!donnees}
              onClick={() => {
                if (!donnees) return;
                const portee = groupe ? (ecole?.groupe ?? 'groupe') : (ecole?.nom ?? 'ecole');
                telechargerCsv(`tableau-de-bord-${slug(portee)}-${periode}.csv`, lignesExport(donnees, portee, PERIODES.find((p) => p.valeur === periode)!.libelle));
                notifier('Tableau de bord exporté (CSV, lisible dans Excel).');
              }}
            >
              Exporter
            </Bouton>
          </>
        }
      />
      {erreur ? <Erreur message={erreur} horsLigne={horsLigne} reessayer={recharger} /> : !donnees ? <Chargement /> : <Contenu i={donnees} groupe={groupe} chargement={chargement} />}
    </>
  );
}

const slug = (t: string) => t.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '');

function lignesExport(i: IndicateursEcole, portee: string, periode: string) {
  return [
    ['Tableau de bord', portee],
    ['Période', periode],
    [],
    ['Indicateur', 'Valeur'],
    ['Effectif', i.effectif],
    ['Encaissé (FCFA)', i.encaisse],
    ['Attendu (FCFA)', i.attendu],
    ['Taux de recouvrement (%)', i.tauxRecouvrement],
    ['Impayés (FCFA)', i.impayesTotal],
    ['Masse salariale (FCFA)', i.masseSalariale],
    ['Masse salariale / recettes (%)', i.ratioMasseSalarialeRecettes],
    ['Taux d’assiduité (%)', i.tauxAssiduite],
    ['Taux de réussite (%)', i.tauxReussite],
    ['Moyenne générale (/20)', i.moyenneGenerale],
    [],
    ['Mois', 'Encaissé (FCFA)', 'Attendu (FCFA)'],
    ...i.recouvrementParMois.map((m) => [m.mois, m.encaisse, m.attendu]),
    [],
    ['Niveau', 'Effectif'],
    ...i.effectifParNiveau.map((n) => [n.niveau, n.effectif]),
    [],
    ['Classe', 'Élèves en retard', 'Impayés (FCFA)'],
    ...i.impayesParClasse.map((c) => [c.classe, c.eleves, c.montant]),
  ];
}

function Contenu({ i, groupe, chargement }: { i: IndicateursEcole; groupe: boolean; chargement: boolean }) {
  return (
    <div className={chargement ? 'stack refreshing' : 'stack'}>
      <Grille colonnes={6}>
        <StatTile libelle="Effectif" icone={Users} valeur={entier(i.effectif)} detail="élèves inscrits" />
        <StatTile
          libelle="Taux de recouvrement"
          icone={TrendingUp}
          valeur={pourcent(i.tauxRecouvrement)}
          detail={`${fcfaCompact(i.encaisse)} sur ${fcfaCompact(i.attendu)} échus à ce jour`}
          statut={tonRecouvrement(i.tauxRecouvrement)}
        />
        <StatTile libelle="Impayés" icone={Landmark} valeur={montantCompact(i.impayesTotal)} unite="FCFA" detail="échéances échues non réglées" />
        <StatTile
          libelle="Masse salariale"
          icone={PiggyBank}
          valeur={montantCompact(i.masseSalariale)} unite="FCFA"
          detail={`sur la période · ${pourcent(i.ratioMasseSalarialeRecettes)} des recettes de l’année`}
          statut={tonMasseSalariale(i.ratioMasseSalarialeRecettes)}
        />
        <StatTile libelle="Taux d’assiduité" icone={CalendarCheck} valeur={pourcent(i.tauxAssiduite)} detail="présences / séances" />
        <StatTile libelle="Moyenne générale" icone={GraduationCap} valeur={note(i.moyenneGenerale)} detail={`${pourcent(i.tauxReussite)} de réussite`} />
      </Grille>

      <div className="grid grid-main">
        <Card titre="Recouvrement par mois" sousTitre="Cumul des échéances échues et de ce qui en est payé (FCFA)">
          <Colonnes
            donnees={i.recouvrementParMois}
            cleX="mois"
            libelleX="Mois"
            series={[
              { cle: 'encaisse', libelle: 'Encaissé' },
              { cle: 'attendu', libelle: 'Attendu' },
            ]}
            format={fcfa}
            formatAxe={axeCompact}
          />
        </Card>
        <Card titre="Effectifs par niveau" sousTitre="Nombre d’élèves">
          <Barres donnees={i.effectifParNiveau} cleX="niveau" libelleX="Niveau" series={[{ cle: 'effectif', libelle: 'Élèves' }]} format={entier} largeurAxe={96} />
        </Card>
      </div>

      <Card titre="Impayés par classe" sousTitre={groupe ? 'Les 8 classes les plus en retard du groupe (FCFA)' : 'Montant dû par classe (FCFA)'}>
        <Barres
          donnees={i.impayesParClasse}
          cleX="classe"
          libelleX="Classe"
          series={[{ cle: 'montant', libelle: 'Montant dû' }]}
          format={fcfa}
          formatEtiquette={fcfaCompact}
          largeurAxe={groupe ? 170 : 96}
        />
      </Card>
    </div>
  );
}

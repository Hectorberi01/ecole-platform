import { useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { Lock, Plus } from 'lucide-react';
import { Confirmation, Dialogue, useOuverture } from '../../components/dialogue';
import { Champ, Choix, Formulaire, Nombre, Texte } from '../../components/formulaire';
import { Jauge } from '../../components/navigation';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Grille, PageHeader, StatTile, Tableau, Vide } from '../../components/ui';
import { actionsScolarite, effectif, NIVEAUX, scolarite, SECOND_CYCLE, SERIES, type Niveau } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { CelluleEleve } from './commun';
import { SearchX } from 'lucide-react';
import { MODE_DEMO } from '../../api/client';
import { reussir } from '../../api/http/executer';
import { scolariteHttp } from '../../api/http/synchro/scolarite';

// 36. Classes
export function ClassesPage() {
  const etat = useStore(scolarite);
  const naviguer = useNavigate();
  const [creation, ouvrirCreation, fermerCreation] = useOuverture();
  return (
    <>
      <PageHeader
        titre="Classes"
        sousTitre="Année 2026-2027"
        actions={
          <Bouton variante="primaire" icone={Plus} onClick={() => ouvrirCreation(true)}>
            Créer une classe
          </Bouton>
        }
      />
      <Card>
        <TableauDonnees
          lignes={etat.classes}
          cle={(c) => c.id}
          recherche={(c) => `${c.nom} ${c.niveau}`}
          filtres={[
            { libelle: 'Niveau', options: NIVEAUX.map((n) => ({ valeur: n, libelle: n })), garde: (c, v) => c.niveau === v },
            { libelle: 'Statut', options: [{ valeur: 'ouverte', libelle: 'Ouverte' }, { valeur: 'fermee', libelle: 'Fermée' }], garde: (c, v) => c.statut === v },
          ]}
          parPage={12}
          onLigne={(c) => naviguer(`/classes/${c.id}`)}
          colonnes={[
            { cle: 'nom', libelle: 'Classe', rendu: (c) => <strong>{c.nom}</strong> },
            { cle: 'niveau', libelle: 'Niveau', rendu: (c) => c.niveau },
            { cle: 'serie', libelle: 'Série', rendu: (c) => c.serie ?? '—' },
            {
              cle: 'eff',
              libelle: 'Effectif / capacité',
              rendu: (c) => {
                const n = effectif(etat, c.id);
                return <Jauge valeur={n} max={c.capacite} alerte={n / c.capacite > 0.95} />;
              },
            },
            { cle: 'statut', libelle: 'Statut', rendu: (c) => (c.statut === 'ouverte' ? <Badge ton="bon">Ouverte</Badge> : <Badge ton="neutre">Fermée</Badge>) },
          ]}
        />
      </Card>
      {creation && <CreerClasse fermer={fermerCreation} />}
    </>
  );
}

// 37
function CreerClasse({ fermer }: { fermer: () => void }) {
  const [nom, setNom] = useState('');
  const [niveau, setNiveau] = useState<Niveau>('6e');
  const [serie, setSerie] = useState('');
  const [capacite, setCapacite] = useState<number | ''>(40);
  const secondCycle = SECOND_CYCLE.includes(niveau);
  const capaciteOk = typeof capacite === 'number' && capacite >= 1 && capacite <= 150;
  const valide = nom.trim().length >= 2 && capaciteOk && (!secondCycle || serie);
  return (
    <Dialogue
      titre="Créer une classe"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!valide}
            onClick={() => {
              const classe = { nom: nom.trim(), niveau, serie: secondCycle ? serie : undefined, capacite: capacite as number };
              if (!MODE_DEMO) {
                void reussir(() => scolariteHttp.creerClasse(classe), `Classe ${nom} créée.`).then((ok) => ok && fermer());
                return;
              }
              actionsScolarite.creerClasse(classe);
              notifier(`Classe ${nom} créée.`);
              fermer();
            }}
          >
            Créer
          </Bouton>
        </>
      }
    >
      <Formulaire>
        <Champ libelle="Nom">
          <Texte valeur={nom} onChange={setNom} placeholder="6e C" />
        </Champ>
        <Champ libelle="Niveau">
          <Choix valeur={niveau} onChange={setNiveau} options={NIVEAUX.map((n) => ({ valeur: n, libelle: n }))} />
        </Champ>
        {secondCycle && (
          <Champ libelle="Série">
            <Choix valeur={serie} onChange={setSerie} vide="Choisir…" options={SERIES.map((s) => ({ valeur: s, libelle: s }))} />
          </Champ>
        )}
        <Champ libelle="Capacité" erreur={!capaciteOk ? 'Entre 1 et 150 élèves.' : undefined}>
          <Nombre valeur={capacite} onChange={setCapacite} min={1} max={150} />
        </Champ>
      </Formulaire>
    </Dialogue>
  );
}

const ENSEIGNANTS_CLASSE = [
  ['Mathématiques', 'M. Hounkpatin'],
  ['Français', 'Mme Kpadonou'],
  ['Anglais', 'M. Agbo'],
  ['SVT', 'Mme Dossou'],
  ['Physique-Chimie', 'M. Zinsou'],
  ['Histoire-Géographie', 'Mme Kpadonou'],
  ['EPS', 'M. Lokossou'],
];

// 38. Détail d'une classe
export function ClasseDetailPage() {
  const { id } = useParams();
  const etat = useStore(scolarite);
  const naviguer = useNavigate();
  const classe = etat.classes.find((c) => c.id === id);
  const [capacite, ouvrirCapacite, fermerCapacite] = useOuverture();
  const [fermeture, ouvrirFermeture, fermerFermeture] = useOuverture();
  if (!classe) return <Vide icone={SearchX} titre="Classe introuvable" />;
  const eleves = etat.eleves.filter((e) => e.classeId === classe.id).sort((a, b) => a.nom.localeCompare(b.nom));
  const n = eleves.length;
  return (
    <>
      <PageHeader
        titre={classe.nom}
        sousTitre={`${classe.niveau}${classe.serie ? ` · série ${classe.serie}` : ''} · 2026-2027`}
        retour="/classes"
        actions={
          <>
            <Bouton onClick={() => ouvrirCapacite(true)}>Modifier la capacité</Bouton>
            <Bouton icone={Lock} desactive={n > 0 || classe.statut === 'fermee'} titre={n > 0 ? 'Fermeture possible seulement sans élève' : undefined} onClick={() => ouvrirFermeture(true)}>
              Fermer la classe
            </Bouton>
          </>
        }
      />
      <Grille colonnes={3}>
        <StatTile libelle="Effectif" valeur={`${n} / ${classe.capacite}`} detail={`${classe.capacite - n} places restantes`} />
        <StatTile libelle="Filles / garçons" valeur={`${eleves.filter((e) => e.sexe === 'F').length} / ${eleves.filter((e) => e.sexe === 'M').length}`} />
        <StatTile libelle="Statut" valeur={classe.statut === 'ouverte' ? 'Ouverte' : 'Fermée'} />
      </Grille>
      <div className="grid grid-main mt">
        <Card titre="Élèves">
          <TableauDonnees
            lignes={eleves}
            cle={(e) => e.id}
            recherche={(e) => `${e.nom} ${e.prenoms} ${e.matricule}`}
            onLigne={(e) => naviguer(`/eleves/${e.id}`)}
            colonnes={[
              { cle: 'nom', libelle: 'Élève', rendu: (e) => <CelluleEleve eleve={e}>{e.nom} {e.prenoms}</CelluleEleve> },
              { cle: 'mat', libelle: 'Matricule', rendu: (e) => <code>{e.matricule}</code> },
              { cle: 'sexe', libelle: 'Sexe', rendu: (e) => e.sexe },
            ]}
          />
        </Card>
        <Card titre="Enseignants affectés">
          <Tableau
            lignes={ENSEIGNANTS_CLASSE}
            colonnes={[
              { cle: 'm', libelle: 'Matière', rendu: (l) => l[0] },
              { cle: 'e', libelle: 'Enseignant', rendu: (l) => l[1] },
            ]}
          />
        </Card>
      </div>
      {capacite && <ModifierCapacite id={classe.id} actuelle={classe.capacite} minimum={n} fermer={fermerCapacite} />}
      {fermeture && (
        <Confirmation
          titre={`Fermer ${classe.nom}`}
          message="La classe ne sera plus proposée aux inscriptions."
          libelleAction="Fermer"
          danger
          fermer={fermerFermeture}
          confirmer={() => {
            if (!MODE_DEMO) return void reussir(() => scolariteHttp.fermerClasse(classe.id), `${classe.nom} fermée.`);
            actionsScolarite.fermerClasse(classe.id);
            notifier(`${classe.nom} fermée.`);
          }}
        />
      )}
    </>
  );
}

function ModifierCapacite({ id, actuelle, minimum, fermer }: { id: string; actuelle: number; minimum: number; fermer: () => void }) {
  const [v, setV] = useState<number | ''>(actuelle);
  const ok = typeof v === 'number' && v >= Math.max(1, minimum) && v <= 150;
  return (
    <Dialogue
      titre="Modifier la capacité"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!ok}
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => scolariteHttp.modifierCapacite(id, v as number), 'Capacité mise à jour.').then((ok) => ok && fermer());
              actionsScolarite.modifierCapacite(id, v as number);
              notifier('Capacité mise à jour.');
              fermer();
            }}
          >
            Enregistrer
          </Bouton>
        </>
      }
    >
      <Champ libelle="Capacité" erreur={!ok ? `Entre ${Math.max(1, minimum)} (effectif actuel) et 150.` : undefined}>
        <Nombre valeur={v} onChange={setV} min={minimum} max={150} />
      </Champ>
    </Dialogue>
  );
}

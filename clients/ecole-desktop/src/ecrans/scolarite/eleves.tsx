import { useMemo, useState, type ReactNode } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { ArrowRightLeft, Download, FileSpreadsheet, Paperclip, Phone, SearchX, Upload, UserPlus, Users } from 'lucide-react';
import { Dialogue, useOuverture } from '../../components/dialogue';
import { Champ, Choix, Depot, Formulaire, Texte } from '../../components/formulaire';
import { Etapes, Onglets } from '../../components/navigation';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Infos, PageHeader, Tableau, Vide } from '../../components/ui';
import { dateCourte } from '../../domain/format';
import {
  actionsScolarite,
  classeDe,
  elevesSimilaires,
  nomComplet,
  scolarite,
  tuteurParTelephone,
  type Eleve,
  type Tuteur,
} from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { Initiales, STATUT_INSCRIPTION, TYPE_INSCRIPTION } from './commun';
import { ONGLETS_FICHE_SUPPLEMENTAIRES } from './ficheOnglets';

// 39. Recherche d'élèves
export function ElevesPage() {
  const etat = useStore(scolarite);
  const naviguer = useNavigate();
  const statutDe = (e: Eleve) => {
    const ins = etat.inscriptions.filter((i) => i.eleveId === e.id).at(-1);
    return ins ? STATUT_INSCRIPTION[ins.statut] : { ton: 'neutre' as const, libelle: 'Non inscrit' };
  };
  return (
    <>
      <PageHeader
        titre="Élèves"
        sousTitre={`${etat.eleves.filter((e) => e.classeId).length} élèves inscrits en 2026-2027`}
        actions={
          <>
            <Bouton icone={Upload} onClick={() => naviguer('/eleves/import')}>
              Importer depuis Excel
            </Bouton>
            <Bouton variante="primaire" icone={UserPlus} onClick={() => naviguer('/eleves/nouveau')}>
              Créer un élève
            </Bouton>
          </>
        }
      />
      <Card>
        <TableauDonnees
          lignes={etat.eleves}
          cle={(e) => e.id}
          recherche={(e) => `${e.nom} ${e.prenoms} ${e.matricule} ${e.identifiant}`}
          placeholder="Nom, prénoms, matricule ou identifiant EL-…"
          filtres={[
            { libelle: 'Classe', options: etat.classes.map((c) => ({ valeur: c.id, libelle: c.nom })), garde: (e, v) => e.classeId === v },
            { libelle: 'Année', options: [{ valeur: '2026-2027', libelle: '2026-2027' }, { valeur: '2025-2026', libelle: '2025-2026' }], garde: (e, v) => etat.inscriptions.some((i) => i.eleveId === e.id && i.annee === v) },
          ]}
          parPage={12}
          onLigne={(e) => naviguer(`/eleves/${e.id}`)}
          colonnes={[
            { cle: 'photo', libelle: '', rendu: (e) => <Initiales nom={nomComplet(e)} /> },
            { cle: 'nom', libelle: 'Nom', rendu: (e) => <strong>{e.nom}</strong> },
            { cle: 'prenoms', libelle: 'Prénoms', rendu: (e) => e.prenoms },
            { cle: 'mat', libelle: 'Matricule', rendu: (e) => <code>{e.matricule}</code> },
            { cle: 'classe', libelle: 'Classe', rendu: (e) => classeDe(etat, e.classeId)?.nom ?? '—' },
            { cle: 'statut', libelle: 'Inscription', rendu: (e) => <Badge ton={statutDe(e).ton}>{statutDe(e).libelle}</Badge> },
          ]}
        />
      </Card>
    </>
  );
}

type OngletFiche = 'etat-civil' | 'tuteurs' | 'pieces' | 'inscriptions' | 'parcours' | string;

// 40. Fiche élève (+ 56 bandeau d'arrivée par transfert)
export function FicheElevePage() {
  const { id } = useParams();
  const etat = useStore(scolarite);
  const naviguer = useNavigate();
  const [onglet, setOnglet] = useState<OngletFiche>('etat-civil');
  const [tuteur, ouvrirTuteur, fermerTuteur] = useOuverture();
  const eleve = etat.eleves.find((e) => e.id === id);
  if (!eleve) return <Vide icone={SearchX} titre="Élève introuvable" />;
  const classe = classeDe(etat, eleve.classeId);
  const inscriptions = etat.inscriptions.filter((i) => i.eleveId === eleve.id);
  const fratrie = etat.eleves.filter((x) => x.id !== eleve.id && x.tuteurs.some((t) => eleve.tuteurs.some((u) => u.telephone === t.telephone)));
  const supplementaires = ONGLETS_FICHE_SUPPLEMENTAIRES;

  const contenu: Record<string, ReactNode> = {
    'etat-civil': (
      <div className="fiche-civil">
        <Initiales nom={nomComplet(eleve)} grand />
        <Infos
          lignes={[
            ['Nom', eleve.nom],
            ['Prénoms', eleve.prenoms],
            ['Né(e) le', `${dateCourte(eleve.naissance)} à ${eleve.lieu}`],
            ['Sexe', eleve.sexe === 'F' ? 'Féminin' : 'Masculin'],
            ['Matricule', <code>{eleve.matricule}</code>],
            ['Identifiant plateforme', <code>{eleve.identifiant}</code>],
            ['Classe', classe?.nom ?? 'Non affecté'],
          ]}
        />
      </div>
    ),
    tuteurs: (
      <>
        <div className="section-head">
          <h3>Tuteurs</h3>
          <Bouton variante="fantome" icone={UserPlus} onClick={() => ouvrirTuteur(true)}>
            Rattacher un tuteur
          </Bouton>
        </div>
        <Tableau
          lignes={eleve.tuteurs}
          vide="Aucun tuteur rattaché."
          colonnes={[
            { cle: 'nom', libelle: 'Nom', rendu: (t) => <strong>{t.nom}</strong> },
            { cle: 'lien', libelle: 'Lien', rendu: (t) => t.lien },
            { cle: 'tel', libelle: 'Téléphone', rendu: (t) => t.telephone },
            { cle: 'urg', libelle: 'Urgence', rendu: (t) => (t.urgence ? <Badge ton="info">Contact d’urgence</Badge> : '') },
          ]}
        />
        {fratrie.length > 0 && (
          <>
            <h3 className="mt">Fratrie détectée</h3>
            <ul className="list">
              {fratrie.map((f) => (
                <li key={f.id}>
                  <Link to={`/eleves/${f.id}`}>{nomComplet(f)}</Link>
                  <span className="muted">{classeDe(etat, f.classeId)?.nom}</span>
                </li>
              ))}
            </ul>
          </>
        )}
      </>
    ),
    pieces: (
      <ul className="list">
        {eleve.pieces.map((p) => (
          <li key={p}>
            <span className="cell-person">
              <Paperclip size={16} aria-hidden /> {p}
            </span>
            <Bouton variante="fantome">Ouvrir</Bouton>
          </li>
        ))}
        <li>
          <span className="muted">Ajouter une pièce (PDF, JPG)</span>
          <Bouton icone={Upload}>Téléverser</Bouton>
        </li>
      </ul>
    ),
    inscriptions: (
      <Tableau
        lignes={inscriptions}
        colonnes={[
          { cle: 'annee', libelle: 'Année', rendu: (i) => i.annee },
          { cle: 'classe', libelle: 'Classe', rendu: (i) => classeDe(etat, i.classeId)?.nom },
          { cle: 'type', libelle: 'Type', rendu: (i) => TYPE_INSCRIPTION[i.type] },
          { cle: 'date', libelle: 'Date', rendu: (i) => dateCourte(i.date) },
          { cle: 'statut', libelle: 'Statut', rendu: (i) => <Badge ton={STATUT_INSCRIPTION[i.statut].ton}>{STATUT_INSCRIPTION[i.statut].libelle}</Badge> },
        ]}
      />
    ),
    parcours: (
      <Tableau
        lignes={[...eleve.parcours, ...(classe ? [{ annee: '2026-2027', ecole: 'CS Les Lauriers Calavi', classe: classe.nom }] : [])]}
        vide="Aucune école précédente."
        colonnes={[
          { cle: 'a', libelle: 'Année', rendu: (p) => p.annee },
          { cle: 'e', libelle: 'École', rendu: (p) => p.ecole },
          { cle: 'c', libelle: 'Classe', rendu: (p) => p.classe },
        ]}
      />
    ),
  };
  for (const s of supplementaires) contenu[s.valeur] = <s.composant eleve={eleve} />;

  return (
    <>
      <PageHeader
        titre={nomComplet(eleve)}
        sousTitre={`${classe?.nom ?? 'Non affecté'} · ${eleve.matricule}`}
        retour="/eleves"
        actions={
          <Bouton icone={ArrowRightLeft} onClick={() => naviguer(`/transferts/nouveau?eleve=${eleve.id}`)}>
            Demander un transfert
          </Bouton>
        }
      />
      {eleve.arriveParTransfert && (
        <p className="callout callout-info">
          Arrivé(e) par transfert depuis <strong>{eleve.arriveParTransfert}</strong> — bulletins et parcours reçus. Les paiements, impayés et sanctions de l’école d’origine ne sont pas transférés.
        </p>
      )}
      <Card>
        <Onglets
          actif={onglet}
          onChange={setOnglet}
          onglets={[
            { valeur: 'etat-civil', libelle: 'État civil' },
            { valeur: 'tuteurs', libelle: 'Tuteurs', compteur: eleve.tuteurs.length },
            { valeur: 'pieces', libelle: 'Pièces jointes', compteur: eleve.pieces.length },
            { valeur: 'inscriptions', libelle: 'Inscriptions' },
            { valeur: 'parcours', libelle: 'Parcours' },
            ...supplementaires.map((s) => ({ valeur: s.valeur, libelle: s.libelle })),
          ]}
        />
        <div className="tab-body">{contenu[onglet]}</div>
      </Card>
      {tuteur && <RattacherTuteur eleve={eleve} fermer={fermerTuteur} />}
    </>
  );
}

// 41. Créer un élève, avec détection des doublons
export function CreerElevePage() {
  const naviguer = useNavigate();
  const [f, setF] = useState({ nom: '', prenoms: '', naissance: '', lieu: '', sexe: 'F' as 'F' | 'M', tuteur: '', lien: 'Père' as Tuteur['lien'], telephone: '+229 01 ' });
  const maj = (k: keyof typeof f) => (v: string) => setF({ ...f, [k]: v });
  const similaires = useMemo(() => elevesSimilaires(f.nom, f.prenoms, f.naissance), [f.nom, f.prenoms, f.naissance]);
  const etat = useStore(scolarite);
  const valide = f.nom.trim() && f.prenoms.trim() && f.naissance && f.lieu.trim();
  return (
    <>
      <PageHeader titre="Créer un élève" retour="/eleves" />
      {similaires.length > 0 && (
        <div className="callout callout-attention">
          <strong>{similaires.length} élève(s) similaire(s) existe(nt) déjà.</strong> Vérifiez avant de créer un doublon :
          <ul>
            {similaires.slice(0, 4).map((e) => (
              <li key={e.id}>
                <Link to={`/eleves/${e.id}`}>{nomComplet(e)}</Link> — né(e) le {dateCourte(e.naissance)}, {classeDe(etat, e.classeId)?.nom ?? 'sans classe'}
              </li>
            ))}
          </ul>
        </div>
      )}
      <div className="grid grid-main">
        <Card titre="État civil">
          <Formulaire>
            <Champ libelle="Nom">
              <Texte valeur={f.nom} onChange={maj('nom')} placeholder="Agbo" />
            </Champ>
            <Champ libelle="Prénoms">
              <Texte valeur={f.prenoms} onChange={maj('prenoms')} placeholder="Sèna" />
            </Champ>
            <Champ libelle="Date de naissance">
              <Texte type="date" valeur={f.naissance} onChange={maj('naissance')} />
            </Champ>
            <Champ libelle="Lieu de naissance">
              <Texte valeur={f.lieu} onChange={maj('lieu')} placeholder="Cotonou" />
            </Champ>
            <Champ libelle="Sexe">
              <Choix valeur={f.sexe} onChange={maj('sexe')} options={[{ valeur: 'F', libelle: 'Féminin' }, { valeur: 'M', libelle: 'Masculin' }]} />
            </Champ>
          </Formulaire>
        </Card>
        <Card titre="Photo">
          <Depot fichier={null} onChange={() => notifier('Photo ajoutée.', 'info')} accepte="image/*" texte="Photo d’identité" />
        </Card>
      </div>
      <Card titre="Tuteur principal">
        <Formulaire colonnes={3}>
          <Champ libelle="Nom complet">
            <Texte valeur={f.tuteur} onChange={maj('tuteur')} />
          </Champ>
          <Champ libelle="Lien">
            <Choix valeur={f.lien} onChange={maj('lien')} options={(['Père', 'Mère', 'Tuteur légal'] as const).map((l) => ({ valeur: l, libelle: l }))} />
          </Champ>
          <Champ libelle="Téléphone">
            <Texte type="tel" valeur={f.telephone} onChange={maj('telephone')} />
          </Champ>
        </Formulaire>
        <div className="wizard-actions">
          <Bouton onClick={() => naviguer('/eleves')}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!valide}
            onClick={() => {
              const id = actionsScolarite.creerEleve({
                nom: f.nom.trim(),
                prenoms: f.prenoms.trim(),
                naissance: f.naissance,
                lieu: f.lieu.trim(),
                sexe: f.sexe,
                classeId: null,
                tuteurs: f.tuteur.trim() ? [{ id: 'nouveau', nom: f.tuteur.trim(), lien: f.lien, telephone: f.telephone, urgence: true }] : [],
                pieces: [],
                parcours: [],
              });
              notifier(`${f.prenoms} ${f.nom} créé(e).`);
              naviguer(`/eleves/${id}`);
            }}
          >
            Créer l’élève
          </Bouton>
        </div>
      </Card>
    </>
  );
}

const ERREURS_IMPORT = [
  { ligne: 14, message: 'Date de naissance invalide : « 31/02/2014 »' },
  { ligne: 37, message: 'Nom manquant' },
  { ligne: 52, message: 'Classe inconnue : « 6eme D »' },
  { ligne: 88, message: 'Téléphone du tuteur invalide : « 97 12 34 »' },
  { ligne: 121, message: 'Doublon dans le fichier (ligne 119)' },
  { ligne: 160, message: 'Sexe attendu : M ou F' },
];

// 42. Importer des élèves depuis Excel
export function ImportElevesPage() {
  const [fichier, setFichier] = useState<string | null>(null);
  const [etape, setEtape] = useState(0);
  return (
    <>
      <PageHeader titre="Importer des élèves depuis Excel" retour="/eleves" />
      <Card>
        <Etapes etapes={['Fichier', 'Rapport']} courante={etape} />
        {etape === 0 ? (
          <>
            <Depot fichier={fichier} onChange={setFichier} accepte=".xlsx,.xls,.csv" texte="Déposez le fichier Excel des élèves" />
            <div className="wizard-actions">
              <Bouton icone={Download}>Télécharger le modèle</Bouton>
              <Bouton
                variante="primaire"
                icone={FileSpreadsheet}
                desactive={!fichier}
                onClick={() => {
                  actionsScolarite.importer(184);
                  setEtape(1);
                }}
              >
                Importer
              </Bouton>
            </div>
          </>
        ) : (
          <>
            <div className="report">
              <Badge ton="bon">184 élèves créés</Badge>
              <Badge ton="critique">6 lignes en erreur</Badge>
            </div>
            <Tableau
              lignes={ERREURS_IMPORT}
              colonnes={[
                { cle: 'l', libelle: 'Ligne', rendu: (e) => e.ligne },
                { cle: 'm', libelle: 'Message', rendu: (e) => e.message },
              ]}
            />
            <div className="wizard-actions">
              <Bouton icone={Download}>Télécharger les lignes en erreur</Bouton>
              <Link className="btn btn-primaire" to="/eleves">
                Voir les élèves
              </Link>
            </div>
          </>
        )}
      </Card>
    </>
  );
}

// 43. Rattacher un tuteur
function RattacherTuteur({ eleve, fermer }: { eleve: Eleve; fermer: () => void }) {
  const [tel, setTel] = useState('');
  const [nom, setNom] = useState('');
  const [lien, setLien] = useState<Tuteur['lien']>('Mère');
  const trouve = tuteurParTelephone(tel);
  const etat = scolarite.lire();
  return (
    <Dialogue
      titre="Rattacher un tuteur"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!trouve && nom.trim().length < 3}
            onClick={() => {
              actionsScolarite.ajouterTuteur(eleve.id, trouve ? { ...trouve.tuteur, lien } : { nom: nom.trim(), lien, telephone: tel, urgence: false });
              notifier('Tuteur rattaché.');
              fermer();
            }}
          >
            Rattacher
          </Bouton>
        </>
      }
    >
      <Champ libelle="Téléphone du tuteur" aide="Essayez le numéro d’un parent existant pour voir la fratrie">
        <div className="input-icon">
          <Phone size={16} aria-hidden />
          <Texte type="tel" valeur={tel} onChange={setTel} placeholder="+229 01 97 12 34 56" />
        </div>
      </Champ>
      {trouve ? (
        <div className="callout callout-info">
          <Users size={16} aria-hidden /> <strong>{trouve.tuteur.nom}</strong> est déjà tuteur de{' '}
          {trouve.enfants.map((e) => `${nomComplet(e)} (${classeDe(etat, e.classeId)?.nom ?? '—'})`).join(', ')} — fratrie.
        </div>
      ) : (
        tel.replace(/\D/g, '').length >= 8 && (
          <Champ libelle="Nom du nouveau tuteur">
            <Texte valeur={nom} onChange={setNom} />
          </Champ>
        )
      )}
      <Champ libelle="Lien avec l’élève">
        <Choix valeur={lien} onChange={setLien} options={(['Père', 'Mère', 'Tuteur légal'] as const).map((l) => ({ valeur: l, libelle: l }))} />
      </Champ>
    </Dialogue>
  );
}

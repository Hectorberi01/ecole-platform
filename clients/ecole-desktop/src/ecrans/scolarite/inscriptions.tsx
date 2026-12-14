import { useMemo, useState } from 'react';
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { ArrowRightLeft, CheckCheck, CheckCircle2, ClipboardPlus, FileWarning, Repeat, SearchX, Send, XCircle } from 'lucide-react';
import { Confirmation, Dialogue, useOuverture } from '../../components/dialogue';
import { Champ, Choix, Formulaire, Texte } from '../../components/formulaire';
import { Frise, Onglets } from '../../components/navigation';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Infos, PageHeader, Vide } from '../../components/ui';
import { dateCourte } from '../../domain/format';
import {
  actionsScolarite,
  ANNUAIRE_ECOLES,
  classeDe,
  ECOLES_DU_GROUPE,
  effectif,
  ELEMENTS_NON_TRANSFERABLES,
  ELEMENTS_TRANSFERABLES,
  erreurMotifReport,
  ETAPES_TRANSFERT,
  nomComplet,
  scolarite,
  type Inscription,
  type Transfert,
} from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { FraisInscription } from '../finance/frais';
import { actionsFinance, finance, grilleDe, type MotifReduction } from '../../demo/finance';
import { CelluleEleve, OngletsRoutes, STATUT_INSCRIPTION, statutTransfert, TYPE_INSCRIPTION } from './commun';
import { MODE_DEMO } from '../../api/client';
import { executer, reussir } from '../../api/http/executer';
import { scolariteHttp } from '../../api/http/synchro/scolarite';
import { transfertsHttp } from '../../api/http/synchro/transferts';

const ONGLETS_INSCRIPTIONS = [
  { chemin: '/inscriptions', libelle: 'Inscriptions' },
  { chemin: '/inscriptions/reinscriptions', libelle: 'Réinscriptions proposées' },
];

// 45. Liste des inscriptions
export function InscriptionsPage() {
  const etat = useStore(scolarite);
  const naviguer = useNavigate();
  const lignes = [...etat.inscriptions].sort((a, b) => b.date.localeCompare(a.date));
  return (
    <>
      <PageHeader
        titre="Inscriptions"
        sousTitre="Année 2026-2027"
        actions={
          <Bouton variante="primaire" icone={ClipboardPlus} onClick={() => naviguer('/inscriptions/nouvelle')}>
            Demander une inscription
          </Bouton>
        }
      />
      <OngletsRoutes onglets={ONGLETS_INSCRIPTIONS} />
      <Card>
        <TableauDonnees
          lignes={lignes}
          cle={(i) => i.id}
          recherche={(i) => {
            const e = etat.eleves.find((x) => x.id === i.eleveId);
            return e ? `${nomComplet(e)} ${e.matricule}` : '';
          }}
          placeholder="Élève ou matricule"
          filtres={[
            { libelle: 'Statut', options: Object.entries(STATUT_INSCRIPTION).map(([v, s]) => ({ valeur: v, libelle: s.libelle })), garde: (i, v) => i.statut === v },
            { libelle: 'Classe', options: etat.classes.map((c) => ({ valeur: c.id, libelle: c.nom })), garde: (i, v) => i.classeId === v },
          ]}
          onLigne={(i) => naviguer(`/inscriptions/${i.id}`)}
          colonnes={[
            { cle: 'date', libelle: 'Date', rendu: (i) => dateCourte(i.date) },
            {
              cle: 'eleve',
              libelle: 'Élève',
              rendu: (i) => {
                return <CelluleEleve eleve={etat.eleves.find((x) => x.id === i.eleveId)} />;
              },
            },
            { cle: 'classe', libelle: 'Classe', rendu: (i) => classeDe(etat, i.classeId)?.nom },
            { cle: 'type', libelle: 'Type', rendu: (i) => TYPE_INSCRIPTION[i.type] },
            {
              cle: 'statut',
              libelle: 'Statut',
              rendu: (i) => (
                <span className="cell-badges">
                  <Badge ton={STATUT_INSCRIPTION[i.statut].ton}>{STATUT_INSCRIPTION[i.statut].libelle}</Badge>
                  {!i.fraisPayes && i.statut !== 'annulee' && <Badge ton="serieux">Frais d’inscription en attente</Badge>}
                </span>
              ),
            },
          ]}
        />
      </Card>
    </>
  );
}

// 44. Demander une inscription
export function DemanderInscriptionPage() {
  const etat = useStore(scolarite);
  const naviguer = useNavigate();
  const [recherche, setRecherche] = useState('');
  const [eleveId, setEleveId] = useState('');
  const [classeId, setClasseId] = useState('');
  const [choisis, setChoisis] = useState<string[]>([]);
  const [motifs, setMotifs] = useState<MotifReduction[]>([]);
  const fin = useStore(finance);
  const candidats = useMemo(() => {
    const t = recherche.trim().toLowerCase();
    if (t.length < 2) return [];
    return etat.eleves.filter((e) => `${e.nom} ${e.prenoms} ${e.matricule}`.toLowerCase().includes(t)).slice(0, 6);
  }, [recherche, etat.eleves]);
  const eleve = etat.eleves.find((e) => e.id === eleveId);
  const anciennes = etat.inscriptions.filter((i) => i.eleveId === eleveId);
  const type: Inscription['type'] = eleve?.arriveParTransfert ? 'transfert' : anciennes.some((i) => i.statut === 'validee') ? 'reinscription' : 'nouvelle';
  const dejaInscrit = anciennes.some((i) => i.annee === '2026-2027' && (i.statut === 'validee' || i.statut === 'demandee'));
  const ouvertes = etat.classes.filter((c) => c.statut === 'ouverte');
  const grille = grilleDe(etat.classes.find((c) => c.id === classeId)?.niveau, fin);
  return (
    <>
      <PageHeader titre="Demander une inscription" retour="/inscriptions" />
      <div className="grid grid-main">
        <Card titre="Élève">
          <Champ libelle="Rechercher l’élève" aide="Nom, prénoms ou matricule. Élève absent ? Créez-le d’abord.">
            <Texte valeur={recherche} onChange={setRecherche} placeholder="Gbaguidi" />
          </Champ>
          <ul className="list">
            {candidats.map((e) => (
              <li key={e.id} className={e.id === eleveId ? 'selected' : ''}>
                <span>
                  <strong>{nomComplet(e)}</strong> <span className="muted">· {e.matricule}</span>
                </span>
                <Bouton variante={e.id === eleveId ? 'primaire' : 'secondaire'} onClick={() => setEleveId(e.id)}>
                  {e.id === eleveId ? 'Choisi' : 'Choisir'}
                </Bouton>
              </li>
            ))}
          </ul>
          <Link to="/eleves/nouveau" className="small">
            Créer un nouvel élève
          </Link>
        </Card>
        <Card titre="Inscription">
          <Formulaire colonnes={1}>
            <Champ libelle="Année scolaire">
              <Choix valeur="2026-2027" onChange={() => undefined} options={[{ valeur: '2026-2027', libelle: '2026-2027' }]} />
            </Champ>
            <Champ libelle="Classe">
              <Choix
                valeur={classeId}
                onChange={setClasseId}
                vide="Choisir une classe…"
                options={ouvertes.map((c) => {
                  const reste = c.capacite - effectif(etat, c.id);
                  return { valeur: c.id, libelle: `${c.nom} — ${reste > 0 ? `${reste} places restantes` : 'complète'}` };
                })}
              />
            </Champ>
            <Champ libelle="Type (déduit)">
              <div className="readonly-field">{eleve ? TYPE_INSCRIPTION[type] : '—'}</div>
            </Champ>
          </Formulaire>
          {dejaInscrit && <p className="callout callout-attention">Cet élève a déjà une inscription active pour 2026-2027.</p>}
          <div className="wizard-actions">
            <Bouton
              variante="primaire"
              icone={Send}
              desactive={!eleve || !classeId || dejaInscrit}
              onClick={() => {
                if (!MODE_DEMO) {
                  void reussir(() => scolariteHttp.demanderInscription(eleveId, classeId), 'Inscription demandée : la place est réservée.').then((ok) => ok && naviguer('/inscriptions'));
                  return;
                }
                actionsScolarite.demanderInscription(eleveId, classeId, type);
                if (grille) actionsFinance.fixerFraisInscription(eleveId, grille, choisis, motifs);
                notifier('Inscription demandée : la place est réservée.');
                naviguer('/inscriptions');
              }}
            >
              Demander l’inscription
            </Bouton>
          </div>
        </Card>
      </div>
      {grille && eleve && (
        <Card titre="Frais de l’année" className="mt">
          <FraisInscription grille={grille} choisis={choisis} onChoisis={setChoisis} motifs={motifs} onMotifs={setMotifs} existantes={fin.reductions.filter((r) => r.eleveId === eleveId)} />
        </Card>
      )}
    </>
  );
}

// 46. Détail d'une inscription
export function InscriptionDetailPage() {
  const { id } = useParams();
  const etat = useStore(scolarite);
  const [annulation, ouvrirAnnulation, fermerAnnulation] = useOuverture();
  const [changement, ouvrirChangement, fermerChangement] = useOuverture();
  const ins = etat.inscriptions.find((i) => i.id === id);
  if (!ins) return <Vide icone={SearchX} titre="Inscription introuvable" />;
  const eleve = etat.eleves.find((e) => e.id === ins.eleveId)!;
  const actif = ins.statut === 'demandee' || ins.statut === 'validee';
  return (
    <>
      <PageHeader
        titre={`Inscription de ${nomComplet(eleve)}`}
        sousTitre={`${ins.annee} · ${classeDe(etat, ins.classeId)?.nom}`}
        retour="/inscriptions"
        actions={
          <>
            {actif && (
              <Bouton icone={Repeat} onClick={() => ouvrirChangement(true)}>
                Changer de classe
              </Bouton>
            )}
            {actif && (
              <Bouton variante="danger" icone={XCircle} onClick={() => ouvrirAnnulation(true)}>
                Annuler
              </Bouton>
            )}
            {ins.statut === 'demandee' && (
              <Bouton
                variante="primaire"
                icone={CheckCircle2}
                onClick={() => {
                  if (!MODE_DEMO) return void executer(() => scolariteHttp.validerInscription(ins.id), 'Inscription validée : l’échéancier est créé en finance.');
                  actionsScolarite.validerInscription(ins.id);
                  notifier('Inscription validée.');
                }}
              >
                Valider
              </Bouton>
            )}
          </>
        }
      />
      <Card>
        <Infos
          lignes={[
            ['Élève', <Link to={`/eleves/${eleve.id}`}>{nomComplet(eleve)}</Link>],
            ['Matricule', <code>{eleve.matricule}</code>],
            ['Classe', classeDe(etat, ins.classeId)?.nom],
            ['Type', TYPE_INSCRIPTION[ins.type]],
            ['Date de la demande', dateCourte(ins.date)],
            ['Statut', <Badge ton={STATUT_INSCRIPTION[ins.statut].ton}>{STATUT_INSCRIPTION[ins.statut].libelle}</Badge>],
            ['Frais d’inscription', ins.fraisPayes ? <Badge ton="bon">Payés</Badge> : <Badge ton="serieux">En attente</Badge>],
            ...(ins.motif ? ([['Motif d’annulation', ins.motif]] as Array<[string, string]>) : []),
          ]}
        />
        {!ins.fraisPayes && ins.statut === 'demandee' && <p className="callout callout-attention">La validation est possible, mais les frais d’inscription restent dus à la caisse.</p>}
      </Card>
      {annulation && (
        <Confirmation
          titre="Annuler l’inscription"
          message="La place réservée sera libérée."
          motif="obligatoire"
          libelleAction="Annuler l’inscription"
          danger
          fermer={fermerAnnulation}
          confirmer={(m) => {
            if (!MODE_DEMO) return void executer(() => scolariteHttp.annulerInscription(ins.id, m), 'Inscription annulée.');
            actionsScolarite.annulerInscription(ins.id, m);
            notifier('Inscription annulée.');
          }}
        />
      )}
      {changement && <ChangerClasse ins={ins} fermer={fermerChangement} />}
    </>
  );
}

function ChangerClasse({ ins, fermer }: { ins: Inscription; fermer: () => void }) {
  const etat = scolarite.lire();
  const actuelle = classeDe(etat, ins.classeId)!;
  const [classeId, setClasseId] = useState('');
  const options = etat.classes.filter((c) => c.niveau === actuelle.niveau && c.id !== actuelle.id && c.statut === 'ouverte');
  return (
    <Dialogue
      titre="Changer de classe"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!classeId}
            onClick={() => {
              if (!MODE_DEMO) {
                notifier('Le changement de classe n’est pas encore proposé par le serveur.', 'critique');
                return;
              }
              actionsScolarite.changerClasse(ins.id, classeId);
              notifier('Classe modifiée.');
              fermer();
            }}
          >
            Changer
          </Bouton>
        </>
      }
    >
      <Champ libelle={`Nouvelle classe (niveau ${actuelle.niveau})`}>
        <Choix
          valeur={classeId}
          onChange={setClasseId}
          vide={options.length ? 'Choisir…' : 'Aucune autre classe de ce niveau'}
          options={options.map((c) => ({ valeur: c.id, libelle: `${c.nom} — ${c.capacite - effectif(etat, c.id)} places` }))}
        />
      </Champ>
    </Dialogue>
  );
}

// 47. Réinscriptions proposées après le conseil de classe
export function ReinscriptionsPage({ retour }: { retour?: string }) {
  const etat = useStore(scolarite);
  const [choisis, setChoisis] = useState<Set<string>>(new Set());
  const lignes = etat.propositions.filter((p) => !p.confirmee);
  const confirmer = (ids: string[]) => {
    actionsScolarite.confirmerPropositions(ids);
    setChoisis(new Set());
    notifier(`${ids.length} réinscription(s) confirmée(s) pour 2027-2028.`);
  };
  return (
    <>
      <PageHeader
        titre="Réinscriptions proposées"
        sousTitre="Décisions des conseils de classe, à confirmer pour 2027-2028"
        retour={retour}
        actions={
          <Bouton variante="primaire" icone={CheckCheck} desactive={lignes.length === 0} onClick={() => confirmer(lignes.map((l) => l.eleveId))}>
            Tout confirmer ({lignes.length})
          </Bouton>
        }
      />
      {!retour && <OngletsRoutes onglets={ONGLETS_INSCRIPTIONS} />}
      <Card>
        <TableauDonnees
          lignes={lignes}
          cle={(p) => p.eleveId}
          selection={{ choisis, changer: setChoisis }}
          actionsSelection={
            <Bouton variante="primaire" onClick={() => confirmer([...choisis])}>
              Confirmer la sélection
            </Bouton>
          }
          vide="Toutes les propositions sont confirmées."
          colonnes={[
            { cle: 'eleve', libelle: 'Élève', rendu: (p) => <CelluleEleve eleve={etat.eleves.find((e) => e.id === p.eleveId)} /> },
            { cle: 'classe', libelle: 'Classe actuelle', rendu: (p) => classeDe(etat, etat.eleves.find((e) => e.id === p.eleveId)!.classeId)?.nom },
            { cle: 'dec', libelle: 'Décision', rendu: (p) => (p.decision === 'passage' ? <Badge ton="bon">Passage</Badge> : <Badge ton="attention">Redoublement</Badge>) },
            { cle: 'prop', libelle: 'Niveau proposé', rendu: (p) => p.classeProposee },
          ]}
        />
      </Card>
    </>
  );
}

// 48-52. Transferts


export function TransfertsPage() {
  const etat = useStore(scolarite);
  const naviguer = useNavigate();
  const [sens, setSens] = useState<'sortant' | 'entrant'>('sortant');
  const lignes = etat.transferts.filter((t) => t.sens === sens);
  return (
    <>
      <PageHeader
        titre="Transferts"
        actions={
          // Mode http : le transfert est demandé par le parent, depuis son application.
          MODE_DEMO && (
            <Bouton variante="primaire" icone={ArrowRightLeft} onClick={() => naviguer('/transferts/nouveau')}>
              Demander un transfert
            </Bouton>
          )
        }
      />
      <Onglets
        actif={sens}
        onChange={setSens}
        onglets={[
          { valeur: 'sortant', libelle: 'Sortants', compteur: etat.transferts.filter((t) => t.sens === 'sortant').length },
          { valeur: 'entrant', libelle: 'Entrants', compteur: etat.transferts.filter((t) => t.sens === 'entrant').length },
        ]}
      />
      <Card>
        <TableauDonnees
          lignes={lignes}
          cle={(t) => t.id}
          recherche={(t) => `${t.eleveNom} ${t.ecoleAutre}`}
          onLigne={(t) => naviguer(`/transferts/${t.id}`)}
          colonnes={[
            { cle: 'eleve', libelle: 'Élève', rendu: (t) => (
              <CelluleEleve eleve={etat.eleves.find((e) => e.id === t.eleveId)}>
                <strong>{t.eleveNom}</strong>
              </CelluleEleve>
            ),
            },
            { cle: 'ecole', libelle: sens === 'sortant' ? 'École d’accueil' : 'École d’origine', rendu: (t) => t.ecoleAutre },
            { cle: 'classe', libelle: 'Classe souhaitée', rendu: (t) => t.classeSouhaitee },
            { cle: 'date', libelle: 'Demandé le', rendu: (t) => dateCourte(t.date) },
            { cle: 'statut', libelle: 'Statut', rendu: (t) => <Badge ton={statutTransfert(t).ton}>{statutTransfert(t).libelle}</Badge> },
          ]}
        />
      </Card>
    </>
  );
}

const ANNUAIRE = ANNUAIRE_ECOLES;
const GROUPE = ECOLES_DU_GROUPE;

// 50. Demander un transfert
export function DemanderTransfertPage() {
  const etat = useStore(scolarite);
  const naviguer = useNavigate();
  const [params] = useSearchParams();
  const [eleveId, setEleveId] = useState(params.get('eleve') ?? '');
  const [recherche, setRecherche] = useState('');
  const [ecole, setEcole] = useState('');
  const [classe, setClasse] = useState('');
  const eleve = etat.eleves.find((e) => e.id === eleveId);
  const candidats = recherche.trim().length >= 2 ? etat.eleves.filter((e) => `${e.nom} ${e.prenoms}`.toLowerCase().includes(recherche.toLowerCase())).slice(0, 5) : [];
  const ecoles = ANNUAIRE.filter((e) => e.toLowerCase().includes(ecole.toLowerCase()));
  const memeGroupe = GROUPE.includes(ecole);
  return (
    <>
      <PageHeader titre="Demander un transfert" retour="/transferts" />
      <Card>
        <Formulaire>
          <Champ libelle="Élève" large>
            {eleve ? (
              <div className="readonly-field">
                {nomComplet(eleve)} · {classeDe(etat, eleve.classeId)?.nom}{' '}
                <button className="link" onClick={() => setEleveId('')}>
                  changer
                </button>
              </div>
            ) : (
              <>
                <Texte valeur={recherche} onChange={setRecherche} placeholder="Nom de l’élève" />
                <div className="suggestions">
                  {candidats.map((e) => (
                    <button key={e.id} onClick={() => setEleveId(e.id)}>
                      {nomComplet(e)} · {classeDe(etat, e.classeId)?.nom}
                    </button>
                  ))}
                </div>
              </>
            )}
          </Champ>
          <Champ libelle="École d’accueil" aide="Recherche dans l’annuaire de la plateforme">
            <Texte valeur={ecole} onChange={setEcole} placeholder="Nom de l’école" />
            {ecole && !ANNUAIRE.includes(ecole) && (
              <div className="suggestions">
                {ecoles.map((e) => (
                  <button key={e} onClick={() => setEcole(e)}>
                    {e}
                  </button>
                ))}
              </div>
            )}
          </Champ>
          <Champ libelle="Classe souhaitée">
            <Texte valeur={classe} onChange={setClasse} placeholder={eleve ? classeDe(etat, eleve.classeId)?.niveau : '4e'} />
          </Champ>
        </Formulaire>
        {memeGroupe && <p className="callout callout-info">Même groupe scolaire : le consentement du parent est automatique.</p>}
        <div className="wizard-actions">
          <Bouton
            variante="primaire"
            desactive={!eleve || !ANNUAIRE.includes(ecole) || !classe}
            onClick={() => {
              actionsScolarite.demanderTransfert(eleveId, ecole, classe, memeGroupe);
              notifier(memeGroupe ? 'Transfert demandé et consenti.' : 'Transfert demandé : le parent doit consentir.');
              naviguer('/transferts');
            }}
          >
            Demander le transfert
          </Bouton>
        </div>
      </Card>
    </>
  );
}

// 49, 51, 52. Détail d'un transfert
export function TransfertDetailPage() {
  const { id } = useParams();
  const etat = useStore(scolarite);
  const [refus, ouvrirRefus, fermerRefus] = useOuverture();
  const [report, ouvrirReport, fermerReport] = useOuverture();
  const [acceptation, ouvrirAcceptation, fermerAcceptation] = useOuverture();
  const t = etat.transferts.find((x) => x.id === id);
  if (!t) return <Vide icone={SearchX} titre="Transfert introuvable" />;
  const s = statutTransfert(t);
  const actionsPossibles = !t.annule;
  return (
    <>
      <PageHeader
        titre={`Transfert de ${t.eleveNom}`}
        sousTitre={t.sens === 'sortant' ? `Vers ${t.ecoleAutre}` : `Depuis ${t.ecoleAutre}`}
        retour="/transferts"
        actions={
          actionsPossibles && (
            <>
              {t.sens === 'entrant' && t.etape === 1 && (
                <>
                  <Bouton variante="danger" onClick={() => ouvrirRefus(true)}>
                    Refuser
                  </Bouton>
                  <Bouton variante="primaire" onClick={() => ouvrirAcceptation(true)}>
                    Accepter
                  </Bouton>
                </>
              )}
              {t.sens === 'sortant' && t.etape === 2 && (
                <>
                  <Bouton icone={FileWarning} onClick={() => ouvrirReport(true)}>
                    Différer la libération
                  </Bouton>
                  <Bouton
                    variante="primaire"
                    onClick={() => {
                      if (!MODE_DEMO) return void reussir(() => transfertsHttp.liberer(t.id), 'Élève libéré, dossier transféré.');
                      actionsScolarite.avancerTransfert(t.id, 5);
                      notifier('Élève libéré, dossier transféré.');
                    }}
                  >
                    Libérer l’élève
                  </Bouton>
                </>
              )}
              {MODE_DEMO && t.sens === 'entrant' && t.etape === 5 && (
                <Bouton
                  variante="primaire"
                  onClick={() => {
                    actionsScolarite.avancerTransfert(t.id, 6);
                    notifier(`${t.eleveNom} accueilli(e).`);
                  }}
                >
                  Accueillir l’élève
                </Bouton>
              )}
            </>
          )
        }
      />
      <div className="grid grid-main">
        <Card titre="Étapes" action={<Badge ton={s.ton}>{s.libelle}</Badge>}>
          <Frise
            annule={!!t.annule}
            atteinte={t.etape}
            etapes={ETAPES_TRANSFERT.map((e, i) => ({
              libelle: e,
              date: i === 0 ? dateCourte(t.date) : undefined,
              note: i === 1 && t.memeGroupe ? 'Automatique (même groupe)' : i === 1 && t.demandePar === 'parent' ? 'Demandé par le parent' : i === 3 && t.differe ? `Différé : ${t.differe}` : undefined,
            }))}
          />
          {t.annule && <p className="callout callout-critique">Annulé : {t.annule}</p>}
          {t.differe && <p className="callout callout-attention">Libération différée (motif visible par le parent) : {t.differe}</p>}
          {t.sens === 'sortant' && t.etape === 0 && <p className="callout callout-info">En attente du consentement du parent dans l’application.</p>}
          {t.sens === 'sortant' && t.etape === 1 && <p className="callout callout-info">En attente de l’acceptation par {t.ecoleAutre}.</p>}
        </Card>
        <Card titre="Dossier">
          <h3 className="small-title">Transférés</h3>
          <ul className="list">
            {ELEMENTS_TRANSFERABLES.map((e) => (
              <li key={e}>
                {e} <Badge ton="bon">Inclus</Badge>
              </li>
            ))}
          </ul>
          <h3 className="small-title mt">Non transférables</h3>
          <ul className="list list-muted">
            {ELEMENTS_NON_TRANSFERABLES.map((e) => (
              <li key={e}>{e}</li>
            ))}
          </ul>
          {t.eleveId && t.sens === 'entrant' && t.etape === 6 && (
            <Link className="btn btn-secondaire mt" to={`/eleves/${t.eleveId}`}>
              Ouvrir la fiche
            </Link>
          )}
        </Card>
      </div>
      {refus && (
        <Confirmation
          titre="Refuser le transfert"
          message="Le motif est visible du parent dans l’application."
          motif="obligatoire"
          libelleAction="Refuser"
          danger
          fermer={fermerRefus}
          confirmer={(m) => {
            if (!MODE_DEMO) return void reussir(() => transfertsHttp.refuser(t.id, m), 'Transfert refusé, le parent est prévenu.');
            actionsScolarite.refuserTransfert(t.id, m);
            notifier('Transfert refusé.');
          }}
        />
      )}
      {report && (
        <Confirmation
          titre="Différer la libération"
          message="Le motif est visible du parent dans l’application. Il ne doit contenir aucun chiffre ni montant."
          motif="obligatoire"
          validerMotif={erreurMotifReport}
          libelleAction="Différer"
          fermer={fermerReport}
          confirmer={(m) => {
            if (!MODE_DEMO) return void reussir(() => transfertsHttp.differer(t.id, m), 'Libération différée.');
            actionsScolarite.differerTransfert(t.id, m);
            notifier('Libération différée.');
          }}
        />
      )}
      {acceptation && <AccepterTransfert t={t} fermer={fermerAcceptation} />}
    </>
  );
}

function AccepterTransfert({ t, fermer }: { t: Transfert; fermer: () => void }) {
  const etat = scolarite.lire();
  const [classeId, setClasseId] = useState('');
  const options = etat.classes.filter((c) => c.statut === 'ouverte' && c.niveau.toLowerCase().startsWith(t.classeSouhaitee.toLowerCase().slice(0, 2)));
  return (
    <Dialogue
      titre="Accepter le transfert"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!classeId}
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => transfertsHttp.accepter(t.id, classeId), 'Transfert accepté : l’école d’origine doit libérer l’élève.').then((ok) => ok && fermer());
              actionsScolarite.avancerTransfert(t.id, 2);
              notifier('Transfert accepté : l’école d’origine doit libérer l’élève.');
              fermer();
            }}
          >
            Accepter
          </Bouton>
        </>
      }
    >
      <p>
        {t.classeSouhaitee ? (
          <>
            {t.eleveNom} demande une place en <strong>{t.classeSouhaitee}</strong>.
          </>
        ) : (
          <>Choisissez la classe qui accueillera l’élève venant de {t.ecoleAutre}.</>
        )}
      </p>
      <Champ libelle="Classe d’accueil">
        <Choix
          valeur={classeId}
          onChange={setClasseId}
          vide="Choisir…"
          options={options.map((c) => {
            const reste = c.capacite - effectif(etat, c.id);
            return { valeur: c.id, libelle: `${c.nom} — ${reste} places` };
          })}
        />
      </Champ>
    </Dialogue>
  );
}

import { useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { Archive, Ban, CreditCard, RefreshCw, FilePlus2, Lock, Printer, SearchX, Stamp, Trophy, UserPlus } from 'lucide-react';
import { MODE_DEMO } from '../../api/client';
import { reussir } from '../../api/http/executer';
import { administratifHttp } from '../../api/http/synchro/administratif';
import { Confirmation, Dialogue, useOuverture } from '../../components/dialogue';
import { EnteteEcole, Feuille, QrVerification } from '../../components/document';
import { Champ, Choix, Formulaire, Nombre, Texte, Zone } from '../../components/formulaire';
import { Frise, Onglets } from '../../components/navigation';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, PageHeader, Tableau, Vide, type Ton } from '../../components/ui';
import { AUJOURDHUI, dateCourte } from '../../domain/format';
import { actionsAdministratif, administratif, carteEleve, MOTIFS_REIMPRESSION, MOTIFS_REVOCATION, TYPES_DOCUMENT, type DemandeDocument, type SessionExamen, type TypeDocument } from '../../demo/administratif';
import { classeDe, nomComplet, scolarite, type Eleve } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import type { Route } from '../registre';
import { CelluleEleve, PhotoEleve } from '../scolarite/commun';

const eleve = (id: string) => scolarite.lire().eleves.find((e) => e.id === id)!;
const STATUT_DEMANDE: Record<DemandeDocument['statut'], { ton: Ton; libelle: string }> = {
  demandee: { ton: 'attention', libelle: 'À délivrer' },
  delivree: { ton: 'bon', libelle: 'Délivré' },
  refusee: { ton: 'neutre', libelle: 'Refusé' },
};

// 125-129. Documents
export function DocumentsPage() {
  const adm = useStore(administratif);
  const sco = useStore(scolarite);
  const naviguer = useNavigate();
  const [onglet, setOnglet] = useState<'demandes' | 'registre'>('demandes');
  const [demande, ouvrirDemande, fermerDemande] = useOuverture();
  const [annulation, ouvrirAnnulation, fermerAnnulation] = useOuverture<string>();
  return (
    <>
      <PageHeader
        titre="Documents"
        actions={
          <Bouton variante="primaire" icone={FilePlus2} onClick={() => ouvrirDemande(true)}>
            Demander un document
          </Bouton>
        }
      />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'demandes', libelle: 'Demandes', compteur: adm.demandes.filter((d) => d.statut === 'demandee').length },
          { valeur: 'registre', libelle: 'Registre des documents délivrés' },
        ]}
      />
      {onglet === 'demandes' ? (
        <Card>
          <TableauDonnees
            lignes={adm.demandes}
            cle={(d) => d.id}
            recherche={(d) => nomComplet(eleve(d.eleveId))}
            filtres={[{ libelle: 'Statut', options: Object.entries(STATUT_DEMANDE).map(([v, s]) => ({ valeur: v, libelle: s.libelle })), garde: (d, v) => d.statut === v }]}
            onLigne={(d) => d.statut === 'demandee' && naviguer(`/documents/${d.id}`)}
            colonnes={[
              { cle: 'd', libelle: 'Date', rendu: (d) => dateCourte(d.date) },
              { cle: 'e', libelle: 'Élève', rendu: (d) => <CelluleEleve eleve={eleve(d.eleveId)} /> },
              { cle: 'c', libelle: 'Classe', rendu: (d) => classeDe(sco, eleve(d.eleveId).classeId)?.nom },
              { cle: 't', libelle: 'Type', rendu: (d) => d.type },
              { cle: 'p', libelle: 'Demandeur', rendu: (d) => d.demandeur },
              {
                cle: 's',
                libelle: 'Statut',
                rendu: (d) => (
                  <span>
                    <Badge ton={STATUT_DEMANDE[d.statut].ton}>{STATUT_DEMANDE[d.statut].libelle}</Badge>
                    {d.motifRefus && <div className="small muted">{d.motifRefus}</div>}
                  </span>
                ),
              },
            ]}
          />
        </Card>
      ) : (
        <Card>
          <TableauDonnees
            lignes={adm.registre}
            cle={(d) => d.numero}
            recherche={(d) => `${d.numero} ${nomComplet(eleve(d.eleveId))}`}
            filtres={[{ libelle: 'Type', options: TYPES_DOCUMENT.map((t) => ({ valeur: t, libelle: t })), garde: (d, v) => d.type === v }]}
            colonnes={[
              { cle: 'n', libelle: 'Numéro', rendu: (d) => <code>{d.numero}</code> },
              { cle: 't', libelle: 'Type', rendu: (d) => d.type },
              { cle: 'e', libelle: 'Élève', rendu: (d) => <CelluleEleve eleve={eleve(d.eleveId)} /> },
              { cle: 'd', libelle: 'Date', rendu: (d) => dateCourte(d.date) },
              { cle: 's', libelle: 'Statut', rendu: (d) => (d.statut === 'valide' ? <Badge ton="bon">Valide</Badge> : <Badge ton="critique">{`Annulé — ${d.motifAnnulation}`}</Badge>) },
              {
                cle: 'a',
                libelle: '',
                align: 'droite',
                rendu: (d) =>
                  d.statut === 'valide' && (
                    <Bouton variante="fantome" icone={Ban} onClick={() => ouvrirAnnulation(d.numero)}>
                      Annuler
                    </Bouton>
                  ),
              },
            ]}
          />
        </Card>
      )}
      {demande && <DemanderDocument fermer={fermerDemande} />}
      {annulation && (
        <Confirmation
          titre={`Annuler ${annulation}`}
          message="Le QR code du document affichera « Annulé » lors d’une vérification."
          motif="obligatoire"
          libelleAction="Annuler le document"
          danger
          fermer={fermerAnnulation}
          confirmer={(m) => {
            if (!MODE_DEMO) return void reussir(() => administratifHttp.annuler(annulation, m), 'Document annulé.');
            actionsAdministratif.annulerDocument(annulation, m);
            notifier('Document annulé.');
          }}
        />
      )}
    </>
  );
}

// 126. Demander un document (secrétariat)
function DemanderDocument({ fermer }: { fermer: () => void }) {
  const sco = scolarite.lire();
  const [q, setQ] = useState('');
  const [eleveId, setEleveId] = useState('');
  const [type, setType] = useState<TypeDocument>('Certificat de scolarité');
  const [motif, setMotif] = useState('');
  const res = q.trim().length >= 2 ? sco.eleves.filter((e) => `${e.nom} ${e.prenoms} ${e.matricule}`.toLowerCase().includes(q.toLowerCase())).slice(0, 5) : [];
  return (
    <Dialogue
      titre="Demander un document"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!eleveId}
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => administratifHttp.demander(eleveId, type), 'Demande enregistrée.').then((ok) => ok && fermer());
              actionsAdministratif.demander({ eleveId, type, demandeur: 'Secrétariat', motif });
              notifier('Demande enregistrée.');
              fermer();
            }}
          >
            Enregistrer
          </Bouton>
        </>
      }
    >
      <Champ libelle="Élève">
        {eleveId ? (
          <div className="readonly-field">
            {nomComplet(eleve(eleveId))}{' '}
            <button className="link" onClick={() => setEleveId('')}>
              changer
            </button>
          </div>
        ) : (
          <>
            <Texte valeur={q} onChange={setQ} placeholder="Nom ou matricule" />
            <div className="suggestions">
              {res.map((e) => (
                <button key={e.id} onClick={() => setEleveId(e.id)}>
                  {nomComplet(e)} · {classeDe(sco, e.classeId)?.nom}
                </button>
              ))}
            </div>
          </>
        )}
      </Champ>
      <Champ libelle="Type de document">
        <Choix valeur={type} onChange={setType} options={TYPES_DOCUMENT.map((t) => ({ valeur: t, libelle: t }))} />
      </Champ>
      <Champ libelle="Motif">
        <Zone valeur={motif} onChange={setMotif} lignes={2} />
      </Champ>
    </Dialogue>
  );
}

export function CorpsDocument({ type, e, numero }: { type: TypeDocument; e: Eleve; numero: string }) {
  const sco = scolarite.lire();
  const classe = classeDe(sco, e.classeId)?.nom ?? '—';
  const texte: Record<TypeDocument, string> = {
    'Certificat de scolarité': `Le directeur du Complexe scolaire Les Lauriers certifie que l’élève ${nomComplet(e)}, né(e) le ${dateCourte(e.naissance)} à ${e.lieu}, matricule ${e.matricule}, est régulièrement inscrit(e) en classe de ${classe} pour l’année scolaire 2026-2027.`,
    'Attestation de fréquentation': `Nous attestons que ${nomComplet(e)}, matricule ${e.matricule}, fréquente assidûment la classe de ${classe} depuis le 14/09/2026.`,
    'Certificat de radiation': `L’élève ${nomComplet(e)}, matricule ${e.matricule}, est radié(e) des effectifs de l’établissement à compter du ${dateCourte(AUJOURDHUI)}, libre de tout engagement.`,
    'Duplicata de carte': `Duplicata de la carte d’élève de ${nomComplet(e)}, classe de ${classe}, délivré suite à une déclaration de perte.`,
    'Relevé de notes': `Relevé des notes du 1er trimestre de ${nomComplet(e)}, classe de ${classe}.`,
  };
  return (
    <Feuille>
      <EnteteEcole ecole="Complexe scolaire Les Lauriers — Abomey-Calavi" sousTitre="Autorisation n° 2014/0412/MEMP" />
      <h3>{type.toUpperCase()}</h3>
      <p className="small">N° {numero}</p>
      <p className="doc-text">{texte[type]}</p>
      <p className="doc-text">En foi de quoi, le présent document lui est délivré pour servir et valoir ce que de droit.</p>
      <div className="paper-foot">
        <div className="small">
          Fait à Abomey-Calavi, le {dateCourte(AUJOURDHUI)}
          <br />
          <br />
          Le directeur
        </div>
        <QrVerification valeur={numero} />
      </div>
    </Feuille>
  );
}

// 128. Délivrer un document
export function DelivrerDocumentPage() {
  const { id } = useParams();
  const adm = useStore(administratif);
  const naviguer = useNavigate();
  const [refus, ouvrirRefus, fermerRefus] = useOuverture();
  const d = adm.demandes.find((x) => x.id === id);
  if (!d) return <Vide icone={SearchX} titre="Demande introuvable" />;
  const prochain = `DOC-2026-${String(153 + adm.registre.length).padStart(6, '0')}`;
  return (
    <>
      <PageHeader
        titre={`Délivrer : ${d.type}`}
        sousTitre={`${nomComplet(eleve(d.eleveId))} · demandé par ${d.demandeur.toLowerCase()} le ${dateCourte(d.date)}${d.motif ? ` · ${d.motif}` : ''}`}
        retour="/documents"
        actions={
          <>
            {d.statut === 'demandee' && (
              <Bouton variante="danger" icone={Ban} onClick={() => ouvrirRefus(true)}>
                Refuser
              </Bouton>
            )}
            <Bouton
              variante="primaire"
              icone={Stamp}
              desactive={d.statut !== 'demandee'}
              onClick={() => {
                if (!MODE_DEMO)
                  return void reussir(async () => {
                    const n = await administratifHttp.delivrer(d.id);
                    notifier(`Document ${n} délivré, disponible dans l’application du parent.`);
                  }).then((ok) => ok && naviguer('/documents'));
                const n = actionsAdministratif.delivrer(d.id);
                notifier(`Document ${n} délivré, disponible dans l’application du parent.`);
                naviguer('/documents');
              }}
            >
              Délivrer
            </Bouton>
          </>
        }
      />
      {d.statut === 'refusee' && <p className="callout callout-critique">Demande refusée : {d.motifRefus}</p>}
      <CorpsDocument type={d.type} e={eleve(d.eleveId)} numero={d.numero ?? prochain} />
      {refus && (
        <Confirmation
          titre={`Refuser la demande de ${d.type.toLowerCase()} ?`}
          message={d.demandeur === 'Secrétariat' ? 'La demande est close sans document.' : `Le motif est affiché au ${d.demandeur === 'Parent' ? 'parent' : 'élève'} dans l’application.`}
          motif="obligatoire"
          libelleAction="Refuser la demande"
          danger
          fermer={fermerRefus}
          confirmer={(m) => {
            if (!MODE_DEMO) return void reussir(() => administratifHttp.refuser(d.id, m), 'Demande refusée.').then((ok) => ok && naviguer('/documents'));
            actionsAdministratif.refuserDemande(d.id, m);
            notifier('Demande refusée.', 'info');
            naviguer('/documents');
          }}
        />
      )}
    </>
  );
}

// 131-132. Cartes d'élève
export function CartesPage() {
  const [onglet, setOnglet] = useState<'classes' | 'eleves'>('classes');
  return (
    <>
      <PageHeader titre="Cartes d’élève" sousTitre="Une carte par élève et par année · 2026-2027" />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'classes', libelle: 'Émission par classe' },
          { valeur: 'eleves', libelle: 'Cartes des élèves' },
        ]}
      />
      {onglet === 'classes' ? <CartesParClasse /> : <CartesParEleve />}
    </>
  );
}

function CartesParClasse() {
  const adm = useStore(administratif);
  const sco = useStore(scolarite);
  const [choisis, setChoisis] = useState<Set<string>>(new Set());
  const [apercu, ouvrirApercu, fermerApercu] = useOuverture<string>();
  return (
    <>
      <Card>
        <TableauDonnees
          lignes={sco.classes}
          cle={(c) => c.id}
          selection={{ choisis, changer: setChoisis }}
          actionsSelection={
            <Bouton
              variante="primaire"
              icone={CreditCard}
              onClick={() => {
                if (!MODE_DEMO)
                  return void reussir(async () => {
                    const sansPhoto = await administratifHttp.emettreCartes([...choisis]);
                    notifier(sansPhoto ? `Cartes émises. ${sansPhoto} élève(s) sans photo n’ont pas de carte : ajoutez leur photo depuis leur fiche.` : `Cartes émises pour ${choisis.size} classe(s), prêtes à imprimer.`, sansPhoto ? 'critique' : undefined);
                  }).then((ok) => ok && setChoisis(new Set()));
                actionsAdministratif.emettreCartes([...choisis]);
                notifier(`Cartes émises pour ${choisis.size} classe(s), prêtes à imprimer.`);
                setChoisis(new Set());
              }}
            >
              Émettre les cartes
            </Bouton>
          }
          parPage={12}
          colonnes={[
            { cle: 'c', libelle: 'Classe', rendu: (c) => <strong>{c.nom}</strong> },
            { cle: 'e', libelle: 'Élèves', align: 'droite', rendu: (c) => sco.eleves.filter((e) => e.classeId === c.id).length },
            { cle: 's', libelle: 'Cartes', rendu: (c) => (adm.cartesEmises[c.id] ? <Badge ton="bon">Émises</Badge> : <Badge ton="attention">À émettre</Badge>) },
            {
              cle: 'a',
              libelle: '',
              align: 'droite',
              rendu: (c) => {
                const premier = sco.eleves.find((e) => e.classeId === c.id);
                return premier ? (
                  <Bouton variante="fantome" onClick={() => ouvrirApercu(premier.id)}>
                    Aperçu
                  </Bouton>
                ) : null;
              },
            },
          ]}
        />
      </Card>
      {apercu && <ApercuCarte eleveId={apercu} fermer={fermerApercu} />}
    </>
  );
}

function ApercuCarte({ eleveId, fermer }: { eleveId: string; fermer: () => void }) {
  return (
    <Dialogue
      titre="Aperçu de la carte d’élève"
      fermer={fermer}
      large
      actions={
        <Bouton variante="primaire" icone={Printer} onClick={() => window.print()}>
          Imprimer
        </Bouton>
      }
    >
      <CarteEleve e={eleve(eleveId)} />
    </Dialogue>
  );
}

// 180. Réimprimer ou révoquer la carte d'un élève
function CartesParEleve() {
  const adm = useStore(administratif);
  const sco = useStore(scolarite);
  const [apercu, ouvrirApercu, fermerApercu] = useOuverture<string>();
  const [action, ouvrirAction, fermerAction] = useOuverture<{ eleveId: string; type: 'reimpression' | 'revocation' }>();
  const lignes = sco.eleves.flatMap((e) => {
    const c = carteEleve(e.id, adm);
    return c ? [{ eleve: e, carte: c }] : [];
  });
  return (
    <>
      <Card>
        <TableauDonnees
          lignes={lignes}
          cle={(l) => l.eleve.id}
          recherche={(l) => `${nomComplet(l.eleve)} ${l.eleve.matricule} ${l.carte.numero}`}
          filtres={[
            { libelle: 'Statut', options: [{ valeur: 'active', libelle: 'Active' }, { valeur: 'revoquee', libelle: 'Révoquée' }, { valeur: 'remplacee', libelle: 'Réimprimée' }], garde: (l, v) => (v === 'remplacee' ? l.carte.version > 1 : l.carte.statut === v) },
          ]}
          parPage={12}
          vide="Aucune carte : émettez d’abord les cartes des classes."
          colonnes={[
            { cle: 'e', libelle: 'Élève', rendu: (l) => <CelluleEleve eleve={l.eleve} /> },
            { cle: 'c', libelle: 'Classe', rendu: (l) => classeDe(sco, l.eleve.classeId)?.nom },
            { cle: 'n', libelle: 'N° de carte', rendu: (l) => <code>{l.carte.numero}</code> },
            {
              cle: 's',
              libelle: 'Statut',
              rendu: (l) => (l.carte.statut === 'revoquee' ? <Badge ton="critique">Révoquée</Badge> : <Badge ton="bon">{l.carte.version > 1 ? `Active (${l.carte.version}e impression)` : 'Active'}</Badge>),
            },
            { cle: 'h', libelle: 'Dernier événement', rendu: (l) => (l.carte.historique[0] ? `${l.carte.historique[0].motif}, le ${dateCourte(l.carte.historique[0].date)}` : <span className="muted">—</span>) },
            {
              cle: 'a',
              libelle: '',
              align: 'droite',
              rendu: (l) => (
                <span className="row-actions">
                  {l.carte.statut === 'active' && (
                    <Bouton variante="fantome" onClick={() => ouvrirApercu(l.eleve.id)}>
                      Aperçu
                    </Bouton>
                  )}
                  <Bouton variante="fantome" icone={RefreshCw} onClick={() => ouvrirAction({ eleveId: l.eleve.id, type: 'reimpression' })}>
                    Réimprimer
                  </Bouton>
                  {l.carte.statut === 'active' && (
                    <Bouton variante="fantome" icone={Ban} onClick={() => ouvrirAction({ eleveId: l.eleve.id, type: 'revocation' })}>
                      Révoquer
                    </Bouton>
                  )}
                </span>
              ),
            },
          ]}
        />
      </Card>
      {apercu && <ApercuCarte eleveId={apercu} fermer={fermerApercu} />}
      {action && (
        <MotifCarte
          eleveId={action.eleveId}
          type={action.type}
          fermer={fermerAction}
          fait={() => {
            if (action.type === 'reimpression') ouvrirApercu(action.eleveId);
          }}
        />
      )}
    </>
  );
}

function MotifCarte({ eleveId, type, fermer, fait }: { eleveId: string; type: 'reimpression' | 'revocation'; fermer: () => void; fait: () => void }) {
  const e = eleve(eleveId);
  const c = carteEleve(eleveId)!;
  const motifs = type === 'reimpression' ? MOTIFS_REIMPRESSION : MOTIFS_REVOCATION;
  const [motif, setMotif] = useState(motifs[0]);
  const reimpression = type === 'reimpression';
  return (
    <Dialogue
      titre={`${reimpression ? 'Réimprimer' : 'Révoquer'} la carte de ${nomComplet(e)}`}
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante={reimpression ? 'primaire' : 'danger'}
            onClick={() => {
              if (!MODE_DEMO) {
                void reussir(
                  () => (reimpression ? administratifHttp.reimprimer(eleveId) : administratifHttp.revoquer(eleveId)),
                  reimpression ? 'Nouvelle carte prête à imprimer.' : 'Carte révoquée : elle ne passe plus à la vérification.',
                ).then((ok) => {
                  if (!ok) return;
                  fermer();
                  fait();
                });
                return;
              }
              if (reimpression) {
                const numero = actionsAdministratif.reimprimerCarte(eleveId, motif);
                if (numero) notifier(`Nouvelle carte ${numero} prête à imprimer.`);
              } else if (actionsAdministratif.revoquerCarte(eleveId, motif)) notifier('Carte révoquée : elle ne passe plus à la vérification.');
              fermer();
              fait();
            }}
          >
            {reimpression ? 'Réimprimer' : 'Révoquer'}
          </Bouton>
        </>
      }
    >
      <Champ libelle="Motif">
        <Choix valeur={motif} onChange={setMotif} options={motifs.map((m) => ({ valeur: m, libelle: m }))} />
      </Champ>
      <ul className="consequences">
        {reimpression ? (
          <>
            <li>Une nouvelle carte ({c.version + 1}e impression) est créée avec un nouveau numéro.</li>
            <li>
              La carte <code>{c.numero}</code> ne passera plus à la vérification.
            </li>
          </>
        ) : (
          <>
            <li>
              La carte <code>{c.numero}</code> sera signalée comme révoquée à la vérification.
            </li>
            <li>Une nouvelle carte pourra être réimprimée plus tard si besoin.</li>
          </>
        )}
      </ul>
    </Dialogue>
  );
}

function CarteEleve({ e }: { e: Eleve }) {
  const classe = classeDe(scolarite.lire(), e.classeId)?.nom;
  return (
    <div className="cards-row">
      <div className="paper paper-carte card-recto">
        <div className="carte-head">
          <strong>CS Les Lauriers</strong>
          <span>CARTE D’ÉLÈVE 2026-2027</span>
        </div>
        <div className="carte-body">
          <PhotoEleve eleve={e} />
          <div>
            <strong>{e.nom.toUpperCase()}</strong>
            <div>{e.prenoms}</div>
            <div className="small">Classe : {classe}</div>
            <div className="small">Matricule : {e.matricule}</div>
            <div className="small">Né(e) le {dateCourte(e.naissance)}</div>
          </div>
        </div>
      </div>
      <div className="paper paper-carte card-verso">
        <QrVerification valeur={carteEleve(e.id)?.numero ?? `CARTE-2026-${e.matricule}`} taille={92} />
        <div className="small">
          Complexe scolaire Les Lauriers
          <br />
          BP 2045 Abomey-Calavi
          <br />
          +229 01 21 36 45 80
          <br />
          En cas de perte, merci de rapporter cette carte à l’école.
        </div>
      </div>
    </div>
  );
}

const STATUT_SESSION: Record<SessionExamen['statut'], { ton: Ton; libelle: string }> = {
  ouverte: { ton: 'info', libelle: 'Inscriptions ouvertes' },
  'liste-close': { ton: 'attention', libelle: 'Liste close' },
  resultats: { ton: 'bon', libelle: 'Résultats saisis' },
};

// 133-134. Sessions d'examen
export function ExamensPage() {
  const adm = useStore(administratif);
  const naviguer = useNavigate();
  const [ouverture, ouvrirOuverture, fermerOuverture] = useOuverture();
  return (
    <>
      <PageHeader
        titre="Examens"
        actions={
          <Bouton variante="primaire" icone={FilePlus2} onClick={() => ouvrirOuverture(true)}>
            Ouvrir une session
          </Bouton>
        }
      />
      <Card>
        <TableauDonnees
          lignes={adm.sessions}
          cle={(s) => s.id}
          onLigne={(s) => naviguer(`/examens/${s.id}`)}
          colonnes={[
            { cle: 't', libelle: 'Examen', rendu: (s) => <strong>{`${s.type} ${s.annee}`}</strong> },
            { cle: 'd', libelle: 'Date limite d’inscription', rendu: (s) => dateCourte(s.dateLimite) },
            { cle: 'c', libelle: 'Candidats', align: 'droite', rendu: (s) => s.candidats.length },
            { cle: 's', libelle: 'Statut', rendu: (s) => <Badge ton={STATUT_SESSION[s.statut].ton}>{STATUT_SESSION[s.statut].libelle}</Badge> },
          ]}
        />
      </Card>
      {ouverture && <OuvrirSession fermer={fermerOuverture} />}
    </>
  );
}

function OuvrirSession({ fermer }: { fermer: () => void }) {
  const [type, setType] = useState<SessionExamen['type']>('CEP');
  const [date, setDate] = useState('2027-02-28');
  return (
    <Dialogue
      titre="Ouvrir une session d’examen"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => administratifHttp.ouvrirSession(type, date), `Session ${type} ouverte.`).then((ok) => ok && fermer());
              actionsAdministratif.ouvrirSession(type, date);
              notifier(`Session ${type} ouverte.`);
              fermer();
            }}
          >
            Ouvrir
          </Bouton>
        </>
      }
    >
      <Formulaire>
        <Champ libelle="Examen">
          <Choix valeur={type} onChange={setType} options={(['CEP', 'BEPC', 'BAC'] as const).map((t) => ({ valeur: t, libelle: t }))} />
        </Champ>
        <Champ libelle="Date limite d’inscription">
          <Texte type="date" valeur={date} onChange={setDate} />
        </Champ>
      </Formulaire>
    </Dialogue>
  );
}

const NIVEAU_EXAMEN: Record<SessionExamen['type'], string> = { CEP: 'CM2', BEPC: '3e', BAC: 'Tle' };

// 135-136. Candidats et résultats
export function SessionExamenPage() {
  const { id } = useParams();
  const adm = useStore(administratif);
  const sco = useStore(scolarite);
  const [onglet, setOnglet] = useState<'candidats' | 'resultats'>('candidats');
  const [cloture, ouvrirCloture, fermerCloture] = useOuverture();
  // Mode http : le serveur déduit admis et mention de la moyenne saisie.
  const [moyennes, setMoyennes] = useState<Record<string, number | ''>>({});
  const s = adm.sessions.find((x) => x.id === id);
  if (!s) return <Vide icone={SearchX} titre="Session introuvable" />;
  const eligibles = sco.eleves.filter((e) => classeDe(sco, e.classeId)?.niveau === NIVEAU_EXAMEN[s.type] && !s.candidats.some((c) => c.eleveId === e.id));
  const ouverte = s.statut === 'ouverte';
  return (
    <>
      <PageHeader
        titre={`${s.type} ${s.annee}`}
        sousTitre={`Date limite : ${dateCourte(s.dateLimite)}`}
        retour="/examens"
        actions={
          <>
            <Badge ton={STATUT_SESSION[s.statut].ton}>{STATUT_SESSION[s.statut].libelle}</Badge>
            {ouverte && (
              <Bouton icone={Lock} onClick={() => ouvrirCloture(true)}>
                Clore la liste
              </Bouton>
            )}
          </>
        }
      />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'candidats', libelle: 'Candidats', compteur: s.candidats.length },
          { valeur: 'resultats', libelle: 'Résultats' },
        ]}
      />
      {onglet === 'candidats' ? (
        <div className="grid grid-main">
          <Card titre="Candidats">
            <TableauDonnees
              lignes={s.candidats}
              cle={(c) => c.eleveId}
              recherche={(c) => nomComplet(eleve(c.eleveId))}
              parPage={12}
              colonnes={[
                { cle: 'e', libelle: 'Élève', rendu: (c) => <CelluleEleve eleve={eleve(c.eleveId)} /> },
                { cle: 'n', libelle: 'Classe', rendu: (c) => classeDe(sco, eleve(c.eleveId).classeId)?.nom },
                ...(s.type === 'BAC' ? [{ cle: 'se', libelle: 'Série', rendu: (c: SessionExamen['candidats'][number]) => c.serie ?? '—' }] : []),
                { cle: 's', libelle: 'Dossier', rendu: (c) => (c.statut === 'inscrite' ? <Badge ton="bon">Inscrite</Badge> : <Badge ton="attention">Déposée</Badge>) },
                {
                  cle: 'a',
                  libelle: '',
                  align: 'droite',
                  rendu: (c) =>
                    ouverte && (
                      <span className="row-actions">
                        {MODE_DEMO && c.statut === 'deposee' && (
                          <Bouton variante="fantome" onClick={() => actionsAdministratif.majCandidat(s.id, c.eleveId, { statut: 'inscrite' })}>
                            Inscrire
                          </Bouton>
                        )}
                        <Bouton
                          variante="fantome"
                          onClick={() => (MODE_DEMO ? actionsAdministratif.majCandidat(s.id, c.eleveId, null) : void reussir(() => administratifHttp.retirerCandidat(s.id, c.eleveId), 'Candidat retiré.'))}
                        >
                          Retirer
                        </Bouton>
                      </span>
                    ),
                },
              ]}
            />
          </Card>
          <Card titre={`Élèves de ${NIVEAU_EXAMEN[s.type]} non candidats`}>
            <ul className="list">
              {eligibles.slice(0, 12).map((e) => (
                <li key={e.id}>
                  <span>
                    {nomComplet(e)} <span className="muted">· {classeDe(sco, e.classeId)?.nom}</span>
                  </span>
                  {ouverte && (
                    <Bouton
                      variante="fantome"
                      icone={UserPlus}
                      onClick={() => {
                        const serie = s.type === 'BAC' ? classeDe(sco, e.classeId)?.serie : undefined;
                        if (!MODE_DEMO) return void reussir(() => administratifHttp.ajouterCandidat(s.id, e.id, serie), `${nomComplet(e)} ajouté(e).`);
                        actionsAdministratif.majCandidat(s.id, e.id, { statut: 'deposee', serie });
                        notifier(`${nomComplet(e)} ajouté(e).`);
                      }}
                    >
                      Ajouter
                    </Bouton>
                  )}
                </li>
              ))}
              {eligibles.length === 0 && <li className="muted">Tous les élèves sont candidats.</li>}
            </ul>
          </Card>
        </div>
      ) : (
        <Card>
          {s.statut === 'ouverte' && <p className="callout callout-attention">Closez la liste des candidats avant de saisir les résultats.</p>}
          <Tableau
            lignes={s.candidats.filter((c) => c.statut === 'inscrite')}
            colonnes={[
              { cle: 'e', libelle: 'Candidat', rendu: (c) => <CelluleEleve eleve={eleve(c.eleveId)} /> },
              ...(MODE_DEMO || s.statut !== 'liste-close'
                ? []
                : [
                    {
                      cle: 'moy',
                      libelle: 'Moyenne / 20',
                      rendu: (c: SessionExamen['candidats'][number]) => (
                        <Nombre valeur={moyennes[c.eleveId] ?? ''} onChange={(v) => setMoyennes({ ...moyennes, [c.eleveId]: v })} min={0} max={20} etape={0.01} />
                      ),
                    },
                  ]),
              {
                cle: 'r',
                libelle: 'Résultat',
                rendu: (c) =>
                  !MODE_DEMO ? (
                    c.resultat ? <Badge ton={c.resultat === 'admis' ? 'bon' : 'critique'}>{c.resultat === 'admis' ? 'Admis' : 'Ajourné'}</Badge> : '—'
                  ) : (
                  <select
                    className="input input-cell"
                    disabled={s.statut === 'ouverte'}
                    value={c.resultat ?? ''}
                    aria-label="Résultat"
                    onChange={(ev) => actionsAdministratif.majCandidat(s.id, c.eleveId, { resultat: (ev.target.value || undefined) as 'admis' | 'ajourne' | undefined })}
                  >
                    <option value="">—</option>
                    <option value="admis">Admis</option>
                    <option value="ajourne">Ajourné</option>
                  </select>
                  ),
              },
              {
                cle: 'm',
                libelle: 'Mention',
                rendu: (c) =>
                  !MODE_DEMO ? (
                    (c.mention ?? '—')
                  ) : (
                  <select
                    className="input input-cell"
                    disabled={s.statut === 'ouverte' || c.resultat !== 'admis'}
                    value={c.mention ?? ''}
                    aria-label="Mention"
                    onChange={(ev) => actionsAdministratif.majCandidat(s.id, c.eleveId, { mention: ev.target.value || undefined })}
                  >
                    <option value="">Sans mention</option>
                    {['Passable', 'Assez bien', 'Bien', 'Très bien'].map((m) => (
                      <option key={m}>{m}</option>
                    ))}
                  </select>
                  ),
              },
            ]}
          />
          {s.statut === 'liste-close' && (
            <div className="wizard-actions">
              <Bouton
                variante="primaire"
                icone={Trophy}
                onClick={() => {
                  if (!MODE_DEMO) {
                    const saisies = Object.fromEntries(Object.entries(moyennes).filter(([, v]) => typeof v === 'number')) as Record<string, number>;
                    if (!Object.keys(saisies).length) return notifier('Saisissez au moins une moyenne.', 'critique');
                    return void reussir(() => administratifHttp.publierResultats(s.id, saisies), 'Résultats enregistrés et publiés aux familles.');
                  }
                  actionsAdministratif.changerStatutSession(s.id, 'resultats');
                  notifier('Résultats enregistrés et publiés aux familles.');
                }}
              >
                Publier les résultats
              </Bouton>
            </div>
          )}
        </Card>
      )}
      {cloture && (
        <Confirmation
          titre="Clore la liste des candidats"
          message={`${s.candidats.filter((c) => c.statut === 'deposee').length} dossier(s) encore « déposés » ne seront pas présentés.`}
          libelleAction="Clore la liste"
          fermer={fermerCloture}
          confirmer={() => {
            if (!MODE_DEMO) return void reussir(() => administratifHttp.clore(s.id), 'Liste close : les dossiers déposés sont inscrits.');
            actionsAdministratif.changerStatutSession(s.id, 'liste-close');
            notifier('Liste close.');
          }}
        />
      )}
    </>
  );
}

// 137. Dossier d'archive d'un élève (onglet de la fiche)
export function ArchiveEleve({ eleve: e }: { eleve: Eleve }) {
  const adm = useStore(administratif);
  const docs = adm.registre.filter((d) => d.eleveId === e.id);
  const pieces = [
    { libelle: 'Inscription 2026-2027', date: '14/09/2026' },
    ...(e.parcours.length ? [{ libelle: 'Bulletins reçus de l’école précédente', date: '—' }] : []),
    ...docs.map((d) => ({ libelle: `${d.type} ${d.numero}${d.statut === 'annule' ? ' (annulé)' : ''}`, date: dateCourte(d.date) })),
    { libelle: 'Bulletin du 1er trimestre', date: 'à venir' },
  ];
  return (
    <>
      <p className="callout callout-info">
        <Archive size={14} aria-hidden /> Pièces archivées pour 50 ans, consultables même après le départ de l’élève.
      </p>
      <Frise atteinte={pieces.length - 2} etapes={pieces.map((p) => ({ libelle: p.libelle, date: p.date }))} />
    </>
  );
}

export const ROUTES_ADMINISTRATIF: Route[] = [
  { chemin: 'documents', element: <DocumentsPage /> },
  { chemin: 'documents/:id', element: <DelivrerDocumentPage /> },
  { chemin: 'cartes', element: <CartesPage /> },
  { chemin: 'examens', element: <ExamensPage /> },
  { chemin: 'examens/:id', element: <SessionExamenPage /> },
];

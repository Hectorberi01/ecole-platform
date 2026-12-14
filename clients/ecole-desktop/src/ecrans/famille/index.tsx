import { useEffect, useState, type ReactNode } from 'react';
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { ArrowRightLeft, Ban, CalendarX, CheckCircle2, ClipboardList, FilePlus2, FileText, Loader2, Printer, ScrollText, SearchX, Upload, UserRound, Wallet } from 'lucide-react';
import { MODE_DEMO } from '../../api/client';
import { executer, reussir } from '../../api/http/executer';
import { chargerBulletinsExternes } from '../../api/http/synchro/bulletinsExternes';
import { ecolesAccueil, familleHttp, TYPES_DOCUMENT_API } from '../../api/http/synchro/famille';
import { fraisDuParent, MOYEN_DE_OPERATEUR, moyensPaiementHttp, type MoyenPaiementApi } from '../../api/http/synchro/moyensPaiement';
import { Confirmation, Dialogue, useOuverture } from '../../components/dialogue';
import { QrVerification } from '../../components/document';
import { Champ, Choix, Depot, Formulaire, Nombre, Texte, Zone } from '../../components/formulaire';
import { Etapes, Frise } from '../../components/navigation';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Grille, Infos, Liste, PageHeader, StatTile, Tableau, Vide, type Ton } from '../../components/ui';
import { AUJOURDHUI, dateCourte, entier, fcfa } from '../../domain/format';
import { actionsAdministratif, administratif, TYPES_DOCUMENT, type TypeDocument } from '../../demo/administratif';
import { actionsFinance, echeancier, finance, LIBELLE_MODE, soldeEleve, type ModePaiement, type Recu } from '../../demo/finance';
import {
  actionsScolarite,
  ANNUAIRE_ECOLES,
  classeDe,
  ECOLES_DU_GROUPE,
  ELEMENTS_NON_TRANSFERABLES,
  ELEMENTS_TRANSFERABLES,
  ENFANTS_DEMO,
  ETAPES_TRANSFERT,
  NIVEAUX,
  nomComplet,
  scolarite,
  transfertEnCours,
  type Transfert,
} from '../../demo/scolarite';
import { fraisParent, moyensDisponibles, paiements, type MoyenMobile } from '../../demo/paiements';
import { useStore } from '../../demo/store';
import { DEVOIRS_DEMO, vieScolaire, type Absence } from '../../demo/vieScolaire';
import { useSession } from '../../session/SessionContext';
import { CorpsDocument } from '../administratif';
import { DocumentBulletin, NotesEleve, SECONDAIRE } from '../evaluation';
import { DetailBulletinExterne, TableauBulletinsExternes } from '../evaluation/bulletinsExternes';
import { CelluleEleve, PhotoEleve } from '../scolarite/commun';
import { bulletinPublie, classement, evaluation, moyenneGenerale, type BulletinExterne } from '../../demo/evaluation';
import { TableauTranches } from '../finance/echeancier';
import { statutTransfert } from '../scolarite/commun';

/** Enfants visibles selon le rôle : les deux enfants pour le parent, l'élève lui-même sinon. */
function useEnfants() {
  const { role } = useSession();
  const sco = useStore(scolarite);
  const ids = role === 'eleve' ? ENFANTS_DEMO.slice(0, 1) : ENFANTS_DEMO;
  return ids.map((id) => sco.eleves.find((e) => e.id === id)).filter((e) => e !== undefined);
}

/** Mode http : sans enfant rattaché (comptes famille pas encore branchés), les écrans famille restent vides. */
export function AvecEnfants({ children }: { children: ReactNode }) {
  const enfants = useEnfants();
  if (enfants.length === 0) return <Vide icone={UserRound} titre="Aucun enfant rattaché" texte="Les élèves rattachés à votre compte apparaîtront ici." />;
  return <>{children}</>;
}

function ChoixEnfant({ valeur, onChange }: { valeur: string; onChange: (id: string) => void }) {
  const enfants = useEnfants();
  if (enfants.length < 2) return null;
  return <Choix valeur={valeur} onChange={onChange} options={enfants.map((e) => ({ valeur: e.id, libelle: `${e.prenoms} — ${classeDe(scolarite.lire(), e.classeId)?.nom}` }))} />;
}

// 107. Notes (parent, élève)
export function NotesFamillePage() {
  const enfants = useEnfants();
  const [params] = useSearchParams();
  const [id, setId] = useState(enfants.find((x) => x.id === params.get('enfant'))?.id ?? enfants[0].id);
  const e = enfants.find((x) => x.id === id)!;
  return (
    <>
      <PageHeader titre={enfants.length > 1 ? 'Notes de mes enfants' : 'Mes notes'} sousTitre="1er trimestre" actions={<ChoixEnfant valeur={id} onChange={setId} />} />
      <Card>
        <NotesEleve eleve={e} />
      </Card>
    </>
  );
}

// 72-79. Paiements (parent)
export function PaiementsPage() {
  const enfants = useEnfants();
  const fin = useStore(finance);
  const [params] = useSearchParams();
  const [payer, ouvrirPayer, fermerPayer] = useOuverture<string>(enfants.some((x) => x.id === params.get('payer')) ? params.get('payer') : null);
  const recus = fin.recus.filter((r) => ENFANTS_DEMO.includes(r.eleveId));
  return (
    <>
      <PageHeader titre="Paiements" />
      <div className="grid grid-2">
        {enfants.map((e) => {
          const s = soldeEleve(e.id, fin);
          return (
            <Card key={e.id} titre={nomComplet(e)} sousTitre={classeDe(scolarite.lire(), e.classeId)?.nom} action={<Bouton variante="primaire" icone={Wallet} desactive={s.reste === 0} onClick={() => ouvrirPayer(e.id)}>Payer</Bouton>}>
              <Grille colonnes={2}>
                <StatTile libelle="Reste à payer" valeur={entier(s.reste)} unite="FCFA" statut={s.retard > 0 ? { ton: 'critique', texte: `${fcfa(s.retard)} en retard` } : { ton: 'bon', texte: 'À jour' }} />
                <StatTile libelle="Déjà payé" valeur={entier(s.paye)} unite="FCFA" />
              </Grille>
              <div className="mt">
                <TableauTranches tranches={echeancier(e.id, fin)} />
              </div>
            </Card>
          );
        })}
      </div>
      <Card titre="Historique des reçus" className="mt">
        <Tableau
          lignes={recus}
          vide="Aucun reçu dans l’application pour le moment."
          colonnes={[
            { cle: 'n', libelle: 'Reçu', rendu: (r) => <code>{r.numero}</code> },
            { cle: 'e', libelle: 'Enfant', rendu: (r) => <CelluleEleve eleve={scolarite.lire().eleves.find((x) => x.id === r.eleveId)} /> },
            { cle: 'd', libelle: 'Date', rendu: (r) => `${dateCourte(r.date)} ${r.heure}` },
            { cle: 'm', libelle: 'Mode', rendu: (r) => LIBELLE_MODE[r.mode] },
            { cle: 'mt', libelle: 'Montant', align: 'droite', rendu: (r) => fcfa(r.montant) },
          ]}
        />
      </Card>
      {payer && <PayerMobileMoney eleveId={payer} fermer={fermerPayer} />}
    </>
  );
}

function PayerMobileMoney({ eleveId, fermer }: { eleveId: string; fermer: () => void }) {
  const s = soldeEleve(eleveId);
  const [etape, setEtape] = useState(0);
  const [montant, setMontant] = useState<number | ''>(s.retard || s.reste);
  const [choixOperateur, setOperateur] = useState<ModePaiement>('mtn-momo');
  const { ecole } = useSession();
  const ecoleId = ecole?.id ?? '';
  const etatPaiements = useStore(paiements);
  // Mode http : opérateurs ouverts aux parents et frais selon le réglage de l'école (Finance).
  const [reglage, setReglage] = useState<MoyenPaiementApi[] | null>(null);
  useEffect(() => {
    if (!MODE_DEMO) void moyensPaiementHttp.lire().then(setReglage, () => setReglage([]));
  }, []);
  const reglageDe = (m: ModePaiement) => reglage?.find((x) => MOYEN_DE_OPERATEUR[x.operateur] === m);
  const disponibles = MODE_DEMO
    ? moyensDisponibles(ecoleId, 'parent', etatPaiements).map((x) => x.moyen as ModePaiement)
    : (reglage ?? []).filter((x) => x.ouvertParents).map((x) => MOYEN_DE_OPERATEUR[x.operateur] as ModePaiement);
  const operateur = (disponibles.includes(choixOperateur) ? choixOperateur : disponibles[0]) as MoyenMobile | undefined;
  const frais =
    operateur && typeof montant === 'number' ? (MODE_DEMO ? fraisParent(ecoleId, operateur, montant, etatPaiements) : fraisDuParent(reglageDe(operateur), montant)) : 0;
  const [numero, setNumero] = useState('+229 01 97 12 34 56');
  const [etat, setEtat] = useState<'saisie' | 'attente' | 'reussi' | 'echec'>('saisie');
  const [recu, setRecu] = useState<Pick<Recu, 'numero' | 'montant'> | null>(null);
  useEffect(() => {
    if (etat !== 'attente') return;
    if (!MODE_DEMO) {
      let actif = true;
      familleHttp
        .payer(eleveId, montant as number, operateur!, numero)
        .then((r) => {
          if (!actif) return;
          setRecu(r.recu ? { numero: r.recu, montant: montant as number } : null);
          setEtat(r.reussi && r.recu ? 'reussi' : 'echec');
        })
        .catch((e: unknown) => {
          if (!actif) return;
          notifier(e instanceof Error ? e.message : 'Paiement impossible.', 'critique');
          setEtat('echec');
        });
      return () => {
        actif = false;
      };
    }
    const t = setTimeout(() => {
      setRecu(actionsFinance.encaisser(eleveId, montant as number, operateur!));
      setEtat('reussi');
    }, 3000);
    return () => clearTimeout(t);
  }, [etat, eleveId, montant, operateur, numero]);
  const e = scolarite.lire().eleves.find((x) => x.id === eleveId)!;
  return (
    <Dialogue titre={`Payer pour ${e.prenoms}`} fermer={fermer}>
      {etat === 'saisie' && (
        <>
          <Etapes etapes={['Montant', 'Opérateur', 'Confirmation']} courante={etape} />
          {etape === 0 && (
            <>
              <div className="quick">
                {s.retard > 0 && (
                  <Bouton variante="fantome" onClick={() => setMontant(s.retard)}>
                    Tranche en retard ({entier(s.retard)})
                  </Bouton>
                )}
                <Bouton variante="fantome" onClick={() => setMontant(s.reste)}>
                  Tout le solde ({entier(s.reste)})
                </Bouton>
              </div>
              <Champ libelle="Montant libre (FCFA)">
                <Nombre valeur={montant} onChange={setMontant} min={100} max={s.reste} etape={500} />
              </Champ>
            </>
          )}
          {etape === 1 && (
            <>
              {disponibles.length === 0 && <p className="callout callout-attention">Le paiement mobile n’est pas ouvert par l’école pour le moment. Vous pouvez payer à la caisse.</p>}
              <div className="radio-list">
                {disponibles.map((o) => (
                  <label key={o} className={`radio-card ${operateur === o ? 'on' : ''}`}>
                    <input type="radio" checked={operateur === o} onChange={() => setOperateur(o)} />
                    <strong>{LIBELLE_MODE[o]}</strong>
                  </label>
                ))}
              </div>
              <Champ libelle="Numéro à débiter">
                <Texte type="tel" valeur={numero} onChange={setNumero} />
              </Champ>
            </>
          )}
          {etape === 2 && (
            <dl className="infos infos-1">
              <div>
                <dt>Élève</dt>
                <dd>{nomComplet(e)}</dd>
              </div>
              <div>
                <dt>Montant</dt>
                <dd>{fcfa(montant as number)}</dd>
              </div>
              <div>
                <dt>Opérateur</dt>
                <dd>
                  {operateur && LIBELLE_MODE[operateur]} · {numero}
                </dd>
              </div>
              {frais > 0 && (
                <>
                  <div>
                    <dt>Frais de paiement</dt>
                    <dd>{fcfa(frais)}</dd>
                  </div>
                  <div>
                    <dt>Total débité</dt>
                    <dd>{fcfa((montant as number) + frais)}</dd>
                  </div>
                </>
              )}
            </dl>
          )}
          <div className="wizard-actions">
            {etape > 0 && <Bouton onClick={() => setEtape(etape - 1)}>Précédent</Bouton>}
            {etape < 2 ? (
              <Bouton variante="primaire" desactive={!montant || (montant as number) <= 0 || (etape === 1 && !operateur)} onClick={() => setEtape(etape + 1)}>
                Suivant
              </Bouton>
            ) : (
              <Bouton variante="primaire" onClick={() => setEtat('attente')}>
                Confirmer
              </Bouton>
            )}
          </div>
        </>
      )}
      {etat === 'attente' && (
        <div className="mm-wait">
          <Loader2 className="spin" size={36} aria-hidden />
          <strong>Validez le paiement sur votre téléphone</strong>
          <p className="muted">Composez votre code secret {operateur && LIBELLE_MODE[operateur]} pour autoriser {fcfa((montant as number) + frais)}.</p>
          {MODE_DEMO ? (
            <Bouton variante="fantome" onClick={() => setEtat('echec')}>
              Simuler un échec
            </Bouton>
          ) : (
            <p className="small muted">En local, le simulateur confirme en 3 secondes ; un numéro finissant par 99 est refusé.</p>
          )}
        </div>
      )}
      {etat === 'reussi' && recu && (
        <div className="mm-wait">
          <CheckCircle2 size={36} className="text-good" aria-hidden />
          <strong>Paiement réussi</strong>
          <p className="muted">
            Reçu {recu.numero} · {fcfa(recu.montant)}
          </p>
          <QrVerification valeur={recu.numero} />
          <div className="row-actions">
            {MODE_DEMO && <Bouton onClick={() => notifier('Reçu téléchargé.', 'info')}>Télécharger</Bouton>}
            <Bouton variante="primaire" onClick={fermer}>
              Terminer
            </Bouton>
          </div>
        </div>
      )}
      {etat === 'echec' && (
        <div className="mm-wait">
          <Ban size={36} className="text-critical" aria-hidden />
          <strong>Paiement échoué</strong>
          <p className="muted">Solde insuffisant ou délai de validation dépassé. Aucun montant n’a été débité.</p>
          <Bouton variante="primaire" onClick={() => setEtat('attente')}>
            Réessayer
          </Bouton>
        </div>
      )}
    </Dialogue>
  );
}

// 124. Devoirs à faire

export function DevoirsPage() {
  const vs = useStore(vieScolaire);
  const enfants = useEnfants();
  const duCahier = vs.cahier.filter((c) => c.devoir).map((c) => ({ matiere: 'Mathématiques', intitule: c.devoir!.enonce, pour: c.devoir!.pour }));
  const liste = [...duCahier, ...DEVOIRS_DEMO].sort((a, b) => a.pour.localeCompare(b.pour));
  const parMatiere = [...new Set(liste.map((d) => d.matiere))];
  return (
    <>
      <PageHeader titre="Devoirs à faire" sousTitre={`${enfants[0].prenoms} · ${classeDe(scolarite.lire(), enfants[0].classeId)?.nom}`} />
      <div className="grid grid-2">
        {parMatiere.map((m) => (
          <Card key={m} titre={m}>
            <Liste>
              {liste
                .filter((d) => d.matiere === m)
                .map((d) => (
                  <li key={d.intitule}>
                    <span>{d.intitule}</span>
                    <Badge ton={d.pour <= AUJOURDHUI ? 'attention' : 'neutre'}>{`Pour le ${dateCourte(d.pour)}`}</Badge>
                  </li>
                ))}
            </Liste>
          </Card>
        ))}
      </div>
    </>
  );
}

const JUSTIF: Record<Absence['justification'], { ton: Ton; libelle: string }> = {
  'non-justifiee': { ton: 'critique', libelle: 'Non justifiée' },
  justificatif: { ton: 'attention', libelle: 'Justificatif envoyé' },
  acceptee: { ton: 'bon', libelle: 'Acceptée' },
  refusee: { ton: 'neutre', libelle: 'Refusée' },
};

/** Absences des enfants de la famille de démonstration, avec deux absences anciennes d'Ulrich. */
function absencesFamille(toutes: Absence[], aine: string): Absence[] {
  if (!MODE_DEMO) return toutes.filter((a) => ENFANTS_DEMO.includes(a.eleveId)).sort((a, b) => b.date.localeCompare(a.date));
  return [
    ...toutes.filter((a) => ENFANTS_DEMO.includes(a.eleveId)),
    { id: 'abs-demo-1', eleveId: aine, date: '2026-12-08', seance: '07:30 – 12:30', justification: 'non-justifiee', parentPrevenu: true },
    { id: 'abs-demo-2', eleveId: aine, date: '2026-11-19', seance: 'Journée', justification: 'refusee', motif: 'Justificatif illisible', parentPrevenu: true },
  ];
}

// 116-117. Absences de mon enfant
export function AbsencesFamillePage() {
  const vs = useStore(vieScolaire);
  const enfants = useEnfants();
  const [justif, ouvrirJustif, fermerJustif] = useOuverture<Absence>();
  const absences = absencesFamille(vs.absences, enfants[0].id);
  const [envoyes, setEnvoyes] = useState<string[]>([]);
  return (
    <>
      <PageHeader titre="Absences" />
      <Card>
        <Tableau
          lignes={absences}
          colonnes={[
            { cle: 'e', libelle: 'Enfant', rendu: (a) => <CelluleEleve eleve={scolarite.lire().eleves.find((x) => x.id === a.eleveId)} /> },
            { cle: 'd', libelle: 'Date', rendu: (a) => dateCourte(a.date) },
            { cle: 's', libelle: 'Séance', rendu: (a) => a.seance },
            {
              cle: 'j',
              libelle: 'Statut',
              rendu: (a) => {
                const j = envoyes.includes(a.id) ? 'justificatif' : a.justification;
                return <Badge ton={JUSTIF[j].ton}>{JUSTIF[j].libelle + (j === 'refusee' && a.motif ? ` — ${a.motif}` : '')}</Badge>;
              },
            },
            {
              cle: 'a',
              libelle: '',
              align: 'droite',
              rendu: (a) =>
                a.justification === 'non-justifiee' &&
                !envoyes.includes(a.id) && (
                  <Bouton variante="fantome" icone={Upload} onClick={() => ouvrirJustif(a)}>
                    Justifier
                  </Bouton>
                ),
            },
          ]}
        />
      </Card>
      {justif && (
        <JustifierAbsence
          fermer={fermerJustif}
          envoyer={async (motif) => {
            if (!MODE_DEMO) return reussir(() => familleHttp.justifierAbsence(justif.id, motif), 'Justificatif envoyé à la vie scolaire.');
            setEnvoyes([...envoyes, justif.id]);
            notifier('Justificatif envoyé à la vie scolaire.');
            return true;
          }}
        />
      )}
    </>
  );
}

function JustifierAbsence({ fermer, envoyer }: { fermer: () => void; envoyer: (motif: string) => Promise<boolean> }) {
  const [motif, setMotif] = useState('');
  const [photo, setPhoto] = useState<string | null>(null);
  return (
    <Dialogue
      titre="Justifier une absence"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={motif.trim().length < 3}
            onClick={() => void envoyer(motif.trim()).then((ok) => ok && fermer())}
          >
            Envoyer
          </Bouton>
        </>
      }
    >
      <Champ libelle="Motif">
        <Zone valeur={motif} onChange={setMotif} placeholder="Maladie, rendez-vous médical…" />
      </Champ>
      <Depot fichier={photo} onChange={setPhoto} accepte="image/*,.pdf" texte="Photo du justificatif" />
    </Dialogue>
  );
}

// 127, 130. Documents (parent)
export function DocumentsFamillePage() {
  const adm = useStore(administratif);
  const enfants = useEnfants();
  const [demande, ouvrirDemande, fermerDemande] = useOuverture();
  const [document, ouvrirDocument, fermerDocument] = useOuverture<string>();
  const sco = useStore(scolarite);
  const demandes = adm.demandes.filter((d) => ENFANTS_DEMO.includes(d.eleveId));
  const ouvert = adm.registre.find((d) => d.numero === document);
  const delivres = adm.registre.filter((d) => ENFANTS_DEMO.includes(d.eleveId) && d.statut === 'valide');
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
      <div className="grid grid-2">
        <Card titre="Mes demandes">
          <Tableau
            lignes={demandes}
            vide="Aucune demande en cours."
            colonnes={[
              { cle: 't', libelle: 'Document', rendu: (d) => d.type },
              { cle: 'e', libelle: 'Enfant', rendu: (d) => enfants.find((x) => x.id === d.eleveId)?.prenoms },
              {
                cle: 's',
                libelle: 'Statut',
                rendu: (d) =>
                  d.statut === 'delivree' ? (
                    <Badge ton="bon">Délivré</Badge>
                  ) : d.statut === 'refusee' ? (
                    <span>
                      <Badge ton="critique">Refusée</Badge>
                      <div className="small muted">{d.motifRefus}</div>
                    </span>
                  ) : (
                    <Badge ton="attention">En cours</Badge>
                  ),
              },
            ]}
          />
        </Card>
        <Card titre="Documents délivrés">
          <Tableau
            lignes={delivres}
            vide="Aucun document délivré."
            colonnes={[
              { cle: 'n', libelle: 'Numéro', rendu: (d) => <code>{d.numero}</code> },
              { cle: 't', libelle: 'Type', rendu: (d) => d.type },
              {
                cle: 'o',
                libelle: '',
                align: 'droite',
                rendu: (d) => (
                  <Bouton variante="fantome" onClick={() => (MODE_DEMO || !d.id ? ouvrirDocument(d.numero) : void reussir(() => familleHttp.ouvrirDocument(d.id!)))}>
                    Ouvrir
                  </Bouton>
                ),
              },
            ]}
          />
        </Card>
      </div>
      {demande && <DemanderDocumentParent fermer={fermerDemande} />}
      {ouvert && (
        <Dialogue titre={`${ouvert.type} · ${ouvert.numero}`} fermer={fermerDocument} large actions={<Bouton icone={Printer} onClick={() => window.print()}>Imprimer</Bouton>}>
          <CorpsDocument type={ouvert.type} e={sco.eleves.find((e) => e.id === ouvert.eleveId)!} numero={ouvert.numero} />
        </Dialogue>
      )}
    </>
  );
}

function DemanderDocumentParent({ fermer }: { fermer: () => void }) {
  const enfants = useEnfants();
  const [eleveId, setEleveId] = useState(enfants[0].id);
  const [type, setType] = useState<TypeDocument>('Certificat de scolarité');
  const [motif, setMotif] = useState('');
  return (
    <Dialogue
      titre="Demander un document"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => familleHttp.demanderDocument(eleveId, type), 'Demande envoyée au secrétariat.').then((ok) => ok && fermer());
              actionsAdministratif.demander({ eleveId, type, demandeur: 'Parent', motif });
              notifier('Demande envoyée au secrétariat.');
              fermer();
            }}
          >
            Envoyer
          </Bouton>
        </>
      }
    >
      <Champ libelle="Enfant">
        <Choix valeur={eleveId} onChange={setEleveId} options={enfants.map((e) => ({ valeur: e.id, libelle: nomComplet(e) }))} />
      </Champ>
      <Champ libelle="Type">
        <Choix valeur={type} onChange={setType} options={TYPES_DOCUMENT.filter((t) => (MODE_DEMO ? t !== 'Certificat de radiation' : t in TYPES_DOCUMENT_API)).map((t) => ({ valeur: t, libelle: t }))} />
      </Champ>
      <Champ libelle="Motif">
        <Zone valeur={motif} onChange={setMotif} lignes={2} />
      </Champ>
    </Dialogue>
  );
}

export { useEnfants };

// 53-55. Transfert (parent) : demande, consentement, suivi
const CODE_DEMO = '123456';

export function TransfertsFamillePage() {
  const etat = useStore(scolarite);
  const enfants = useEnfants();
  const naviguer = useNavigate();
  const [consentement, ouvrirConsentement, fermerConsentement] = useOuverture<Transfert>();
  const [refus, ouvrirRefus, fermerRefus] = useOuverture<Transfert>();
  const [annulation, ouvrirAnnulation, fermerAnnulation] = useOuverture<Transfert>();
  const miens = etat.transferts.filter((t) => t.sens === 'sortant' && t.eleveId && ENFANTS_DEMO.includes(t.eleveId));
  const prenom = (t: Transfert) => enfants.find((e) => e.id === t.eleveId)?.prenoms ?? t.eleveNom;
  return (
    <>
      <PageHeader
        titre="Transfert"
        sousTitre="Changer d’école en gardant le dossier scolaire"
        actions={
          <Bouton variante="primaire" icone={ArrowRightLeft} onClick={() => naviguer('/transfert/nouveau')}>
            Demander un transfert
          </Bouton>
        }
      />
      {miens.length === 0 ? (
        <Card>
          <Vide icone={ArrowRightLeft} titre="Aucun transfert" texte="Vos demandes de transfert et celles de l’école apparaîtront ici." />
        </Card>
      ) : (
        <div className="stack">
          {miens.map((t) => {
            const s = statutTransfert(t);
            const attenteConsentement = t.etape === 0 && !t.annule;
            return (
              <Card key={t.id} titre={`${prenom(t)} → ${t.ecoleAutre}`} sousTitre={`Classe souhaitée : ${t.classeSouhaitee} · ${t.demandePar === 'parent' ? 'demandé par vous' : 'demandé par l’école'} le ${dateCourte(t.date)}`} action={<Badge ton={s.ton}>{s.libelle}</Badge>}>
                {attenteConsentement && (
                  <div className="callout callout-attention">
                    <p className="m0">L’école demande votre accord pour transférer {prenom(t)} vers {t.ecoleAutre}. Rien ne se passe sans votre consentement.</p>
                    <div className="row-actions mt">
                      <Bouton variante="fantome" onClick={() => ouvrirRefus(t)}>
                        Je refuse
                      </Bouton>
                      <Bouton variante="primaire" icone={CheckCircle2} onClick={() => ouvrirConsentement(t)}>
                        Examiner et consentir
                      </Bouton>
                    </div>
                  </div>
                )}
                <Frise
                  annule={!!t.annule}
                  atteinte={t.etape}
                  etapes={ETAPES_TRANSFERT.map((e, i) => ({
                    libelle: e,
                    date: i === 0 ? dateCourte(t.date) : undefined,
                    note: i === 1 && t.memeGroupe ? 'Automatique (même groupe)' : i === 3 && t.differe ? 'Libération différée par l’école' : undefined,
                  }))}
                />
                {t.differe && <p className="callout callout-attention">Libération différée par l’école : {t.differe}</p>}
                {t.annule && <p className="callout callout-critique">Annulé : {t.annule}</p>}
                {!t.annule && t.etape >= 1 && t.etape < 3 && (
                  <div className="row-actions mt">
                    <Bouton variante="fantome" icone={Ban} onClick={() => ouvrirAnnulation(t)}>
                      Annuler le transfert
                    </Bouton>
                  </div>
                )}
              </Card>
            );
          })}
        </div>
      )}
      {consentement && <ConsentirTransfert t={consentement} prenom={prenom(consentement)} fermer={fermerConsentement} />}
      {refus && (
        <Confirmation
          titre={`Refuser le transfert de ${prenom(refus)} ?`}
          message={`${prenom(refus)} reste inscrit(e) dans son école actuelle. L’école est prévenue.`}
          motif="facultatif"
          libelleAction="Refuser le transfert"
          danger
          fermer={fermerRefus}
          confirmer={(m) => {
            if (!MODE_DEMO) return void reussir(() => familleHttp.annulerTransfert(refus.id, `Refusé par le parent${m ? ` : ${m}` : ''}`), 'Transfert refusé.');
            actionsScolarite.refuserTransfert(refus.id, `Refusé par le parent${m ? ` : ${m}` : ''}`);
            notifier('Transfert refusé.', 'info');
          }}
        />
      )}
      {annulation && (
        <Confirmation
          titre="Annuler le transfert ?"
          message={`${prenom(annulation)} reste inscrit(e) dans son école actuelle. Possible tant que l’élève n’est pas libéré.`}
          motif="obligatoire"
          libelleAction="Annuler le transfert"
          danger
          fermer={fermerAnnulation}
          confirmer={(m) => {
            if (!MODE_DEMO) return void reussir(() => familleHttp.annulerTransfert(annulation.id, `Annulé par le parent : ${m}`), 'Transfert annulé.');
            actionsScolarite.refuserTransfert(annulation.id, `Annulé par le parent : ${m}`);
            notifier('Transfert annulé.', 'info');
          }}
        />
      )}
    </>
  );
}

/** Consentement confirmé par un code SMS : il engage le parent et ne se reprend qu'en annulant le transfert. */
function ConsentirTransfert({ t, prenom, fermer }: { t: Transfert; prenom: string; fermer: () => void }) {
  const { ecole, compte } = useSession();
  const [code, setCode] = useState('');
  const [erreur, setErreur] = useState<string | null>(null);
  const [envoye, setEnvoye] = useState(false);
  return (
    <Dialogue
      titre={`Consentir au transfert de ${prenom}`}
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Plus tard</Bouton>
          {!MODE_DEMO && (
            <Bouton onClick={() => void reussir(() => familleHttp.demanderCodeConfirmation(), 'Code envoyé par SMS.').then((ok) => ok && setEnvoye(true))}>
              {envoye ? 'Renvoyer le code' : 'Recevoir le code'}
            </Bouton>
          )}
          <Bouton
            variante="primaire"
            desactive={!/^\d{6}$/.test(code)}
            onClick={() => {
              if (!MODE_DEMO)
                return void reussir(() => familleHttp.consentirTransfert(t.id, code), `Consentement enregistré. ${t.ecoleAutre} doit maintenant accepter ${prenom}.`).then((ok) => ok && fermer());
              if (code !== CODE_DEMO) return setErreur('Code incorrect. Vérifiez le SMS reçu.');
              actionsScolarite.avancerTransfert(t.id, 1);
              notifier(`Consentement enregistré. ${t.ecoleAutre} doit maintenant accepter ${prenom}.`);
              fermer();
            }}
          >
            Je consens
          </Bouton>
        </>
      }
    >
      <Infos
        lignes={[
          ['Enfant', prenom],
          ['École actuelle', ecole?.nom ?? '—'],
          ['École d’accueil', t.ecoleAutre],
          ['Classe souhaitée', t.classeSouhaitee],
        ]}
      />
      <div className="grid grid-2 mt">
        <div>
          <h3 className="small-title">Suit votre enfant</h3>
          <ul className="list">
            {ELEMENTS_TRANSFERABLES.map((e) => (
              <li key={e}>{e}</li>
            ))}
          </ul>
        </div>
        <div>
          <h3 className="small-title">Reste à l’école actuelle</h3>
          <ul className="list list-muted">
            {ELEMENTS_NON_TRANSFERABLES.map((e) => (
              <li key={e}>{e}</li>
            ))}
          </ul>
        </div>
      </div>
      <p className="small muted">Les sommes dues à l’école actuelle restent dues : elle peut différer la libération tant qu’elles ne sont pas réglées.</p>
      <Champ libelle={`Code reçu par SMS au ${compte?.telephone ?? 'numéro du compte'}`} aide={MODE_DEMO ? `Démonstration : ${CODE_DEMO}` : undefined} erreur={erreur ?? undefined}>
        <Texte
          valeur={code}
          onChange={(v) => {
            setCode(v.replace(/\D/g, '').slice(0, 6));
            setErreur(null);
          }}
          placeholder="6 chiffres"
        />
      </Champ>
    </Dialogue>
  );
}

export function DemanderTransfertParentPage() {
  const etat = useStore(scolarite);
  const enfants = useEnfants();
  const naviguer = useNavigate();
  const enCours = (id: string) => etat.transferts.some((t) => t.eleveId === id && transfertEnCours(t));
  const disponibles = enfants.filter((e) => !enCours(e.id));
  const [eleveId, setEleveId] = useState(disponibles[0]?.id ?? '');
  const [recherche, setRecherche] = useState('');
  const [ecole, setEcole] = useState('');
  const eleve = enfants.find((e) => e.id === eleveId);
  const [classe, setClasse] = useState<string>(eleve ? (classeDe(etat, eleve.classeId)?.niveau ?? '') : '');
  // Mode http : l'annuaire vient du serveur ; « ecole » porte alors l'identifiant de l'école choisie.
  const annuaire = MODE_DEMO ? ANNUAIRE_ECOLES.map((nom) => ({ id: nom, nom, memeGroupe: ECOLES_DU_GROUPE.includes(nom) })) : ecolesAccueil();
  const suggestions = recherche.trim().length >= 2 ? annuaire.filter((e) => e.nom.toLowerCase().includes(recherche.toLowerCase())) : [];
  const choisie = annuaire.find((e) => e.id === ecole);
  const memeGroupe = choisie?.memeGroupe ?? false;
  return (
    <>
      <PageHeader titre="Demander un transfert" retour="/transfert" />
      <Card>
        {disponibles.length === 0 ? (
          <Vide icone={ArrowRightLeft} titre="Un transfert est déjà en cours" texte="Annulez-le ou attendez sa fin pour en demander un autre." />
        ) : (
          <>
            <Formulaire>
              <Champ libelle="Enfant">
                <Choix
                  valeur={eleveId}
                  onChange={(v) => {
                    setEleveId(v);
                    const e = enfants.find((x) => x.id === v);
                    setClasse(e ? (classeDe(etat, e.classeId)?.niveau ?? '') : '');
                  }}
                  options={disponibles.map((e) => ({ valeur: e.id, libelle: `${e.prenoms} — ${classeDe(etat, e.classeId)?.nom}` }))}
                />
              </Champ>
              <Champ libelle="Classe souhaitée">
                <Choix valeur={classe} onChange={setClasse} options={NIVEAUX.map((n) => ({ valeur: n, libelle: n }))} />
              </Champ>
              <Champ libelle="École d’accueil" aide="Écoles qui utilisent la plateforme" large>
                {ecole ? (
                  <div className="readonly-field">
                    {choisie?.nom ?? ecole}{' '}
                    <button className="link" onClick={() => setEcole('')}>
                      changer
                    </button>
                  </div>
                ) : (
                  <>
                    <Texte valeur={recherche} onChange={setRecherche} placeholder="Nom de l’école" />
                    <div className="suggestions">
                      {suggestions.map((e) => (
                        <button key={e.id} onClick={() => setEcole(e.id)}>
                          {e.nom}
                        </button>
                      ))}
                    </div>
                  </>
                )}
              </Champ>
            </Formulaire>
            <p className="callout callout-info">
              {MODE_DEMO ? 'En envoyant la demande, vous donnez votre consentement.' : 'Vous confirmerez ensuite la demande avec le code reçu par SMS.'} {memeGroupe ? 'Même groupe scolaire : le dossier passe sans délai.' : 'L’école d’accueil doit ensuite accepter, puis l’école actuelle libérer l’élève.'}
            </p>
            <div className="wizard-actions">
              <Bouton
                variante="primaire"
                desactive={!eleve || !ecole || !classe}
                onClick={() => {
                  if (!MODE_DEMO) return void reussir(() => familleHttp.demanderTransfert(eleveId, ecole), 'Demande de transfert envoyée. Confirmez-la avec le code SMS.').then((ok) => ok && naviguer('/transfert'));
                  actionsScolarite.demanderTransfert(eleveId, ecole, classe, memeGroupe, 'parent');
                  notifier('Demande de transfert envoyée.');
                  naviguer('/transfert');
                }}
              >
                Envoyer la demande
              </Bouton>
            </div>
          </>
        )}
      </Card>
    </>
  );
}

// 108. Bulletins de mon enfant (parent, élève)
export function BulletinsFamillePage() {
  const enfants = useEnfants();
  const ev = useStore(evaluation);
  const sco = useStore(scolarite);
  const [params] = useSearchParams();
  const [id, setId] = useState(enfants.find((x) => x.id === params.get('enfant'))?.id ?? enfants[0].id);
  const [detail, ouvrirDetail, fermerDetail] = useOuverture<BulletinExterne>();
  const e = enfants.find((x) => x.id === id)!;
  useEffect(() => {
    if (!MODE_DEMO) void executer(() => chargerBulletinsExternes(id));
  }, [id]);
  const classe = classeDe(sco, e.classeId);
  const secondaire = !!classe && SECONDAIRE.includes(classe.niveau);
  const publie = secondaire && bulletinPublie(classe.id, ev);
  const serveur = ev.bulletinsServeur[e.id];
  const rang = serveur ? { moyenne: serveur.moyenne, rang: serveur.rang ?? 0 } : publie ? classement(classe.id, ev).find((r) => r.eleve.id === e.id) : undefined;
  const effectif = serveur?.effectif ?? (publie ? classement(classe.id, ev).length : 0);
  return (
    <>
      <PageHeader titre={enfants.length > 1 ? 'Bulletins de mes enfants' : 'Mes bulletins'} sousTitre="Année 2026-2027 et écoles précédentes" actions={<ChoixEnfant valeur={id} onChange={setId} />} />
      <div className="stack">
        <Card titre={`Cette année${classe ? ` — ${classe.nom}` : ''}`}>
          {!secondaire ? (
            <p className="muted">Bulletins calculés pour le collège et le lycée dans cette démo.</p>
          ) : publie && rang ? (
            <ul className="list">
              <li>
                <span>
                  <strong>1er trimestre</strong>{' '}
                  <span className="muted">
                    · moyenne {rang.moyenne === null ? '—' : rang.moyenne.toLocaleString('fr-FR', { maximumFractionDigits: 2 })} / 20 · rang {rang.rang} / {effectif}
                  </span>
                </span>
                <Link to={`/bulletins/${e.id}`}>Voir le bulletin</Link>
              </li>
            </ul>
          ) : (
            <p className="muted">1er trimestre : le bulletin sera visible dès sa publication par l’école.</p>
          )}
        </Card>
        <Card titre="Écoles précédentes" sousTitre="Bulletins reçus avec un transfert ou enregistrés par l’école">
          <TableauBulletinsExternes lignes={ev.bulletinsExternes.filter((b) => b.eleveId === e.id)} ouvrir={ouvrirDetail} />
        </Card>
      </div>
      {detail && <DetailBulletinExterne b={detail} fermer={fermerDetail} />}
    </>
  );
}

export function BulletinFamillePage() {
  const { eleveId } = useParams();
  const enfants = useEnfants();
  const ev = useStore(evaluation);
  const sco = useStore(scolarite);
  const e = enfants.find((x) => x.id === eleveId);
  const classe = e ? classeDe(sco, e.classeId) : undefined;
  if (!e || !classe || !bulletinPublie(classe.id, ev)) return <Vide icone={SearchX} titre="Bulletin non disponible" texte="Ce bulletin n’est pas encore publié par l’école." />;
  return (
    <>
      <PageHeader
        titre={`Bulletin de ${e.prenoms}`}
        sousTitre={`${classe.nom} · 1er trimestre`}
        retour={`/bulletins?enfant=${e.id}`}
        actions={
          <Bouton variante="primaire" icone={Printer} onClick={() => window.print()}>
            Imprimer
          </Bouton>
        }
      />
      <DocumentBulletin classe={classe} eleve={e} />
    </>
  );
}

// 163. Mes enfants, et fiche de mon enfant
export function EnfantsPage() {
  const enfants = useEnfants();
  const sco = useStore(scolarite);
  const naviguer = useNavigate();
  return (
    <>
      <PageHeader titre="Mes enfants" />
      <div className="grid grid-2">
        {enfants.map((e) => (
          <Card key={e.id}>
            <div className="cell-person">
              <PhotoEleve eleve={e} />
              <div>
                <strong>{nomComplet(e)}</strong>
                <div className="small muted">
                  {classeDe(sco, e.classeId)?.nom ?? 'Sans classe'} · CS Les Lauriers Calavi
                </div>
              </div>
            </div>
            <div className="row-actions mt">
              <Bouton variante="primaire" icone={UserRound} onClick={() => naviguer(`/enfants/${e.id}`)}>
                Voir la fiche
              </Bouton>
            </div>
          </Card>
        ))}
      </div>
    </>
  );
}


export function FicheEnfantPage() {
  const { id } = useParams();
  const enfants = useEnfants();
  const sco = useStore(scolarite);
  const ev = useStore(evaluation);
  const fin = useStore(finance);
  const vs = useStore(vieScolaire);
  const naviguer = useNavigate();
  const e = enfants.find((x) => x.id === id);
  if (!e) return <Vide icone={SearchX} titre="Enfant introuvable" texte="Cette fiche n’est pas rattachée à votre compte." />;
  const classe = classeDe(sco, e.classeId);
  const secondaire = !!classe && SECONDAIRE.includes(classe.niveau);
  const moyenne = secondaire ? moyenneGenerale(e.id, classe.id, ev) : null;
  const solde = soldeEleve(e.id, fin);
  const nonJustifiees = absencesFamille(vs.absences, enfants[0].id).filter((a) => a.eleveId === e.id && a.justification === 'non-justifiee').length;
  const transfert = sco.transferts.find((t) => t.eleveId === e.id && transfertEnCours(t));
  return (
    <>
      <PageHeader titre={nomComplet(e)} sousTitre={`${classe?.nom ?? 'Sans classe'} · CS Les Lauriers Calavi`} retour="/enfants" />
      <Grille colonnes={4}>
        <StatTile libelle="Moyenne générale" valeur={moyenne === null ? '—' : moyenne.toLocaleString('fr-FR', { maximumFractionDigits: 2 })} unite={moyenne === null ? undefined : '/ 20'} detail="1er trimestre, notes publiées" />
        <StatTile
          libelle="Absences non justifiées"
          valeur={String(nonJustifiees)}
          statut={nonJustifiees ? { ton: 'attention', texte: 'À justifier' } : { ton: 'bon', texte: 'Aucune' }}
        />
        <StatTile
          libelle="Reste à payer"
          valeur={entier(solde.reste)}
          unite="FCFA"
          statut={solde.retard > 0 ? { ton: 'critique', texte: `${fcfa(solde.retard)} en retard` } : { ton: 'bon', texte: 'À jour' }}
        />
        <StatTile libelle="Transfert" valeur={transfert ? 'En cours' : 'Aucun'} detail={transfert ? `vers ${transfert.ecoleAutre}` : undefined} />
      </Grille>
      <div className="grid grid-main mt">
        <Card titre="Scolarité">
          <div className="fiche-civil">
            <PhotoEleve eleve={e} />
            <Infos
              lignes={[
                ['Né(e) le', `${dateCourte(e.naissance)} à ${e.lieu}`],
                ['Classe', classe?.nom ?? 'Sans classe'],
                ['Matricule', <code key="m">{e.matricule}</code>],
                ['Identifiant plateforme', <code key="i">{e.identifiant}</code>],
                ['Écoles précédentes', e.parcours.filter((p) => p.annee !== '2026-2027').map((p) => `${p.ecole} (${p.annee})`).join(', ') || 'Aucune'],
              ]}
            />
          </div>
          <h3 className="small-title mt">Responsables</h3>
          <ul className="list">
            {e.tuteurs.map((t) => (
              <li key={t.id}>
                <span>
                  <strong>{t.nom}</strong> <span className="muted">· {t.lien}</span>
                </span>
                <span className="small">
                  {t.telephone} {t.urgence && <Badge ton="info">Contact principal</Badge>}
                </span>
              </li>
            ))}
          </ul>
          <p className="small muted">Une information à corriger ? Le secrétariat met à jour le dossier.</p>
        </Card>
        <Card titre="Accès rapides">
          <div className="stack">
            <Bouton icone={ClipboardList} onClick={() => naviguer(`/notes?enfant=${e.id}`)}>
              Notes
            </Bouton>
            <Bouton icone={ScrollText} onClick={() => naviguer(`/bulletins?enfant=${e.id}`)}>
              Bulletins
            </Bouton>
            <Bouton icone={Wallet} onClick={() => naviguer(solde.reste > 0 ? `/paiements?payer=${e.id}` : '/paiements')}>
              {solde.reste > 0 ? 'Payer' : 'Paiements'}
            </Bouton>
            <Bouton icone={CalendarX} onClick={() => naviguer('/absences')}>
              Absences
            </Bouton>
            <Bouton icone={FileText} onClick={() => naviguer('/documents')}>
              Documents
            </Bouton>
            <Bouton icone={ArrowRightLeft} onClick={() => naviguer('/transfert')}>
              Transfert
            </Bouton>
          </div>
        </Card>
      </div>
    </>
  );
}

import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Ban, CheckCircle2, FilePlus2, Loader2, Upload, Wallet } from 'lucide-react';
import { Dialogue, useOuverture } from '../../components/dialogue';
import { QrVerification } from '../../components/document';
import { Champ, Choix, Depot, Nombre, Texte, Zone } from '../../components/formulaire';
import { Etapes } from '../../components/navigation';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Grille, Liste, PageHeader, StatTile, Tableau, type Ton } from '../../components/ui';
import { dateCourte, entier, fcfa } from '../../domain/format';
import { actionsAdministratif, administratif, TYPES_DOCUMENT, type TypeDocument } from '../../demo/administratif';
import { actionsFinance, echeancier, finance, LIBELLE_MODE, soldeEleve, type ModePaiement, type Recu } from '../../demo/finance';
import { classeDe, ENFANTS_DEMO, nomComplet, scolarite } from '../../demo/scolarite';
import { fraisParent, moyensDisponibles, paiements, type MoyenMobile } from '../../demo/paiements';
import { useStore } from '../../demo/store';
import { DEVOIRS_DEMO, vieScolaire, type Absence } from '../../demo/vieScolaire';
import { useSession } from '../../session/SessionContext';
import { NotesEleve } from '../evaluation';
import { TableauTranches } from '../finance/echeancier';

/** Enfants visibles selon le rôle : les deux enfants pour le parent, l'élève lui-même sinon. */
function useEnfants() {
  const { role } = useSession();
  const sco = useStore(scolarite);
  const ids = role === 'eleve' ? ENFANTS_DEMO.slice(0, 1) : ENFANTS_DEMO;
  return ids.map((id) => sco.eleves.find((e) => e.id === id)!);
}

function ChoixEnfant({ valeur, onChange }: { valeur: string; onChange: (id: string) => void }) {
  const enfants = useEnfants();
  if (enfants.length < 2) return null;
  return <Choix valeur={valeur} onChange={onChange} options={enfants.map((e) => ({ valeur: e.id, libelle: `${e.prenoms} — ${classeDe(scolarite.lire(), e.classeId)?.nom}` }))} />;
}

// 107. Notes (parent, élève)
export function NotesFamillePage() {
  const enfants = useEnfants();
  const [id, setId] = useState(enfants[0].id);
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
  const [payer, ouvrirPayer, fermerPayer] = useOuverture<string>();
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
            { cle: 'e', libelle: 'Enfant', rendu: (r) => nomComplet(scolarite.lire().eleves.find((x) => x.id === r.eleveId)!) },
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
  const disponibles = moyensDisponibles(ecoleId, 'parent', etatPaiements).map((x) => x.moyen as ModePaiement);
  const operateur = (disponibles.includes(choixOperateur) ? choixOperateur : disponibles[0]) as MoyenMobile | undefined;
  const frais = operateur && typeof montant === 'number' ? fraisParent(ecoleId, operateur, montant, etatPaiements) : 0;
  const [numero, setNumero] = useState('+229 01 97 12 34 56');
  const [etat, setEtat] = useState<'saisie' | 'attente' | 'reussi' | 'echec'>('saisie');
  const [recu, setRecu] = useState<Recu | null>(null);
  useEffect(() => {
    if (etat !== 'attente') return;
    const t = setTimeout(() => {
      setRecu(actionsFinance.encaisser(eleveId, montant as number, operateur!));
      setEtat('reussi');
    }, 3000);
    return () => clearTimeout(t);
  }, [etat, eleveId, montant, operateur]);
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
          <Bouton variante="fantome" onClick={() => setEtat('echec')}>
            Simuler un échec
          </Bouton>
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
            <Bouton onClick={() => notifier('Reçu téléchargé.', 'info')}>Télécharger</Bouton>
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
                    <Badge ton={d.pour <= '2026-12-11' ? 'attention' : 'neutre'}>{`Pour le ${dateCourte(d.pour)}`}</Badge>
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

// 116-117. Absences de mon enfant
export function AbsencesFamillePage() {
  const vs = useStore(vieScolaire);
  const enfants = useEnfants();
  const [justif, ouvrirJustif, fermerJustif] = useOuverture<Absence>();
  const absences: Absence[] = [
    ...vs.absences.filter((a) => ENFANTS_DEMO.includes(a.eleveId)),
    { id: 'abs-demo-1', eleveId: enfants[0].id, date: '2026-12-08', seance: '07:30 – 12:30', justification: 'non-justifiee', parentPrevenu: true },
    { id: 'abs-demo-2', eleveId: enfants[0].id, date: '2026-11-19', seance: 'Journée', justification: 'refusee', motif: 'Justificatif illisible', parentPrevenu: true },
  ];
  const [envoyes, setEnvoyes] = useState<string[]>([]);
  return (
    <>
      <PageHeader titre="Absences" />
      <Card>
        <Tableau
          lignes={absences}
          colonnes={[
            { cle: 'e', libelle: 'Enfant', rendu: (a) => nomComplet(scolarite.lire().eleves.find((x) => x.id === a.eleveId)!) },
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
          envoye={() => {
            setEnvoyes([...envoyes, justif.id]);
            notifier('Justificatif envoyé à la vie scolaire.');
          }}
        />
      )}
    </>
  );
}

function JustifierAbsence({ fermer, envoye }: { fermer: () => void; envoye: () => void }) {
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
            onClick={() => {
              envoye();
              fermer();
            }}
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
  const demandes = adm.demandes.filter((d) => ENFANTS_DEMO.includes(d.eleveId));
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
              { cle: 's', libelle: 'Statut', rendu: (d) => (d.statut === 'delivree' ? <Badge ton="bon">Délivré</Badge> : <Badge ton="attention">En cours</Badge>) },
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
              { cle: 'o', libelle: '', align: 'droite', rendu: () => <Link to="#">PDF</Link> },
            ]}
          />
        </Card>
      </div>
      {demande && <DemanderDocumentParent fermer={fermerDemande} />}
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
        <Choix valeur={type} onChange={setType} options={TYPES_DOCUMENT.filter((t) => t !== 'Certificat de radiation').map((t) => ({ valeur: t, libelle: t }))} />
      </Champ>
      <Champ libelle="Motif">
        <Zone valeur={motif} onChange={setMotif} lignes={2} />
      </Champ>
    </Dialogue>
  );
}

export { useEnfants };

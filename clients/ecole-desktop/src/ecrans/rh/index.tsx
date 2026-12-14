import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { BadgeCheck, CalendarPlus, Plus, Trash2, FileText, HandCoins, Printer, SearchX, Send, Signature, UserMinus, UserPlus } from 'lucide-react';
import { Colonnes } from '../../components/charts';
import { Confirmation, Dialogue, useOuverture } from '../../components/dialogue';
import { EnteteEcole, Feuille } from '../../components/document';
import { Champ, Choix, Formulaire, Nombre, Texte, Zone } from '../../components/formulaire';
import { Etapes, Onglets } from '../../components/navigation';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Grille, Infos, PageHeader, StatTile, Tableau, Vide, type Ton } from '../../components/ui';
import { AUJOURDHUI, dateCourte, enLettres, entier, fcfa } from '../../domain/format';
import { comptesStore } from '../../demo/comptes';
import {
  actionsRh,
  bulletinsNegatifs,
  calculerNet,
  netAVerser,
  totalPrimes,
  totalRetenues,
  type ElementPaie,
  contratActuel,
  employeParId,
  contratVacataire,
  heuresFeuille,
  heuresParSemaine,
  impactSortie,
  montantFeuille,
  masse,
  MATIERES_SECONDAIRE,
  MOI_ENSEIGNANT,
  plafondAvance,
  POSTES,
  rh,
  type Conge,
  type Contrat,
  type FeuilleHeures,
  type SeanceFeuille,
  type Employe,
  type PeriodePaie,
} from '../../demo/rh';
import { scolarite } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { useSession } from '../../session/SessionContext';
import type { Route } from '../registre';
import { Initiales } from '../scolarite/commun';
import { MODE_DEMO } from '../../api/client';
import { executer, reussir } from '../../api/http/executer';
import { rhHttp, type MaFeuilleApi } from '../../api/http/synchro/rh';

const STATUT_CONGE: Record<Conge['statut'], { ton: Ton; libelle: string }> = {
  demande: { ton: 'attention', libelle: 'En attente' },
  accepte: { ton: 'bon', libelle: 'Accepté' },
  refuse: { ton: 'critique', libelle: 'Refusé' },
};

const STATUT_PAIE: Record<PeriodePaie['statut'], { ton: Ton; libelle: string }> = {
  'a-preparer': { ton: 'neutre', libelle: 'À préparer' },
  preparee: { ton: 'attention', libelle: 'Préparée' },
  validee: { ton: 'info', libelle: 'Validée' },
  payee: { ton: 'bon', libelle: 'Payée' },
};

const libelleContrat = (c: Contrat) => `${c.poste ? `${c.poste} · ` : ''}${c.type === 'mensuel' ? `Mensuel · ${fcfa(c.salaire)}/mois` : `Vacataire · ${fcfa(c.salaire)}/heure`}`;
const MOIS_FR = ['janvier', 'février', 'mars', 'avril', 'mai', 'juin', 'juillet', 'août', 'septembre', 'octobre', 'novembre', 'décembre'];
const libelleMois = (mois: string) => {
  const [a, m] = mois.split('-');
  const nom = MOIS_FR[Number(m) - 1];
  return `${nom[0].toUpperCase()}${nom.slice(1)} ${a}`;
};
const STATUT_FEUILLE: Record<FeuilleHeures['statut'], { ton: Ton; libelle: string }> = {
  brouillon: { ton: 'neutre', libelle: 'Brouillon' },
  'a-valider': { ton: 'attention', libelle: 'Soumise' },
  validee: { ton: 'bon', libelle: 'Validée' },
  rejetee: { ton: 'critique', libelle: 'Rejetée' },
};

// 80. Liste du personnel (sans salaire)
function ListePersonnel() {
  const etat = useStore(rh);
  const naviguer = useNavigate();
  return (
    <Card>
      <TableauDonnees
        lignes={etat.employes}
        cle={(e) => e.id}
        recherche={(e) => `${e.nom} ${e.poste}`}
        filtres={[
          { libelle: 'Poste', options: POSTES.map((p) => ({ valeur: p, libelle: p })), garde: (e, v) => e.poste === v },
          { libelle: 'Statut', options: [{ valeur: 'actif', libelle: 'Actif' }, { valeur: 'sorti', libelle: 'Sorti' }], garde: (e, v) => e.statut === v },
          { libelle: 'Contrat', options: [{ valeur: 'mensuel', libelle: 'Mensuel' }, { valeur: 'vacataire', libelle: 'Vacataire' }], garde: (e, v) => contratActuel(e).type === v },
        ]}
        parPage={12}
        onLigne={(e) => naviguer(`/personnel/${e.id}`)}
        colonnes={[
          { cle: 'nom', libelle: 'Nom', rendu: (e) => <span className="cell-person"><Initiales nom={e.nom} /><strong>{e.nom}</strong></span> },
          { cle: 'poste', libelle: 'Poste', rendu: (e) => e.poste },
          { cle: 'contrat', libelle: 'Contrat', rendu: (e) => (contratActuel(e).type === 'mensuel' ? 'Mensuel' : 'Vacataire') },
          { cle: 'emb', libelle: 'Embauché le', rendu: (e) => dateCourte(e.embauche) },
          { cle: 'statut', libelle: 'Statut', rendu: (e) => (e.statut === 'actif' ? <Badge ton="bon">Actif</Badge> : <Badge ton="neutre">Sorti</Badge>) },
        ]}
      />
    </Card>
  );
}

// 91. Demandes de congé à décider
function CongesADecider() {
  const etat = useStore(rh);
  const lignes = [...etat.conges].sort((a) => (a.statut === 'demande' ? -1 : 1));
  return (
    <Card>
      <Tableau
        lignes={lignes}
        colonnes={[
          { cle: 'e', libelle: 'Employé', rendu: (c) => <strong>{employeParId(c.employeId, etat)?.nom}</strong> },
          { cle: 't', libelle: 'Type', rendu: (c) => c.type },
          { cle: 'd', libelle: 'Dates', rendu: (c) => `${dateCourte(c.debut)} → ${dateCourte(c.fin)}` },
          { cle: 'm', libelle: 'Motif', rendu: (c) => c.motif },
          {
            cle: 's',
            libelle: '',
            align: 'droite',
            rendu: (c) =>
              c.statut === 'demande' ? (
                <span className="row-actions">
                  <Bouton
                    variante="fantome"
                    onClick={() => {
                      if (!MODE_DEMO) return void executer(() => rhHttp.deciderConge(c.id, 'refuse'), 'Congé refusé.');
                      actionsRh.deciderConge(c.id, 'refuse');
                      notifier('Congé refusé.');
                    }}
                  >
                    Refuser
                  </Bouton>
                  <Bouton
                    variante="primaire"
                    onClick={() => {
                      if (!MODE_DEMO) return void executer(() => rhHttp.deciderConge(c.id, 'accepte'), 'Congé accepté.');
                      actionsRh.deciderConge(c.id, 'accepte');
                      notifier('Congé accepté.');
                    }}
                  >
                    Accepter
                  </Bouton>
                </span>
              ) : (
                <Badge ton={STATUT_CONGE[c.statut].ton}>{STATUT_CONGE[c.statut].libelle}</Badge>
              ),
          },
        ]}
      />
    </Card>
  );
}

// 86. Feuilles d'heures à valider (vacataires)
function FeuillesHeures() {
  const etat = useStore(rh);
  const [detail, ouvrirDetail, fermerDetail] = useOuverture<string>();
  const [rejet, ouvrirRejet, fermerRejet] = useOuverture<string>();
  const feuille = etat.feuilles.find((f) => f.id === detail);
  return (
    <Card>
      <Tableau
        lignes={etat.feuilles.filter((f) => f.statut !== 'brouillon')}
        vide="Aucune feuille soumise."
        colonnes={[
          { cle: 'e', libelle: 'Vacataire', rendu: (f) => <strong>{employeParId(f.employeId, etat)?.nom}</strong> },
          { cle: 'm', libelle: 'Mois', rendu: (f) => libelleMois(f.mois) },
          { cle: 'n', libelle: 'Séances', align: 'droite', rendu: (f) => f.seances.length },
          { cle: 'h', libelle: 'Total heures', align: 'droite', rendu: (f) => `${f.seances.reduce((s, x) => s + x.heures, 0)} h` },
          {
            cle: 'mt',
            libelle: 'Montant',
            align: 'droite',
            rendu: (f) => fcfa(montantFeuille(f, etat)),
          },
          {
            cle: 'a',
            libelle: '',
            align: 'droite',
            rendu: (f) =>
              f.statut === 'a-valider' ? (
                <span className="row-actions">
                  <Bouton variante="fantome" onClick={() => ouvrirDetail(f.id)}>
                    Détail
                  </Bouton>
                  <Bouton variante="fantome" onClick={() => ouvrirRejet(f.id)}>
                    Rejeter
                  </Bouton>
                  <Bouton
                    variante="primaire"
                    onClick={() => {
                      if (!MODE_DEMO) return void executer(() => rhHttp.deciderFeuille(f.id, 'validee'), 'Feuille d’heures validée.');
                      actionsRh.deciderFeuille(f.id, 'validee');
                      notifier('Feuille d’heures validée.');
                    }}
                  >
                    Valider
                  </Bouton>
                </span>
              ) : f.statut === 'validee' ? (
                <Badge ton="bon">Validée</Badge>
              ) : (
                <Badge ton="critique">Rejetée</Badge>
              ),
          },
        ]}
      />
      {feuille && (
        <Dialogue titre={`Séances de ${employeParId(feuille.employeId, etat)?.nom}`} fermer={fermerDetail}>
          <Tableau
            lignes={feuille.seances}
            colonnes={[
              { cle: 'd', libelle: 'Date', rendu: (s) => dateCourte(s.date) },
              { cle: 'c', libelle: 'Classe', rendu: (s) => s.classe },
              { cle: 'm', libelle: 'Matière', rendu: (s) => s.matiere },
              { cle: 'h', libelle: 'Heures', align: 'droite', rendu: (s) => `${s.heures} h` },
            ]}
          />
        </Dialogue>
      )}
      {rejet && (
        <Confirmation
          titre="Rejeter la feuille d’heures"
          motif="obligatoire"
          libelleAction="Rejeter"
          danger
          fermer={fermerRejet}
          confirmer={(m) => {
            if (!MODE_DEMO) return void executer(() => rhHttp.deciderFeuille(rejet, 'rejetee', m), 'Feuille rejetée, le vacataire est prévenu.');
            actionsRh.deciderFeuille(rejet, 'rejetee', m);
            notifier('Feuille rejetée, le vacataire est prévenu.');
          }}
        />
      )}
    </Card>
  );
}

export function PersonnelPage() {
  const etat = useStore(rh);
  const naviguer = useNavigate();
  const [onglet, setOnglet] = useState<'liste' | 'conges' | 'heures'>('liste');
  return (
    <>
      <PageHeader
        titre="Personnel"
        sousTitre={`${etat.employes.filter((e) => e.statut === 'actif').length} employés actifs`}
        actions={
          <Bouton variante="primaire" icone={UserPlus} onClick={() => naviguer('/personnel/embaucher')}>
            Embaucher
          </Bouton>
        }
      />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'liste', libelle: 'Personnel' },
          { valeur: 'conges', libelle: 'Congés à décider', compteur: etat.conges.filter((c) => c.statut === 'demande').length },
          { valeur: 'heures', libelle: 'Feuilles d’heures', compteur: etat.feuilles.filter((f) => f.statut === 'a-valider').length },
        ]}
      />
      {onglet === 'liste' && <ListePersonnel />}
      {onglet === 'conges' && <CongesADecider />}
      {onglet === 'heures' && <FeuillesHeures />}
    </>
  );
}

// 81. Fiche employé (+ 83, 84, 90)
export function FicheEmployePage() {
  const { id } = useParams();
  const etat = useStore(rh);
  const sco = useStore(scolarite);
  const [onglet, setOnglet] = useState('infos');
  const [contrat, ouvrirContrat, fermerContrat] = useOuverture();
  const [fin, ouvrirFin, fermerFin] = useOuverture();
  const [avance, ouvrirAvance, fermerAvance] = useOuverture();
  const e = employeParId(id ?? '', etat);
  if (!e) return <Vide icone={SearchX} titre="Employé introuvable" />;
  const affectations = Object.entries(etat.affectations).flatMap(([classeId, m]) =>
    Object.entries(m)
      .filter(([, emp]) => emp === e.id)
      .map(([matiere]) => ({ classe: sco.classes.find((c) => c.id === classeId)?.nom ?? classeId, matiere })),
  );
  const bulletins = etat.periodes.flatMap((p) => p.bulletins.filter((b) => b.employeId === e.id).map((b) => ({ ...b, periode: p })));
  return (
    <>
      <PageHeader
        titre={e.nom}
        sousTitre={`${e.poste} · ${e.statut === 'actif' ? 'actif' : 'sorti'}`}
        retour="/personnel"
        actions={
          e.statut === 'actif' && (
            <>
              <Bouton icone={HandCoins} onClick={() => ouvrirAvance(true)}>
                Accorder une avance
              </Bouton>
              <Bouton icone={Signature} onClick={() => ouvrirContrat(true)}>
                Signer un contrat
              </Bouton>
              <Bouton variante="danger" icone={UserMinus} onClick={() => ouvrirFin(true)}>
                Enregistrer la sortie
              </Bouton>
            </>
          )
        }
      />
      <Card>
        <Onglets
          actif={onglet}
          onChange={setOnglet}
          onglets={[
            { valeur: 'infos', libelle: 'Informations' },
            { valeur: 'contrats', libelle: 'Contrats', compteur: e.contrats.length },
            { valeur: 'affectations', libelle: 'Affectations', compteur: affectations.length },
            { valeur: 'conges', libelle: 'Congés' },
            { valeur: 'avances', libelle: 'Avances' },
            { valeur: 'bulletins', libelle: 'Bulletins' },
          ]}
        />
        <div className="tab-body">
          {onglet === 'infos' && (
            <Infos
              lignes={[
                ['Nom', e.nom],
                ['Poste', e.poste],
                ['Téléphone', e.telephone],
                ['Embauché le', dateCourte(e.embauche)],
                ['Contrat actuel', e.statut === 'sorti' ? <span className="muted">Aucun</span> : libelleContrat(contratActuel(e))],
                ['Compte de connexion', e.compte ? <Badge ton="bon">Lié</Badge> : <span className="muted">Aucun</span>],
                ...(e.sortie ? [['Sortie', `${dateCourte(e.sortie.date)} · ${e.sortie.motif}`] as [string, string]] : []),
              ]}
            />
          )}
          {onglet === 'contrats' && (
            <Tableau
              lignes={[...e.contrats].reverse()}
              colonnes={[
                { cle: 't', libelle: 'Contrat', rendu: (c) => libelleContrat(c) },
                { cle: 'd', libelle: 'Début', rendu: (c) => dateCourte(c.debut) },
                { cle: 'f', libelle: 'Fin', rendu: (c) => (c.fin ? dateCourte(c.fin) : <Badge ton="bon">En cours</Badge>) },
                { cle: 'm', libelle: 'Motif de fin', rendu: (c) => c.motifFin ?? '' },
              ]}
            />
          )}
          {onglet === 'affectations' && (
            <Tableau
              lignes={affectations}
              vide="Aucune affectation."
              colonnes={[
                { cle: 'c', libelle: 'Classe', rendu: (a) => a.classe },
                { cle: 'm', libelle: 'Matière', rendu: (a) => a.matiere },
              ]}
            />
          )}
          {onglet === 'conges' && (
            <Tableau
              lignes={etat.conges.filter((c) => c.employeId === e.id)}
              vide="Aucun congé."
              colonnes={[
                { cle: 't', libelle: 'Type', rendu: (c) => c.type },
                { cle: 'd', libelle: 'Dates', rendu: (c) => `${dateCourte(c.debut)} → ${dateCourte(c.fin)}` },
                { cle: 's', libelle: 'Statut', rendu: (c) => <Badge ton={STATUT_CONGE[c.statut].ton}>{STATUT_CONGE[c.statut].libelle}</Badge> },
              ]}
            />
          )}
          {onglet === 'avances' && (
            <>
              <p className="muted">Plafond disponible : {fcfa(plafondAvance(e.id, etat))}</p>
              <Tableau
                lignes={etat.avances.filter((a) => a.employeId === e.id)}
                vide="Aucune avance."
                colonnes={[
                  { cle: 'd', libelle: 'Date', rendu: (a) => dateCourte(a.date) },
                  { cle: 'm', libelle: 'Montant', align: 'droite', rendu: (a) => fcfa(a.montant) },
                  { cle: 'r', libelle: 'Reste à retenir', align: 'droite', rendu: (a) => fcfa(a.restant) },
                ]}
              />
            </>
          )}
          {onglet === 'bulletins' && (
            <Tableau
              lignes={bulletins}
              colonnes={[
                { cle: 'p', libelle: 'Mois', rendu: (b) => b.periode.libelle },
                { cle: 'n', libelle: 'Net', align: 'droite', rendu: (b) => fcfa(b.net) },
                { cle: 'a', libelle: '', align: 'droite', rendu: (b) => <Link to={`/personnel/${e.id}/bulletin/${b.periode.id}`}>Ouvrir</Link> },
              ]}
            />
          )}
        </div>
      </Card>
      {contrat && <SignerContrat e={e} fermer={fermerContrat} />}
      {fin && <SortieEmploye e={e} fermer={fermerFin} />}
      {avance && <AccorderAvance employeId={e.id} fermer={fermerAvance} />}
    </>
  );
}

function ChampsContrat({ c, setC }: { c: Omit<Contrat, 'id'>; setC: (c: Omit<Contrat, 'id'>) => void }) {
  return (
    <Formulaire>
      <Champ libelle="Type de contrat">
        <Choix
          valeur={c.type}
          onChange={(type) => setC({ ...c, type, salaire: type === 'mensuel' ? 150_000 : 3_500 })}
          options={[
            { valeur: 'mensuel', libelle: 'Mensuel' },
            { valeur: 'vacataire', libelle: 'Vacataire (à l’heure)' },
          ]}
        />
      </Champ>
      <Champ libelle={c.type === 'mensuel' ? 'Salaire mensuel (FCFA)' : 'Taux horaire (FCFA)'}>
        <Nombre valeur={c.salaire} onChange={(v) => setC({ ...c, salaire: Number(v) || 0 })} min={0} etape={c.type === 'mensuel' ? 5000 : 250} />
      </Champ>
      <Champ libelle="Date de début">
        <Texte type="date" valeur={c.debut} onChange={(debut) => setC({ ...c, debut })} />
      </Champ>
      <Champ libelle="Date de fin (facultative)">
        <Texte type="date" valeur={c.fin ?? ''} onChange={(fin) => setC({ ...c, fin: fin || undefined })} />
      </Champ>
    </Formulaire>
  );
}

// 83. Signer un contrat
function SignerContrat({ e, fermer }: { e: Employe; fermer: () => void }) {
  const [c, setC] = useState<Omit<Contrat, 'id'>>({ type: contratActuel(e).type, salaire: contratActuel(e).salaire, debut: '2027-01-01' });
  return (
    <Dialogue
      titre={`Nouveau contrat — ${e.nom}`}
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={c.salaire <= 0}
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => rhHttp.signerContrat(e.id, c), 'Contrat signé ; le précédent prend fin à cette date.').then((ok) => ok && fermer());
              actionsRh.signerContrat(e.id, c);
              notifier('Contrat signé ; le précédent prend fin à cette date.');
              fermer();
            }}
          >
            Signer
          </Bouton>
        </>
      }
    >
      <ChampsContrat c={c} setC={setC} />
    </Dialogue>
  );
}

// 84, 175. Sortie d'un employé
const MOTIFS_SORTIE = ['Démission', 'Fin de contrat', 'Licenciement', 'Retraite', 'Décès', 'Autre'];

function SortieEmploye({ e, fermer }: { e: Employe; fermer: () => void }) {
  const { ecole } = useSession();
  const [date, setDate] = useState(AUJOURDHUI);
  const [motif, setMotif] = useState('Démission');
  const [precision, setPrecision] = useState('');
  const impact = impactSortie(e.id);
  const erreurDate = date > AUJOURDHUI ? 'La sortie s’enregistre à sa date effective : aujourd’hui ou avant.' : date < e.embauche ? 'Avant la date d’embauche.' : undefined;
  const motifFinal = motif === 'Autre' ? precision.trim() : precision.trim() ? `${motif} : ${precision.trim()}` : motif;
  const valide = !!date && !erreurDate && motifFinal.length >= 3;
  return (
    <Dialogue
      titre={`Sortie de ${e.nom}`}
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="danger"
            desactive={!valide}
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => rhHttp.enregistrerSortie(e.id, date), `Sortie de ${e.nom} enregistrée.`).then((ok) => ok && fermer());
              actionsRh.enregistrerSortie(e.id, date, motifFinal, ecole?.id ?? 'e-calavi');
              notifier(`Sortie de ${e.nom} enregistrée.`);
              fermer();
            }}
          >
            Enregistrer la sortie
          </Bouton>
        </>
      }
    >
      <Formulaire>
        <Champ libelle="Date de sortie" erreur={erreurDate}>
          <Texte type="date" valeur={date} onChange={setDate} />
        </Champ>
        <Champ libelle="Motif">
          <Choix valeur={motif} onChange={setMotif} options={MOTIFS_SORTIE.map((m) => ({ valeur: m, libelle: m }))} />
        </Champ>
        <Champ libelle={motif === 'Autre' ? 'Précisez (obligatoire)' : 'Précision (facultatif)'} large>
          <Texte valeur={precision} onChange={setPrecision} />
        </Champ>
      </Formulaire>
      <h3 className="small-title">Ce qui va changer</h3>
      <ul className="consequences">
        <li>
          {impact.contrats.length === 0
            ? 'Aucun contrat en cours.'
            : `${impact.contrats.length === 1 ? 'Le contrat en cours prend fin' : `Les ${impact.contrats.length} contrats en cours prennent fin`} à cette date (${impact.contrats.map((c) => libelleContrat(c)).join(' ; ')}).`}
        </li>
        <li>{impact.affectations.length === 0 ? 'Aucune affectation à libérer.' : `Affectations libérées, à réattribuer : ${impact.affectations.join(', ')}.`}</li>
        <li>
          {impact.compte
            ? `Accès retirés : ${impact.compte.nom} ne peut plus se connecter à ${ecole?.nom ?? 'l’école'} (ses éventuels accès à d’autres écoles ou comme parent restent).`
            : 'Aucun compte de connexion lié.'}
        </li>
      </ul>
    </Dialogue>
  );
}

// 90. Accorder une avance
function AccorderAvance({ employeId, fermer, choix }: { employeId?: string; fermer: () => void; choix?: boolean }) {
  const etat = rh.lire();
  const [id, setId] = useState(employeId ?? '');
  const [montant, setMontant] = useState<number | ''>('');
  const plafond = id ? plafondAvance(id, etat) : 0;
  const ok = typeof montant === 'number' && montant > 0 && montant <= plafond;
  return (
    <Dialogue
      titre="Accorder une avance"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!ok}
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => rhHttp.accorderAvance(id, montant as number), 'Avance accordée : elle sera retenue sur la prochaine paie.').then((ok) => ok && fermer());
              actionsRh.accorderAvance(id, montant as number);
              notifier('Avance accordée : elle sera retenue sur la prochaine paie.');
              fermer();
            }}
          >
            Accorder
          </Bouton>
        </>
      }
    >
      {choix && (
        <Champ libelle="Employé">
          <Choix
            valeur={id}
            onChange={setId}
            vide="Choisir…"
            options={etat.employes.filter((e) => e.statut === 'actif').map((e) => ({ valeur: e.id, libelle: `${e.nom} — ${e.poste}` }))}
          />
        </Champ>
      )}
      {id && <p className="callout callout-info">Plafond restant : {fcfa(plafond)} (50 % du salaire, moins les avances en cours).</p>}
      <Champ libelle="Montant (FCFA)" erreur={typeof montant === 'number' && montant > plafond ? 'Dépasse le plafond.' : undefined}>
        <Nombre valeur={montant} onChange={setMontant} min={0} etape={5000} />
      </Champ>
    </Dialogue>
  );
}

// 82. Embaucher un employé
export function EmbaucherPage() {
  const naviguer = useNavigate();
  const utilisateurs = useStore(comptesStore).comptes.filter((c) => c.id !== 'c-demo' && c.rattachements.some((r) => r.ecoleId === 'e-calavi'));
  const [etape, setEtape] = useState(0);
  const [f, setF] = useState({ nom: '', poste: 'Enseignant', telephone: '+229 01 ', compte: '' });
  const [c, setC] = useState<Omit<Contrat, 'id'>>({ type: 'mensuel', salaire: 150_000, debut: '2027-01-04' });
  return (
    <>
      <PageHeader titre="Embaucher un employé" retour="/personnel" />
      <Card>
        <Etapes etapes={['Identité', 'Contrat']} courante={etape} />
        {etape === 0 ? (
          <Formulaire>
            <Champ libelle="Nom complet">
              <Texte valeur={f.nom} onChange={(nom) => setF({ ...f, nom })} />
            </Champ>
            <Champ libelle="Poste">
              <Choix valeur={f.poste} onChange={(poste) => setF({ ...f, poste })} options={POSTES.map((p) => ({ valeur: p, libelle: p }))} />
            </Champ>
            <Champ libelle="Téléphone">
              <Texte type="tel" valeur={f.telephone} onChange={(telephone) => setF({ ...f, telephone })} />
            </Champ>
            <Champ libelle="Compte existant (facultatif)" aide="Lier l’employé à un compte de connexion de l’école">
              <Choix valeur={f.compte} onChange={(compte) => setF({ ...f, compte })} vide="Aucun" options={utilisateurs.map((u) => ({ valeur: u.id, libelle: `${u.nom} — ${u.telephone}` }))} />
            </Champ>
          </Formulaire>
        ) : (
          <ChampsContrat c={c} setC={setC} />
        )}
        <div className="wizard-actions">
          {etape === 1 && <Bouton onClick={() => setEtape(0)}>Précédent</Bouton>}
          {etape === 0 ? (
            <Bouton variante="primaire" desactive={f.nom.trim().length < 3} onClick={() => setEtape(1)}>
              Suivant
            </Bouton>
          ) : (
            <Bouton
              variante="primaire"
              desactive={c.salaire <= 0}
              onClick={() => {
                if (!MODE_DEMO) {
                  void executer(() => rhHttp.embaucher({ nom: f.nom.trim(), poste: f.poste }, c), `${f.nom} embauché(e).`).then((cree) => cree && naviguer(`/personnel/${cree}`));
                  return;
                }
                const id = actionsRh.embaucher({ nom: f.nom.trim(), poste: f.poste, telephone: f.telephone, compte: f.compte || undefined }, c);
                notifier(`${f.nom} embauché(e).`);
                naviguer(`/personnel/${id}`);
              }}
            >
              Embaucher
            </Bouton>
          )}
        </div>
      </Card>
    </>
  );
}

// 85. Affectations des enseignants
export function AffectationsPage() {
  const etat = useStore(rh);
  const sco = useStore(scolarite);
  const classes = sco.classes.filter((c) => !['Maternelle', 'CI', 'CP', 'CE1', 'CE2', 'CM1', 'CM2'].includes(c.niveau));
  const enseignants = etat.employes.filter((e) => e.poste === 'Enseignant' && e.statut === 'actif');
  const vides = classes.reduce((s, c) => s + MATIERES_SECONDAIRE.filter((m) => !etat.affectations[c.id]?.[m]).length, 0);
  return (
    <>
      <PageHeader titre="Affectations des enseignants" sousTitre="Collège et lycée · 2026-2027" actions={vides > 0 ? <Badge ton="attention">{vides} cases sans enseignant</Badge> : <Badge ton="bon">Complet</Badge>} />
      <Card>
        <div className="table-wrap">
          <table className="matrix">
            <thead>
              <tr>
                <th>Classe</th>
                {MATIERES_SECONDAIRE.map((m) => (
                  <th key={m}>{m}</th>
                ))}
              </tr>
            </thead>
            <tbody>
              {classes.map((c) => (
                <tr key={c.id}>
                  <td>
                    <strong>{c.nom}</strong>
                  </td>
                  {MATIERES_SECONDAIRE.map((m) => {
                    const v = etat.affectations[c.id]?.[m] ?? '';
                    return (
                      <td key={m} className={v ? '' : 'cell-empty'}>
                        <select
                          className="input input-cell"
                          value={v}
                          aria-label={`${c.nom} ${m}`}
                          onChange={(ev) => {
                            if (!MODE_DEMO) {
                              const choisi = ev.target.value || null;
                              void executer(() => rhHttp.affecter(c.id, m, choisi), choisi ? `${employeParId(choisi, etat)?.nom} affecté(e) en ${m}, ${c.nom}.` : `Affectation retirée (${m}, ${c.nom}).`);
                              return;
                            }
                            actionsRh.affecter(c.id, m, ev.target.value || null);
                            notifier(ev.target.value ? `${employeParId(ev.target.value, etat)?.nom} affecté(e) en ${m}, ${c.nom}.` : `Affectation retirée (${m}, ${c.nom}).`);
                          }}
                        >
                          <option value="">— Non affecté —</option>
                          {enseignants.map((e) => (
                            <option key={e.id} value={e.id}>
                              {e.nom}
                            </option>
                          ))}
                        </select>
                      </td>
                    );
                  })}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </Card>
    </>
  );
}

// 87. Périodes de paie (+ avances, feuilles d'heures)
export function PaiePage() {
  const etat = useStore(rh);
  const naviguer = useNavigate();
  const [onglet, setOnglet] = useState<'periodes' | 'avances' | 'heures'>('periodes');
  const [avance, ouvrirAvance, fermerAvance] = useOuverture();
  return (
    <>
      <PageHeader
        titre="Paie"
        actions={
          <Bouton icone={HandCoins} onClick={() => ouvrirAvance(true)}>
            Accorder une avance
          </Bouton>
        }
      />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'periodes', libelle: 'Périodes de paie' },
          { valeur: 'avances', libelle: 'Avances', compteur: etat.avances.length },
          { valeur: 'heures', libelle: 'Feuilles d’heures', compteur: etat.feuilles.filter((f) => f.statut === 'a-valider').length },
        ]}
      />
      {onglet === 'periodes' && (
        <Card>
          <TableauDonnees
            lignes={etat.periodes}
            cle={(p) => p.id}
            onLigne={(p) => naviguer(`/paie/${p.id}`)}
            colonnes={[
              { cle: 'm', libelle: 'Mois', rendu: (p) => <strong>{p.libelle}</strong> },
              { cle: 'b', libelle: 'Bulletins', align: 'droite', rendu: (p) => p.bulletins.length },
              { cle: 'ms', libelle: 'Masse salariale', align: 'droite', rendu: (p) => fcfa(masse(p)) },
              { cle: 's', libelle: 'Statut', rendu: (p) => <Badge ton={STATUT_PAIE[p.statut].ton}>{STATUT_PAIE[p.statut].libelle}</Badge> },
            ]}
          />
        </Card>
      )}
      {onglet === 'avances' && (
        <Card>
          <Tableau
            lignes={etat.avances}
            vide="Aucune avance en cours."
            colonnes={[
              { cle: 'e', libelle: 'Employé', rendu: (a) => <strong>{employeParId(a.employeId, etat)?.nom}</strong> },
              { cle: 'd', libelle: 'Date', rendu: (a) => dateCourte(a.date) },
              { cle: 'm', libelle: 'Montant', align: 'droite', rendu: (a) => fcfa(a.montant) },
              { cle: 'r', libelle: 'Reste à retenir', align: 'droite', rendu: (a) => fcfa(a.restant) },
            ]}
          />
        </Card>
      )}
      {onglet === 'heures' && <FeuillesHeures />}
      {avance && <AccorderAvance fermer={fermerAvance} choix />}
    </>
  );
}

// 88. Détail d'une période de paie
export function PeriodePaiePage() {
  const { id } = useParams();
  const etat = useStore(rh);
  const [confirm, ouvrirConfirm, fermerConfirm] = useOuverture<'validee' | 'payee'>();
  const p = etat.periodes.find((x) => x.id === id);
  if (!p) return <Vide icone={SearchX} titre="Période introuvable" />;
  const avances = p.bulletins.reduce((s, b) => s + b.avances, 0);
  const negatifs = bulletinsNegatifs(p);
  const primes = p.bulletins.reduce((s, b) => s + totalPrimes(b), 0);
  const retenues = p.bulletins.reduce((s, b) => s + totalRetenues(b), 0);
  return (
    <>
      <PageHeader
        titre={`Paie — ${p.libelle}`}
        retour="/paie"
        actions={
          <>
            <Badge ton={STATUT_PAIE[p.statut].ton}>{STATUT_PAIE[p.statut].libelle}</Badge>
            {(p.statut === 'a-preparer' || p.statut === 'preparee') && (
              <Bouton
                onClick={() => {
                  if (!MODE_DEMO) return void executer(() => rhHttp.preparerPaie(p.mois), 'Bulletins calculés.');
                  actionsRh.preparerPaie(p.id);
                  notifier('Bulletins recalculés.');
                }}
              >
                Préparer
              </Bouton>
            )}
            {p.statut === 'preparee' && (
              <Bouton variante="primaire" icone={BadgeCheck} desactive={negatifs.length > 0} titre={negatifs.length ? 'Un bulletin a un net négatif' : undefined} onClick={() => ouvrirConfirm('validee')}>
                Valider
              </Bouton>
            )}
            {p.statut === 'validee' && (
              <Bouton variante="primaire" onClick={() => ouvrirConfirm('payee')}>
                Marquer payée
              </Bouton>
            )}
          </>
        }
      />
      <Grille colonnes={4}>
        <StatTile libelle="Masse salariale brute" valeur={entier(masse(p))} unite="FCFA" />
        <StatTile libelle="Primes" valeur={entier(primes)} unite="FCFA" />
        <StatTile libelle="Avances et retenues" valeur={entier(avances + retenues)} unite="FCFA" />
        <StatTile libelle="Net à verser" valeur={entier(netAVerser(p))} unite="FCFA" detail={`${p.bulletins.length} bulletins`} />
      </Grille>
      {negatifs.length > 0 && (
        <p className="callout callout-critique mt">
          Net négatif pour {negatifs.map((b) => employeParId(b.employeId, etat)?.nom).join(', ')} : corrigez les retenues avant de valider la paie.
        </p>
      )}
      <Card className="mt">
        <TableauDonnees
          lignes={p.bulletins}
          cle={(b) => b.employeId}
          recherche={(b) => employeParId(b.employeId, etat)?.nom ?? ''}
          parPage={12}
          colonnes={[
            { cle: 'e', libelle: 'Employé', rendu: (b) => <strong>{employeParId(b.employeId, etat)?.nom}</strong> },
            { cle: 'p', libelle: 'Poste', rendu: (b) => employeParId(b.employeId, etat)?.poste },
            { cle: 'br', libelle: 'Brut', align: 'droite', rendu: (b) => fcfa(b.brut) },
            { cle: 'pr', libelle: 'Primes', align: 'droite', rendu: (b) => (totalPrimes(b) ? fcfa(totalPrimes(b)) : '—') },
            { cle: 'av', libelle: 'Avances et retenues', align: 'droite', rendu: (b) => (b.avances + totalRetenues(b) ? fcfa(b.avances + totalRetenues(b)) : '—') },
            { cle: 'n', libelle: 'Net', align: 'droite', rendu: (b) => (b.net < 0 ? <Badge ton="critique">{fcfa(b.net)}</Badge> : <strong>{fcfa(b.net)}</strong>) },
            { cle: 'o', libelle: '', align: 'droite', rendu: (b) => <Link to={`/paie/${p.id}/bulletin/${b.employeId}`}>Bulletin</Link> },
          ]}
        />
      </Card>
      {confirm && (
        <Confirmation
          titre={confirm === 'validee' ? 'Valider la paie' : 'Marquer la paie comme payée'}
          message={confirm === 'validee' ? 'Les bulletins ne seront plus recalculés.' : 'Une dépense « Paie » sera enregistrée en finance et les avances soldées.'}
          libelleAction={confirm === 'validee' ? 'Valider' : 'Marquer payée'}
          fermer={fermerConfirm}
          confirmer={() => {
            if (!MODE_DEMO && (confirm === 'validee' || confirm === 'payee')) {
              void executer(() => rhHttp.changerStatutPaie(p.mois, confirm), confirm === 'validee' ? 'Paie validée.' : 'Paie marquée payée.');
              return;
            }
            if (!actionsRh.changerStatutPaie(p.id, confirm)) {
              notifier('Validation impossible : un bulletin a un net négatif.');
              return;
            }
            notifier(confirm === 'validee' ? 'Paie validée.' : 'Paie marquée payée.');
          }}
        />
      )}
    </>
  );
}

// 89. Aperçu d'un bulletin de paie
export function BulletinPaiePage({ retourBase }: { retourBase: 'paie' | 'personnel' | 'heures' }) {
  const params = useParams();
  const etat = useStore(rh);
  const periodeId = retourBase === 'paie' ? params.id : params.periodeId;
  const employeId = retourBase === 'paie' ? params.employeId : retourBase === 'heures' ? MOI_ENSEIGNANT : params.id;
  const p = etat.periodes.find((x) => x.id === periodeId);
  const e = employeParId(employeId ?? '', etat);
  const b = p?.bulletins.find((x) => x.employeId === employeId);
  if (!p || !e || !b) return <Vide icone={SearchX} titre="Bulletin introuvable" />;
  const c = contratActuel(e);
  const retour = retourBase === 'paie' ? `/paie/${p.id}` : retourBase === 'heures' ? '/heures' : `/personnel/${e.id}`;
  return (
    <>
      <PageHeader titre={`Bulletin de paie — ${p.libelle}`} sousTitre={e.nom} retour={retour} actions={<Bouton variante="primaire" icone={Printer} onClick={() => window.print()}>Imprimer</Bouton>} />
      {retourBase === 'paie' && p.statut === 'preparee' && <PrimesRetenues periodeId={p.id} employeId={e.id} />}
      <Feuille>
        <EnteteEcole ecole="Complexe scolaire Les Lauriers — Abomey-Calavi" sousTitre="N° employeur CNSS : 02-114-7788" />
        <h3>BULLETIN DE PAIE — {p.libelle.toUpperCase()}</h3>
        <table>
          <tbody>
            <tr>
              <th>Employé</th>
              <td>{e.nom}</td>
              <th>Poste</th>
              <td>{e.poste}</td>
            </tr>
            <tr>
              <th>Contrat</th>
              <td>{c.type === 'mensuel' ? 'Mensuel' : 'Vacataire'}</td>
              <th>Entrée</th>
              <td>{dateCourte(e.embauche)}</td>
            </tr>
          </tbody>
        </table>
        <h4>Éléments de paie</h4>
        <table>
          <thead>
            <tr>
              <th>Libellé</th>
              <th className="num">Base</th>
              <th className="num">Montant</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td>{c.type === 'mensuel' ? 'Salaire de base' : 'Heures effectuées'}</td>
              <td className="num">{c.type === 'mensuel' ? '1 mois' : `${b.brut / c.salaire} h × ${fcfa(c.salaire)}`}</td>
              <td className="num">{fcfa(b.brut)}</td>
            </tr>
            {(b.elements ?? [])
              .filter((x) => x.type === 'prime')
              .map((x) => (
                <tr key={x.id}>
                  <td>{x.libelle}</td>
                  <td className="num" />
                  <td className="num">{fcfa(x.montant)}</td>
                </tr>
              ))}
            {(b.elements ?? [])
              .filter((x) => x.type === 'retenue')
              .map((x) => (
                <tr key={x.id}>
                  <td>{x.libelle}</td>
                  <td className="num" />
                  <td className="num">− {fcfa(x.montant)}</td>
                </tr>
              ))}
            <tr>
              <td>Retenue sur avance</td>
              <td className="num" />
              <td className="num">{b.avances ? `− ${fcfa(b.avances)}` : '0 FCFA'}</td>
            </tr>
            <tr>
              <td>
                <strong>Net à payer</strong>
              </td>
              <td />
              <td className="num">
                <strong>{fcfa(b.net)}</strong>
              </td>
            </tr>
          </tbody>
        </table>
        {b.net >= 0 && <p className="small">Arrêté à la somme de {enLettres(b.net)} francs CFA.</p>}
        <div className="paper-foot">
          <div className="small">Fait à Abomey-Calavi, le {dateCourte(AUJOURDHUI)}</div>
          <div className="small">Le fondateur</div>
        </div>
      </Feuille>
    </>
  );
}

// 176. Primes et retenues d'un bulletin (paie préparée, avant validation)
function PrimesRetenues({ periodeId, employeId }: { periodeId: string; employeId: string }) {
  const etat = useStore(rh);
  const b = etat.periodes.find((x) => x.id === periodeId)?.bulletins.find((x) => x.employeId === employeId);
  const [type, setType] = useState<ElementPaie['type']>('prime');
  const [libelle, setLibelle] = useState('');
  const [montant, setMontant] = useState<number | ''>('');
  if (!b) return null;
  const valide = libelle.trim().length >= 2 && typeof montant === 'number' && montant > 0;
  const apercu = valide ? calculerNet({ ...b, elements: [...(b.elements ?? []), { id: '', type, libelle, montant: montant as number }] }) : null;
  return (
    <Card titre="Primes et retenues" sousTitre="Modifiables tant que la paie n’est pas validée" className="no-print mb">
      <Tableau
        lignes={b.elements ?? []}
        vide="Aucune prime ni retenue sur ce bulletin."
        colonnes={[
          { cle: 't', libelle: 'Type', rendu: (x) => <Badge ton={x.type === 'prime' ? 'bon' : 'attention'}>{x.type === 'prime' ? 'Prime' : 'Retenue'}</Badge> },
          { cle: 'l', libelle: 'Libellé', rendu: (x) => x.libelle },
          { cle: 'm', libelle: 'Montant', align: 'droite', rendu: (x) => (x.type === 'prime' ? fcfa(x.montant) : `− ${fcfa(x.montant)}`) },
          {
            cle: 'a',
            libelle: '',
            align: 'droite',
            rendu: (x) => (
              <Bouton
                variante="fantome"
                icone={Trash2}
                titre={`Retirer « ${x.libelle} »`}
                onClick={() =>
                  MODE_DEMO ? actionsRh.retirerElementPaie(periodeId, employeId, x.id) : void reussir(() => rhHttp.retirerElement(periodeId, employeId, x.id), 'Élément retiré.')
                }
              >
                {''}
              </Bouton>
            ),
          },
        ]}
      />
      <div className="form form-3 ajout-element mt">
        <Champ libelle="Type">
          <Choix valeur={type} onChange={setType} options={[{ valeur: 'prime', libelle: 'Prime' }, { valeur: 'retenue', libelle: 'Retenue' }]} />
        </Champ>
        <Champ libelle="Libellé">
          <Texte valeur={libelle} onChange={setLibelle} placeholder={type === 'prime' ? 'Prime de rendement' : 'Absence non justifiée'} />
        </Champ>
        <Champ libelle="Montant (FCFA)">
          <Nombre valeur={montant} onChange={setMontant} min={0} etape={1000} />
        </Champ>
      </div>
      <div className="toolbar">
        <Bouton
          icone={Plus}
          desactive={!valide}
          onClick={() => {
            if (!MODE_DEMO)
              return void reussir(() => rhHttp.ajouterElement(periodeId, employeId, { type, libelle, montant: montant as number }), type === 'prime' ? 'Prime ajoutée.' : 'Retenue ajoutée.').then((ok) => {
                if (!ok) return;
                setLibelle('');
                setMontant('');
              });
            if (actionsRh.ajouterElementPaie(periodeId, employeId, { type, libelle, montant: montant as number })) {
              notifier(type === 'prime' ? 'Prime ajoutée.' : 'Retenue ajoutée.');
              setLibelle('');
              setMontant('');
            }
          }}
        >
          Ajouter
        </Bouton>
        <span className="spacer" />
        <span className="small">
          Net : <strong>{fcfa(b.net)}</strong>
          {apercu !== null && <> → {fcfa(apercu)}</>}
        </span>
      </div>
      {b.net < 0 && <p className="callout callout-critique">Net négatif : la paie ne pourra pas être validée tant que les retenues dépassent le salaire.</p>}
      {apercu !== null && apercu < 0 && b.net >= 0 && <p className="callout callout-attention">Avec cette retenue, le net deviendrait négatif.</p>}
    </Card>
  );
}

// 177. Feuille d'heures du vacataire : brouillon, soumission, correction après rejet
/** Aujourd'hui pour le mois en cours, sinon le dernier jour du mois de la feuille. */
function dateParDefaut(mois: string) {
  if (AUJOURDHUI.startsWith(mois)) return AUJOURDHUI;
  const [a, m] = mois.split('-').map(Number);
  return `${mois}-${String(new Date(Date.UTC(a, m, 0)).getUTCDate()).padStart(2, '0')}`;
}

function MaFeuilleHeures({ employe }: { employe: Employe }) {
  const etat = useStore(rh);
  const sco = useStore(scolarite);
  const miennes = etat.feuilles.filter((f) => f.employeId === employe.id).sort((a, b) => b.mois.localeCompare(a.mois));
  const initiale = miennes.find((f) => f.statut === 'rejetee') ?? miennes[0];
  const [id, setIdBrut] = useState(initiale?.id ?? '');
  const [soumission, ouvrirSoumission, fermerSoumission] = useOuverture();
  const [ajout, setAjout] = useState<SeanceFeuille>({ date: dateParDefaut(initiale?.mois ?? AUJOURDHUI.slice(0, 7)), classe: '3e A', matiere: 'Mathématiques (soutien)', heures: 2 });
  const setId = (v: string) => {
    setIdBrut(v);
    const x = miennes.find((m) => m.id === v);
    if (x) setAjout({ ...ajout, date: dateParDefaut(x.mois) });
  };
  const f = miennes.find((x) => x.id === id);
  const taux = contratVacataire(employe)?.salaire ?? 0;
  if (!f) return <Vide icone={FileText} titre="Aucune feuille d’heures" />;
  const modifiable = f.statut === 'brouillon' || f.statut === 'rejetee';
  const statut = STATUT_FEUILLE[f.statut];
  const erreurAjout = !ajout.date.startsWith(f.mois) ? `Date hors de ${libelleMois(f.mois).toLowerCase()}.` : ajout.date > AUJOURDHUI ? 'Séance pas encore faite.' : undefined;
  return (
    <Card
      titre={`Feuille d’heures — ${libelleMois(f.mois)}`}
      sousTitre={`${contratVacataire(employe)?.poste ?? 'Vacation'} · ${fcfa(taux)} de l’heure`}
      action={
        <div className="row-actions">
          {miennes.length > 1 && (
            <span aria-label="Mois de la feuille">
              <Choix valeur={id} onChange={setId} options={miennes.map((x) => ({ valeur: x.id, libelle: `${libelleMois(x.mois)} · ${STATUT_FEUILLE[x.statut].libelle}` }))} />
            </span>
          )}
          <Badge ton={statut.ton}>{statut.libelle}</Badge>
        </div>
      }
    >
      {f.statut === 'rejetee' && <p className="callout callout-critique">Rejetée par la direction : {f.motif} Corrigez la feuille puis soumettez-la à nouveau.</p>}
      {f.statut === 'a-valider' && <p className="callout callout-info">Soumise le {dateCourte(f.soumiseLe ?? AUJOURDHUI)} : en attente de validation, elle n’est plus modifiable.</p>}
      {f.statut === 'validee' && <p className="callout callout-info">Validée : elle sera payée avec la paie du mois.</p>}
      <Tableau
        lignes={f.seances.map((x, i) => ({ ...x, i }))}
        vide="Aucune séance pour l’instant."
        colonnes={[
          { cle: 'd', libelle: 'Date', rendu: (x) => dateCourte(x.date) },
          { cle: 'c', libelle: 'Classe', rendu: (x) => x.classe },
          { cle: 'm', libelle: 'Matière', rendu: (x) => x.matiere },
          { cle: 'h', libelle: 'Heures', align: 'droite', rendu: (x) => `${x.heures} h` },
          {
            cle: 'a',
            libelle: '',
            align: 'droite',
            rendu: (x) =>
              modifiable && (
                <Bouton variante="fantome" onClick={() => actionsRh.majSeances(f.id, f.seances.filter((_, j) => j !== x.i))}>
                  Retirer
                </Bouton>
              ),
          },
        ]}
      />
      {modifiable && (
        <div className="ajout-seance">
          <Champ libelle="Date" erreur={erreurAjout}>
            <Texte type="date" valeur={ajout.date} onChange={(date) => setAjout({ ...ajout, date })} />
          </Champ>
          <Champ libelle="Classe">
            <Choix valeur={ajout.classe} onChange={(classe) => setAjout({ ...ajout, classe })} options={sco.classes.map((c) => ({ valeur: c.nom, libelle: c.nom }))} />
          </Champ>
          <Champ libelle="Heures">
            <Nombre valeur={ajout.heures} onChange={(h) => setAjout({ ...ajout, heures: h === '' ? 0 : h })} min={1} max={4} />
          </Champ>
          <Bouton
            desactive={!!erreurAjout || ajout.heures < 1 || ajout.heures > 4}
            onClick={() => actionsRh.majSeances(f.id, [...f.seances, ajout].sort((a, b) => a.date.localeCompare(b.date)))}
          >
            Ajouter la séance
          </Bouton>
        </div>
      )}
      <div className="row-actions mt">
        <span className="muted">
          Total : <strong>{heuresFeuille(f)} h</strong> · {fcfa(montantFeuille(f, etat))}
        </span>
        {modifiable && (
          <Bouton variante="primaire" icone={Send} desactive={f.seances.length === 0} onClick={() => ouvrirSoumission(true)}>
            {f.statut === 'rejetee' ? 'Soumettre à nouveau' : 'Soumettre'}
          </Bouton>
        )}
      </div>
      {soumission && (
        <Confirmation
          titre={`Soumettre la feuille de ${libelleMois(f.mois).toLowerCase()} ?`}
          message={`${f.seances.length} séance${f.seances.length > 1 ? 's' : ''}, ${heuresFeuille(f)} h, soit ${fcfa(montantFeuille(f, etat))}.`}
          consequences={['La direction la valide ou la rejette avec un motif.', 'Vous ne pourrez plus la modifier en attendant sa décision.']}
          libelleAction="Soumettre"
          fermer={fermerSoumission}
          confirmer={() => {
            actionsRh.soumettreFeuille(f.id);
            notifier('Feuille d’heures soumise à la direction.');
          }}
        />
      )}
    </Card>
  );
}

const MOIS_PRECEDENT = (() => {
  const [a, m] = AUJOURDHUI.slice(0, 7).split('-').map(Number);
  return m === 1 ? `${a - 1}-12` : `${a}-${String(m - 1).padStart(2, '0')}`;
})();

const STATUT_MA_FEUILLE: Record<MaFeuilleApi['statut'], { ton: Ton; libelle: string }> = {
  Vide: { ton: 'neutre', libelle: 'Aucune séance' },
  Brouillon: { ton: 'info', libelle: 'Brouillon' },
  Soumise: { ton: 'attention', libelle: 'À valider par la direction' },
  Validee: { ton: 'bon', libelle: 'Validée' },
};

/** Feuille d'heures du vacataire connecté, lue sur le serveur : séances faites, soumission à la direction. */
function MaFeuilleServeur() {
  const [mois, setMois] = useState(AUJOURDHUI.slice(0, 7));
  const [feuille, setFeuille] = useState<MaFeuilleApi | null>(null);
  const [soumission, ouvrirSoumission, fermerSoumission] = useOuverture();
  const sco = useStore(scolarite);
  const charger = (m: string) => void executer(async () => setFeuille(await rhHttp.maFeuille(m)));
  useEffect(() => charger(mois), [mois]);
  const heures = (feuille?.totalMinutes ?? 0) / 60;
  return (
    <Card
      titre="Ma feuille d’heures"
      action={
        <Choix
          valeur={mois}
          onChange={setMois}
          options={[
            { valeur: AUJOURDHUI.slice(0, 7), libelle: libelleMois(AUJOURDHUI.slice(0, 7)) },
            { valeur: MOIS_PRECEDENT, libelle: libelleMois(MOIS_PRECEDENT) },
          ]}
        />
      }
    >
      {feuille && <Badge ton={STATUT_MA_FEUILLE[feuille.statut].ton}>{STATUT_MA_FEUILLE[feuille.statut].libelle}</Badge>}
      {feuille?.motifRejet && feuille.statut === 'Brouillon' && <p className="callout callout-critique mt">Rejetée : {feuille.motifRejet}</p>}
      <Tableau
        lignes={feuille?.lignes ?? []}
        vide="Aucune séance faite ce mois-ci."
        colonnes={[
          { cle: 'd', libelle: 'Date', rendu: (x) => dateCourte(x.date) },
          { cle: 'c', libelle: 'Classe', rendu: (x) => sco.classes.find((c) => c.id === x.classeId)?.nom ?? '—' },
          { cle: 'h', libelle: 'Heures', align: 'droite', rendu: (x) => `${(x.minutes / 60).toLocaleString('fr-FR')} h` },
        ]}
      />
      <div className="row-actions mt">
        <span className="muted">
          Total : <strong>{heures.toLocaleString('fr-FR')} h</strong>
        </span>
        {feuille?.statut === 'Brouillon' && (
          <Bouton variante="primaire" icone={Send} desactive={feuille.lignes.length === 0} onClick={() => ouvrirSoumission(true)}>
            {feuille.motifRejet ? 'Soumettre à nouveau' : 'Soumettre'}
          </Bouton>
        )}
      </div>
      {soumission && (
        <Confirmation
          titre={`Soumettre la feuille de ${libelleMois(mois).toLowerCase()} ?`}
          message={`${feuille?.lignes.length ?? 0} séance(s), ${heures.toLocaleString('fr-FR')} h.`}
          consequences={['La direction la valide ou la rejette avec un motif.', 'Les séances viennent de l’emploi du temps : rien à saisir.']}
          libelleAction="Soumettre"
          fermer={fermerSoumission}
          confirmer={() => void reussir(() => rhHttp.soumettreMaFeuille(mois), 'Feuille d’heures soumise à la direction.').then((ok) => ok && charger(mois))}
        />
      )}
    </Card>
  );
}

// 92-94. Espace de l'employé connecté (enseignant)
export function MesHeuresPage() {
  const etat = useStore(rh);
  const [onglet, setOnglet] = useState<'heures' | 'feuille' | 'bulletins' | 'conges'>('heures');
  const [demande, ouvrirDemande, fermerDemande] = useOuverture();
  const moi = employeParId(MOI_ENSEIGNANT, etat);
  // Mode http : le dossier de l'employé connecté n'est pas chargé ; sa feuille du mois l'est.
  if (!moi)
    return MODE_DEMO ? (
      <Vide icone={SearchX} titre="Dossier du personnel indisponible" texte="Vos heures, bulletins et congés s’afficheront ici." />
    ) : (
      <>
        <PageHeader titre="Mes heures" />
        <MaFeuilleServeur />
      </>
    );
  const semaines = heuresParSemaine(moi.id);
  const total = semaines.reduce((s, x) => s + x.heures, 0);
  return (
    <>
      <PageHeader
        titre="Mes heures"
        sousTitre={moi.nom}
        actions={
          <Bouton icone={CalendarPlus} onClick={() => ouvrirDemande(true)}>
            Demander un congé
          </Bouton>
        }
      />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'heures', libelle: 'Heures effectuées' },
          ...(contratVacataire(moi) ? [{ valeur: 'feuille' as const, libelle: 'Ma feuille d’heures', compteur: etat.feuilles.filter((f) => f.employeId === moi.id && f.statut === 'rejetee').length || undefined }] : []),
          { valeur: 'bulletins', libelle: 'Mes bulletins de paie' },
          { valeur: 'conges', libelle: 'Mes congés' },
        ]}
      />
      {onglet === 'heures' && (
        <>
          <Grille colonnes={3}>
            <StatTile libelle="Ce trimestre" valeur={`${total} h`} detail={`${semaines.length} semaines`} />
            <StatTile libelle="Ce mois" valeur="34 h" detail="décembre, au 10/12" />
            <StatTile libelle="Moyenne hebdomadaire" valeur={`${(total / semaines.length).toFixed(1).replace('.', ',')} h`} />
          </Grille>
          <Card titre="Heures par semaine" sousTitre="1er trimestre, semaine du lundi" className="mt">
            <Colonnes donnees={semaines} cleX="semaine" libelleX="Semaine" series={[{ cle: 'heures', libelle: 'Heures' }]} format={(v) => `${v} h`} hauteur={240} />
          </Card>
        </>
      )}
      {onglet === 'feuille' && <MaFeuilleHeures employe={moi} />}
      {onglet === 'bulletins' && (
        <Card>
          <Tableau
            lignes={etat.periodes.filter((p) => p.statut !== 'a-preparer')}
            colonnes={[
              { cle: 'm', libelle: 'Mois', rendu: (p) => <strong>{p.libelle}</strong> },
              { cle: 'n', libelle: 'Net', align: 'droite', rendu: (p) => fcfa(p.bulletins.find((b) => b.employeId === moi.id)?.net ?? 0) },
              { cle: 's', libelle: 'Statut', rendu: (p) => <Badge ton={STATUT_PAIE[p.statut].ton}>{STATUT_PAIE[p.statut].libelle}</Badge> },
              { cle: 'o', libelle: '', align: 'droite', rendu: (p) => <Link className="cell-person" to={`/heures/bulletin/${p.id}`}><FileText size={14} /> PDF</Link> },
            ]}
          />
        </Card>
      )}
      {onglet === 'conges' && (
        <Card>
          <Tableau
            lignes={etat.conges.filter((c) => c.employeId === moi.id)}
            vide="Aucune demande."
            colonnes={[
              { cle: 't', libelle: 'Type', rendu: (c) => c.type },
              { cle: 'd', libelle: 'Dates', rendu: (c) => `${dateCourte(c.debut)} → ${dateCourte(c.fin)}` },
              { cle: 'm', libelle: 'Motif', rendu: (c) => c.motif },
              { cle: 's', libelle: 'Statut', rendu: (c) => <Badge ton={STATUT_CONGE[c.statut].ton}>{STATUT_CONGE[c.statut].libelle}</Badge> },
            ]}
          />
        </Card>
      )}
      {demande && <DemanderConge employeId={moi.id} fermer={fermerDemande} />}
    </>
  );
}

function DemanderConge({ employeId, fermer }: { employeId: string; fermer: () => void }) {
  const [c, setC] = useState({ type: 'Congé annuel' as Conge['type'], debut: '2026-12-21', fin: '2026-12-23', motif: '' });
  return (
    <Dialogue
      titre="Demander un congé"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={c.fin < c.debut || c.motif.trim().length < 3}
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => rhHttp.demanderConge(c), 'Demande envoyée à la direction.').then((ok) => ok && fermer());
              actionsRh.demanderConge({ ...c, employeId });
              notifier('Demande envoyée à la direction.');
              fermer();
            }}
          >
            Envoyer
          </Bouton>
        </>
      }
    >
      <Formulaire>
        <Champ libelle="Type" large>
          <Choix valeur={c.type} onChange={(type) => setC({ ...c, type })} options={(['Congé annuel', 'Maladie', 'Événement familial', 'Sans solde'] as const).map((t) => ({ valeur: t, libelle: t }))} />
        </Champ>
        <Champ libelle="Du">
          <Texte type="date" valeur={c.debut} onChange={(debut) => setC({ ...c, debut })} />
        </Champ>
        <Champ libelle="Au" erreur={c.fin < c.debut ? 'La fin précède le début.' : undefined}>
          <Texte type="date" valeur={c.fin} onChange={(fin) => setC({ ...c, fin })} />
        </Champ>
        <Champ libelle="Motif" large>
          <Zone valeur={c.motif} onChange={(motif) => setC({ ...c, motif })} />
        </Champ>
      </Formulaire>
    </Dialogue>
  );
}

export const ROUTES_RH: Route[] = [
  { chemin: 'personnel', element: <PersonnelPage /> },
  { chemin: 'personnel/embaucher', element: <EmbaucherPage /> },
  { chemin: 'personnel/:id', element: <FicheEmployePage /> },
  { chemin: 'personnel/:id/bulletin/:periodeId', element: <BulletinPaiePage retourBase="personnel" /> },
  { chemin: 'affectations', element: <AffectationsPage /> },
  { chemin: 'paie', element: <PaiePage /> },
  { chemin: 'paie/:id', element: <PeriodePaiePage /> },
  { chemin: 'paie/:id/bulletin/:employeId', element: <BulletinPaiePage retourBase="paie" /> },
  { chemin: 'heures', element: <MesHeuresPage /> },
  { chemin: 'heures/bulletin/:periodeId', element: <BulletinPaiePage retourBase="heures" /> },
];

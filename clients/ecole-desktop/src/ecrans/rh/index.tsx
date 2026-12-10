import { useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { BadgeCheck, CalendarPlus, FileText, HandCoins, Printer, SearchX, Signature, UserMinus, UserPlus } from 'lucide-react';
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
  contratActuel,
  employeParId,
  heuresParSemaine,
  masse,
  MATIERES_SECONDAIRE,
  MOI_ENSEIGNANT,
  plafondAvance,
  POSTES,
  rh,
  type Conge,
  type Contrat,
  type Employe,
  type PeriodePaie,
} from '../../demo/rh';
import { scolarite } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import type { Route } from '../registre';
import { Initiales } from '../scolarite/commun';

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

const libelleContrat = (c: Contrat) => (c.type === 'mensuel' ? `Mensuel · ${fcfa(c.salaire)}/mois` : `Vacataire · ${fcfa(c.salaire)}/heure`);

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
                      actionsRh.deciderConge(c.id, 'refuse');
                      notifier('Congé refusé.');
                    }}
                  >
                    Refuser
                  </Bouton>
                  <Bouton
                    variante="primaire"
                    onClick={() => {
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
        lignes={etat.feuilles}
        colonnes={[
          { cle: 'e', libelle: 'Vacataire', rendu: (f) => <strong>{employeParId(f.employeId, etat)?.nom}</strong> },
          { cle: 'm', libelle: 'Mois', rendu: () => 'Novembre 2026' },
          { cle: 'n', libelle: 'Séances', align: 'droite', rendu: (f) => f.seances.length },
          { cle: 'h', libelle: 'Total heures', align: 'droite', rendu: (f) => `${f.seances.reduce((s, x) => s + x.heures, 0)} h` },
          {
            cle: 'mt',
            libelle: 'Montant',
            align: 'droite',
            rendu: (f) => fcfa(f.seances.reduce((s, x) => s + x.heures, 0) * contratActuel(employeParId(f.employeId, etat)!).salaire),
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
                Terminer le contrat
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
                ['Contrat actuel', libelleContrat(contratActuel(e))],
                ['Compte de connexion', e.compte ? <Badge ton="bon">Lié</Badge> : <span className="muted">Aucun</span>],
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
      {fin && <TerminerContrat e={e} fermer={fermerFin} />}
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

// 84. Terminer un contrat
function TerminerContrat({ e, fermer }: { e: Employe; fermer: () => void }) {
  const [date, setDate] = useState('2026-12-31');
  const [motif, setMotif] = useState('Démission');
  return (
    <Dialogue
      titre={`Terminer le contrat de ${e.nom}`}
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="danger"
            onClick={() => {
              actionsRh.terminerContrat(e.id, date, motif);
              notifier(`${e.nom} : contrat terminé, accès retirés.`);
              fermer();
            }}
          >
            Terminer le contrat
          </Bouton>
        </>
      }
    >
      <Formulaire>
        <Champ libelle="Date de fin">
          <Texte type="date" valeur={date} onChange={setDate} />
        </Champ>
        <Champ libelle="Motif">
          <Choix valeur={motif} onChange={setMotif} options={['Démission', 'Fin de contrat', 'Licenciement', 'Retraite', 'Décès'].map((m) => ({ valeur: m, libelle: m }))} />
        </Champ>
      </Formulaire>
      <p className="callout callout-critique">Les accès de {e.nom} à l’application seront retirés à cette date. Ses affectations devront être réattribuées.</p>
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
                  actionsRh.preparerPaie(p.id);
                  notifier('Bulletins recalculés.');
                }}
              >
                Préparer
              </Bouton>
            )}
            {p.statut === 'preparee' && (
              <Bouton variante="primaire" icone={BadgeCheck} onClick={() => ouvrirConfirm('validee')}>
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
      <Grille colonnes={3}>
        <StatTile libelle="Masse salariale brute" valeur={entier(masse(p))} unite="FCFA" />
        <StatTile libelle="Avances retenues" valeur={entier(avances)} unite="FCFA" />
        <StatTile libelle="Net à verser" valeur={entier(masse(p) - avances)} unite="FCFA" detail={`${p.bulletins.length} bulletins`} />
      </Grille>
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
            { cle: 'av', libelle: 'Avances retenues', align: 'droite', rendu: (b) => (b.avances ? fcfa(b.avances) : '—') },
            { cle: 'n', libelle: 'Net', align: 'droite', rendu: (b) => <strong>{fcfa(b.net)}</strong> },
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
            actionsRh.changerStatutPaie(p.id, confirm);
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
        <p className="small">Arrêté à la somme de {enLettres(b.net)} francs CFA.</p>
        <div className="paper-foot">
          <div className="small">Fait à Abomey-Calavi, le {dateCourte(AUJOURDHUI)}</div>
          <div className="small">Le fondateur</div>
        </div>
      </Feuille>
    </>
  );
}

// 92-94. Espace de l'employé connecté (enseignant)
export function MesHeuresPage() {
  const etat = useStore(rh);
  const [onglet, setOnglet] = useState<'heures' | 'bulletins' | 'conges'>('heures');
  const [demande, ouvrirDemande, fermerDemande] = useOuverture();
  const moi = employeParId(MOI_ENSEIGNANT, etat)!;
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

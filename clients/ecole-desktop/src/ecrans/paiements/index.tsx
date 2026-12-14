import { useEffect, useMemo, useState } from 'react';
import { MODE_DEMO } from '../../api/client';
import { reussir } from '../../api/http/executer';
import { moyensPaiementHttp, type MoyenPaiementApi } from '../../api/http/synchro/moyensPaiement';
import { CheckCircle2, Copy, PlugZap, Power, Save, Settings2, Wrench, XCircle } from 'lucide-react';
import { Confirmation, PanneauLateral, useOuverture } from '../../components/dialogue';
import { Case, Champ, Choix, Formulaire, Interrupteur, Nombre, Texte } from '../../components/formulaire';
import { Onglets } from '../../components/navigation';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Grille, Infos, PageHeader, Segmente, StatTile, Tableau, type Ton } from '../../components/ui';
import { dateCourte, LIBELLES_MODE, montantCompact } from '../../domain/format';
import {
  actionsPaiements,
  configDe,
  configUtilisable,
  MOYENS_MOBILES,
  moyensDisponibles,
  operateurPropose,
  paiements,
  urlNotification,
  type Canal,
  type ConfigEcole,
  type CompteUtilise,
  type MoyenMobile,
  type Operateur,
  type ReglagesOperateur,
  type StatutConfig,
  type StatutPlateforme,
  type Verification,
} from '../../demo/paiements';
import { plateforme } from '../../demo/plateforme';
import { useStore } from '../../demo/store';
import { useSession } from '../../session/SessionContext';
import type { Route } from '../registre';
import { EnteteParametres } from '../scolarite/parametres';

const STATUT_OPERATEUR: Record<StatutPlateforme, { ton: Ton; libelle: string }> = {
  actif: { ton: 'bon', libelle: 'Actif' },
  maintenance: { ton: 'attention', libelle: 'En maintenance' },
  desactive: { ton: 'neutre', libelle: 'Désactivé' },
};

export const STATUT_CONFIG: Record<StatutConfig | 'non-configure', { ton: Ton; libelle: string }> = {
  verifie: { ton: 'bon', libelle: 'Vérifié' },
  'a-verifier': { ton: 'info', libelle: 'À vérifier' },
  erreur: { ton: 'critique', libelle: 'Erreur' },
  'non-configure': { ton: 'neutre', libelle: 'Non configuré' },
};

const LIBELLE_COMPTE: Record<CompteUtilise, string> = { plateforme: 'Compte de la plateforme', ecole: 'Compte de l’école' };
const LIBELLE_CANAL: Record<Canal, string> = { parent: 'Parents (app)', caisse: 'Caisse' };

const frais = (n: number) => `${n.toLocaleString('fr-FR')} %`;
const moyensDe = (o: Operateur) => o.moyens.map((m) => LIBELLES_MODE[m]).join(', ');
const canauxDe = (c: ConfigEcole) => (['parent', 'caisse'] as Canal[]).filter((k) => c.canaux[k]).map((k) => LIBELLE_CANAL[k]).join(', ') || 'Aucun';

function copier(texte: string) {
  void navigator.clipboard?.writeText(texte).catch(() => undefined);
  notifier('Copié.', 'info');
}

function DernierTest({ v }: { v?: Verification }) {
  if (!v) return <span className="muted small">Jamais testé</span>;
  return (
    <span className="small">
      <Badge ton={v.ok ? 'bon' : 'critique'}>{v.ok ? 'Réussi' : 'Échec'}</Badge> {v.date.slice(11) ? `${dateCourte(v.date.slice(0, 10))} ${v.date.slice(11)}` : dateCourte(v.date)}
      {!v.ok && <div className="text-critical">{v.message}</div>}
    </span>
  );
}

function UrlNotification({ url }: { url: string }) {
  return (
    <div className="url-copie">
      <code>{url}</code>
      <Bouton variante="fantome" icone={Copy} onClick={() => copier(url)}>
        Copier
      </Bouton>
    </div>
  );
}

/** Saisie des identifiants : les valeurs déjà enregistrées ne sont jamais réaffichées, seul leur masque. */
function ChampsIdentifiants({ o, actuels, saisis, setSaisis }: { o: Operateur; actuels: Record<string, string>; saisis: Record<string, string>; setSaisis: (v: Record<string, string>) => void }) {
  return (
    <Formulaire colonnes={1}>
      {o.champs.map((ch) => (
        <Champ key={ch.cle} libelle={ch.libelle} aide={actuels[ch.cle] ? `Enregistré : ${actuels[ch.cle]} — laisser vide pour le garder.` : ch.aide}>
          <Texte type={ch.secret ? 'password' : 'text'} valeur={saisis[ch.cle] ?? ''} onChange={(v) => setSaisis({ ...saisis, [ch.cle]: v })} placeholder={actuels[ch.cle] ? 'Nouvelle valeur' : ''} />
        </Champ>
      ))}
    </Formulaire>
  );
}

const champsManquants = (o: Operateur, actuels: Record<string, string>, saisis: Record<string, string>) => o.champs.filter((ch) => !actuels[ch.cle] && !saisis[ch.cle]?.trim());

// Plateforme : catalogue des opérateurs, configurations des écoles, historique
export function PaiementsPlateformePage() {
  const etat = useStore(paiements);
  const { ecoles } = useStore(plateforme);
  const [onglet, setOnglet] = useState<'operateurs' | 'ecoles' | 'historique'>('operateurs');
  const [detail, ouvrirDetail, fermerDetail] = useOuverture<string>();
  const [config, ouvrirConfig, fermerConfig] = useOuverture<{ ecoleId: string; operateurId: string }>();
  const nomEcole = (id: string) => (id === 'plateforme' ? 'Plateforme' : (ecoles.find((e) => e.id === id)?.nom ?? id));
  const nomOperateur = (id: string) => etat.operateurs.find((o) => o.id === id)?.nom ?? LIBELLES_MODE[id] ?? id;
  const ecolesEnLigne = new Set(etat.configs.map((c) => c.ecoleId).filter((id) => moyensDisponibles(id, 'parent', etat).length > 0)).size;
  const erreurs = etat.configs.filter((c) => c.actif && c.statut === 'erreur').length;
  const o = etat.operateurs.find((x) => x.id === detail);
  const c = config ? configDe(config.ecoleId, config.operateurId, etat) : undefined;

  return (
    <>
      <PageHeader titre="Moyens de paiement" sousTitre="Opérateurs proposés aux écoles et compte marchand de la plateforme" />
      <Grille colonnes={4}>
        <StatTile libelle="Opérateurs actifs" valeur={`${etat.operateurs.filter((x) => x.statut === 'actif').length}`} detail={`sur ${etat.operateurs.length} intégrés`} />
        <StatTile libelle="Écoles payables en ligne" valeur={`${ecolesEnLigne}`} detail="au moins un moyen ouvert aux parents" />
        <StatTile
          libelle="Configurations en erreur"
          valeur={`${erreurs}`}
          statut={erreurs ? { ton: 'critique', texte: 'À corriger' } : { ton: 'bon', texte: 'Aucune' }}
        />
        <StatTile libelle="Volume sur 30 jours" valeur={montantCompact(etat.operateurs.reduce((s, x) => s + x.volume30j, 0))} unite="FCFA" detail="tous opérateurs" />
      </Grille>
      <div className="mt">
        <Onglets
          onglets={[
            { valeur: 'operateurs', libelle: 'Opérateurs' },
            { valeur: 'ecoles', libelle: 'Écoles', compteur: erreurs || undefined },
            { valeur: 'historique', libelle: 'Historique' },
          ]}
          actif={onglet}
          onChange={setOnglet}
        />
      </div>
      {onglet === 'operateurs' && (
        <Card>
          <TableauDonnees
            lignes={etat.operateurs}
            cle={(x) => x.id}
            onLigne={(x) => ouvrirDetail(x.id)}
            colonnes={[
              { cle: 'n', libelle: 'Opérateur', rendu: (x) => <span><strong>{x.nom}</strong><div className="small muted">{x.type === 'agregateur' ? `Agrégateur · ${moyensDe(x)}` : 'Opérateur direct'}</div></span> },
              { cle: 's', libelle: 'Statut', rendu: (x) => <Badge ton={STATUT_OPERATEUR[x.statut].ton}>{STATUT_OPERATEUR[x.statut].libelle}</Badge> },
              { cle: 'e', libelle: 'Environnement', rendu: (x) => <Badge ton={x.environnement === 'production' ? 'bon' : 'info'}>{x.environnement === 'production' ? 'Production' : 'Test'}</Badge> },
              { cle: 'c', libelle: 'Comptes autorisés', rendu: (x) => <span className="small">{[x.compteEcoleAutorise && 'École', x.comptePlateformeAutorise && 'Plateforme'].filter(Boolean).join(', ') || '—'}</span> },
              { cle: 'f', libelle: 'Frais', rendu: (x) => <span className="small">{frais(x.fraisOperateur)}{x.comptePlateformeAutorise && <span className="muted"> + {frais(x.commissionPlateforme)} via plateforme</span>}</span> },
              { cle: 'k', libelle: 'Écoles', align: 'droite', rendu: (x) => etat.configs.filter((y) => y.operateurId === x.id && y.actif).length },
              { cle: 't', libelle: 'Dernier test', rendu: (x) => <DernierTest v={x.verification} /> },
            ]}
          />
        </Card>
      )}
      {onglet === 'ecoles' && (
        <Card>
          <TableauDonnees
            lignes={etat.configs}
            cle={(x) => `${x.ecoleId}-${x.operateurId}`}
            recherche={(x) => `${nomEcole(x.ecoleId)} ${nomOperateur(x.operateurId)}`}
            placeholder="École ou opérateur"
            filtres={[
              { libelle: 'Opérateur', options: etat.operateurs.map((x) => ({ valeur: x.id, libelle: x.nom })), garde: (x, v) => x.operateurId === v },
              { libelle: 'Statut', options: (['verifie', 'a-verifier', 'erreur'] as StatutConfig[]).map((v) => ({ valeur: v, libelle: STATUT_CONFIG[v].libelle })), garde: (x, v) => x.statut === v },
            ]}
            onLigne={(x) => ouvrirConfig({ ecoleId: x.ecoleId, operateurId: x.operateurId })}
            colonnes={[
              { cle: 'e', libelle: 'École', rendu: (x) => <strong>{nomEcole(x.ecoleId)}</strong> },
              { cle: 'o', libelle: 'Opérateur', rendu: (x) => nomOperateur(x.operateurId) },
              { cle: 'c', libelle: 'Compte', rendu: (x) => LIBELLE_COMPTE[x.compte] },
              { cle: 'k', libelle: 'Canaux', rendu: (x) => <span className="small">{x.actif ? canauxDe(x) : 'Désactivé'}</span> },
              { cle: 's', libelle: 'Statut', rendu: (x) => <Badge ton={STATUT_CONFIG[x.statut].ton}>{STATUT_CONFIG[x.statut].libelle}</Badge> },
              { cle: 'm', libelle: 'Modifié', rendu: (x) => <span className="small">{dateCourte(x.modifieLe)} · {x.modifiePar}</span> },
            ]}
          />
        </Card>
      )}
      {onglet === 'historique' && (
        <Card>
          <Historique evenements={etat.journal} nomEcole={nomEcole} nomOperateur={nomOperateur} />
        </Card>
      )}
      {o && <DetailOperateur o={o} fermer={fermerDetail} />}
      {c && <DetailConfigPlateforme c={c} nomEcole={nomEcole(c.ecoleId)} fermer={fermerConfig} />}
    </>
  );
}

function Historique({ evenements, nomEcole, nomOperateur }: { evenements: ReturnType<typeof paiements.lire>['journal']; nomEcole?: (id: string) => string; nomOperateur: (id: string) => string }) {
  return (
    <TableauDonnees
      lignes={evenements}
      cle={(x) => x.id}
      parPage={8}
      vide="Aucune modification."
      colonnes={[
        { cle: 'd', libelle: 'Date', rendu: (x) => <span className="small">{dateCourte(x.date.slice(0, 10))} {x.date.slice(11)}</span> },
        ...(nomEcole ? [{ cle: 'p', libelle: 'Portée', rendu: (x: (typeof evenements)[number]) => nomEcole(x.portee) }] : []),
        { cle: 'o', libelle: 'Opérateur', rendu: (x) => nomOperateur(x.operateurId) },
        { cle: 'a', libelle: 'Action', rendu: (x) => x.action },
        { cle: 'u', libelle: 'Par', rendu: (x) => <span className="small">{x.auteur}</span> },
      ]}
    />
  );
}

function DetailOperateur({ o, fermer }: { o: Operateur; fermer: () => void }) {
  const { utilisateur } = useSession();
  const auteur = utilisateur?.nom ?? 'Plateforme';
  const etat = useStore(paiements);
  const ecolesConcernees = etat.configs.filter((c) => c.operateurId === o.id && c.actif).length;
  const initial: ReglagesOperateur = { environnement: o.environnement, fraisOperateur: o.fraisOperateur, commissionPlateforme: o.commissionPlateforme, compteEcoleAutorise: o.compteEcoleAutorise, comptePlateformeAutorise: o.comptePlateformeAutorise };
  const [r, setR] = useState(initial);
  const [saisis, setSaisis] = useState<Record<string, string>>({});
  const [remplacer, setRemplacer] = useState(Object.keys(o.identifiants).length === 0);
  const [confirmer, ouvrirConfirmer, fermerConfirmer] = useOuverture<'maintenance' | 'desactive' | 'production' | 'retrait'>();
  const modifie = JSON.stringify(r) !== JSON.stringify(initial);
  const retraitCompte = (initial.compteEcoleAutorise && !r.compteEcoleAutorise) || (initial.comptePlateformeAutorise && !r.comptePlateformeAutorise);
  const manquants = champsManquants(o, o.identifiants, saisis);

  const enregistrerReglages = () => {
    actionsPaiements.reglerOperateur(o.id, r, auteur);
    notifier('Réglages enregistrés.');
  };

  return (
    <PanneauLateral titre={o.nom} fermer={fermer}>
      {o.statut === 'maintenance' && o.messageMaintenance && <p className="callout callout-attention">{o.messageMaintenance}</p>}
      <Infos
        lignes={[
          ['Type', o.type === 'agregateur' ? 'Agrégateur' : 'Opérateur direct'],
          ['Moyens couverts', moyensDe(o)],
          ['Statut', <Badge key="s" ton={STATUT_OPERATEUR[o.statut].ton}>{STATUT_OPERATEUR[o.statut].libelle}</Badge>],
          ['Écoles qui l’utilisent', `${ecolesConcernees}`],
          ['Dernier test', <DernierTest key="t" v={o.verification} />],
        ]}
      />
      <div className="row-actions mt">
        {o.statut === 'actif' ? (
          <>
            <Bouton icone={Wrench} onClick={() => ouvrirConfirmer('maintenance')}>Mettre en maintenance</Bouton>
            <Bouton variante="danger" icone={Power} onClick={() => ouvrirConfirmer('desactive')}>Désactiver</Bouton>
          </>
        ) : (
          <Bouton
            variante="primaire"
            icone={Power}
            desactive={Object.keys(o.identifiants).length === 0}
            titre={Object.keys(o.identifiants).length === 0 ? 'Renseignez d’abord les identifiants' : undefined}
            onClick={() => {
              actionsPaiements.changerStatut(o.id, 'actif', auteur);
              notifier(`${o.nom} réactivé.`);
            }}
          >
            Réactiver
          </Bouton>
        )}
      </div>

      <h3 className="small-title mt">Réglages</h3>
      <Formulaire>
        <Champ libelle="Environnement" large>
          <Segmente libelle="Environnement" valeur={r.environnement} onChange={(v) => setR({ ...r, environnement: v })} options={[{ valeur: 'test', libelle: 'Test' }, { valeur: 'production', libelle: 'Production' }]} />
        </Champ>
        <Champ libelle="Frais de l’opérateur (%)">
          <Nombre valeur={r.fraisOperateur} onChange={(v) => setR({ ...r, fraisOperateur: v === '' ? 0 : v })} min={0} max={10} etape={0.1} />
        </Champ>
        <Champ libelle="Commission plateforme (%)" aide="Ajoutée quand l’école encaisse via le compte de la plateforme.">
          <Nombre valeur={r.commissionPlateforme} onChange={(v) => setR({ ...r, commissionPlateforme: v === '' ? 0 : v })} min={0} max={10} etape={0.1} />
        </Champ>
      </Formulaire>
      <Case coche={r.compteEcoleAutorise} onChange={(v) => setR({ ...r, compteEcoleAutorise: v })}>
        Les écoles peuvent utiliser leur propre compte marchand
      </Case>
      <Case coche={r.comptePlateformeAutorise} onChange={(v) => setR({ ...r, comptePlateformeAutorise: v })}>
        Les écoles peuvent encaisser via le compte de la plateforme
      </Case>
      <div className="row-actions mt">
        <Bouton
          variante="primaire"
          icone={Save}
          desactive={!modifie}
          onClick={() => (initial.environnement === 'test' && r.environnement === 'production' ? ouvrirConfirmer('production') : retraitCompte ? ouvrirConfirmer('retrait') : enregistrerReglages())}
        >
          Enregistrer les réglages
        </Bouton>
      </div>

      <h3 className="small-title mt">Compte marchand de la plateforme</h3>
      {remplacer ? (
        <>
          <ChampsIdentifiants o={o} actuels={o.identifiants} saisis={saisis} setSaisis={setSaisis} />
          <div className="row-actions">
            {Object.keys(o.identifiants).length > 0 && <Bouton onClick={() => { setRemplacer(false); setSaisis({}); }}>Annuler</Bouton>}
            <Bouton
              variante="primaire"
              desactive={manquants.length > 0 || Object.values(saisis).every((v) => !v.trim())}
              onClick={() => {
                actionsPaiements.identifiantsPlateforme(o.id, saisis, auteur);
                const v = actionsPaiements.testerPlateforme(o.id, auteur);
                notifier(v.ok ? 'Identifiants enregistrés, connexion réussie.' : `Identifiants enregistrés. ${v.message}`, v.ok ? 'bon' : 'critique');
                setSaisis({});
                setRemplacer(false);
              }}
            >
              Enregistrer et tester
            </Bouton>
          </div>
        </>
      ) : (
        <>
          <Infos lignes={o.champs.map((ch) => [ch.libelle, o.identifiants[ch.cle] ?? '—'] as [string, string])} />
          <div className="row-actions mt">
            <Bouton onClick={() => setRemplacer(true)}>Remplacer les identifiants</Bouton>
            <Bouton
              icone={PlugZap}
              onClick={() => {
                const v = actionsPaiements.testerPlateforme(o.id, auteur);
                notifier(v.message, v.ok ? 'bon' : 'critique');
              }}
            >
              Tester la connexion
            </Bouton>
          </div>
        </>
      )}
      <h3 className="small-title mt">URL de notification à déclarer chez l’opérateur</h3>
      <UrlNotification url={urlNotification(o.id)} />

      {confirmer === 'maintenance' && (
        <Confirmation
          titre={`Mettre ${o.nom} en maintenance ?`}
          message="Les paiements par cet opérateur sont suspendus dans toutes les écoles. Le message est affiché aux écoles."
          motif="obligatoire"
          libelleAction="Mettre en maintenance"
          fermer={fermerConfirmer}
          confirmer={(m) => {
            actionsPaiements.changerStatut(o.id, 'maintenance', auteur, m);
            notifier(`${o.nom} en maintenance.`, 'info');
          }}
        />
      )}
      {confirmer === 'desactive' && (
        <Confirmation
          titre={`Désactiver ${o.nom} ?`}
          consequences={[`${ecolesConcernees} école(s) ne pourront plus encaisser par cet opérateur.`, 'Les configurations des écoles sont conservées.']}
          motif="obligatoire"
          libelleAction="Désactiver"
          danger
          fermer={fermerConfirmer}
          confirmer={(m) => {
            actionsPaiements.changerStatut(o.id, 'desactive', auteur, m);
            notifier(`${o.nom} désactivé.`, 'info');
          }}
        />
      )}
      {confirmer === 'production' && (
        <Confirmation
          titre="Passer en production ?"
          message={`Les paiements ${o.nom} deviennent réels : les parents seront débités.`}
          libelleAction="Passer en production"
          fermer={fermerConfirmer}
          confirmer={enregistrerReglages}
        />
      )}
      {confirmer === 'retrait' && (
        <Confirmation
          titre="Retirer un type de compte ?"
          message="Les écoles qui utilisent ce type de compte ne pourront plus encaisser par cet opérateur."
          libelleAction="Enregistrer"
          danger
          fermer={fermerConfirmer}
          confirmer={enregistrerReglages}
        />
      )}
    </PanneauLateral>
  );
}

function DetailConfigPlateforme({ c, nomEcole, fermer }: { c: ConfigEcole; nomEcole: string; fermer: () => void }) {
  const { utilisateur } = useSession();
  const etat = useStore(paiements);
  const o = etat.operateurs.find((x) => x.id === c.operateurId)!;
  return (
    <PanneauLateral
      titre={`${nomEcole} · ${o.nom}`}
      fermer={fermer}
      actions={
        <Bouton
          icone={PlugZap}
          onClick={() => {
            const v = actionsPaiements.testerEcole(c.ecoleId, c.operateurId, utilisateur?.nom ?? 'Plateforme');
            notifier(v.message, v.ok ? 'bon' : 'critique');
          }}
        >
          Tester la connexion
        </Bouton>
      }
    >
      <p className="muted small">Seule l’école modifie sa configuration. La plateforme peut la tester pour aider au support.</p>
      <ResumeConfig c={c} o={o} />
    </PanneauLateral>
  );
}

function ResumeConfig({ c, o }: { c: ConfigEcole; o: Operateur }) {
  return (
    <Infos
      lignes={[
        ['Statut', <Badge key="s" ton={STATUT_CONFIG[c.statut].ton}>{STATUT_CONFIG[c.statut].libelle}</Badge>],
        ['Activé', c.actif ? 'Oui' : 'Non'],
        ['Compte', LIBELLE_COMPTE[c.compte]],
        ...(c.compte === 'ecole'
          ? o.champs.map((ch) => [ch.libelle, c.identifiants[ch.cle] ?? '—'] as [string, string])
          : [['Reversement', c.reversement ? `${c.reversement.moyen === 'virement' ? 'Virement' : LIBELLES_MODE[c.reversement.moyen]} · ${c.reversement.numero} · ${c.reversement.frequence}` : '—'] as [string, string]]),
        ['Canaux', canauxDe(c)],
        ['Frais payés par', c.fraisPayesPar === 'ecole' ? 'L’école' : 'Le parent'],
        ['Dernier test', <DernierTest key="t" v={c.verification} />],
        ['Modifié', `${dateCourte(c.modifieLe)} par ${c.modifiePar}`],
      ]}
    />
  );
}

/** Raison pour laquelle un moyen n'est pas proposé, ou null s'il l'est sur au moins un canal. */
function raisonIndisponible(ecoleId: string, moyen: MoyenMobile, etat: ReturnType<typeof paiements.lire>): string | null {
  const opId = etat.routage[ecoleId]?.[moyen];
  if (!opId) return 'Aucun opérateur choisi';
  const o = etat.operateurs.find((x) => x.id === opId);
  const c = configDe(ecoleId, opId, etat);
  if (!o || o.statut === 'desactive') return 'Opérateur retiré par la plateforme';
  if (o.statut === 'maintenance') return 'Opérateur en maintenance';
  if (!c || !c.actif) return 'Opérateur désactivé';
  if (c.statut === 'erreur') return 'Erreur de connexion';
  if (c.statut === 'a-verifier') return 'À vérifier';
  if (!configUtilisable(c, etat)) return 'Type de compte retiré par la plateforme';
  if (!c.canaux.parent && !c.canaux.caisse) return 'Aucun canal ouvert';
  return null;
}

// École : opérateurs de l'école, moyen par opérateur, historique
const LIBELLES_OPERATEUR: Record<MoyenPaiementApi['operateur'], string> = { Mtn: 'MTN MoMo', Moov: 'Moov Money', Celtiis: 'Celtiis Cash' };

/** Mode http : réglage simple de l'école (paiements via l'agrégateur de la plateforme). */
function MoyensPaiementEcoleHttp({ dansParametres }: { dansParametres?: boolean }) {
  const { ecole, role } = useSession();
  const peutModifier = role === 'fondateur' || role === 'directeur' || role === 'comptable';
  const [moyens, setMoyens] = useState<MoyenPaiementApi[] | null>(null);
  useEffect(() => {
    void moyensPaiementHttp.lire().then(setMoyens, () => setMoyens([]));
  }, []);
  const maj = (op: MoyenPaiementApi['operateur'], v: Partial<MoyenPaiementApi>) => setMoyens((l) => (l ?? []).map((m) => (m.operateur === op ? { ...m, ...v } : m)));
  const titre = 'Moyens de paiement';
  return (
    <>
      {dansParametres ? <EnteteParametres titre={titre} /> : <PageHeader titre={titre} sousTitre={ecole?.nom} />}
      {!peutModifier && <p className="callout callout-info">Lecture seule : le fondateur, la direction ou la comptabilité modifient ce réglage.</p>}
      <Card titre="Mobile Money" sousTitre="Paiements traités par l’agrégateur de la plateforme ; le reçu garde le montant imputé">
        <Tableau
          lignes={moyens ?? []}
          vide={moyens === null ? 'Chargement…' : 'Aucun opérateur.'}
          colonnes={[
            { cle: 'o', libelle: 'Opérateur', rendu: (m) => <strong>{LIBELLES_OPERATEUR[m.operateur]}</strong> },
            { cle: 'p', libelle: 'Parents', rendu: (m) => <Interrupteur actif={m.ouvertParents} onChange={(v) => peutModifier && maj(m.operateur, { ouvertParents: v })} libelle={`Ouvert aux parents : ${LIBELLES_OPERATEUR[m.operateur]}`} /> },
            { cle: 'c', libelle: 'Caisse', rendu: (m) => <Interrupteur actif={m.ouvertCaisse} onChange={(v) => peutModifier && maj(m.operateur, { ouvertCaisse: v })} libelle={`Ouvert à la caisse : ${LIBELLES_OPERATEUR[m.operateur]}`} /> },
            { cle: 't', libelle: 'Frais (%)', rendu: (m) => (peutModifier ? <Nombre valeur={m.tauxFrais} onChange={(v) => maj(m.operateur, { tauxFrais: v === '' ? 0 : v })} min={0} max={10} etape={0.5} /> : `${m.tauxFrais} %`) },
            {
              cle: 'f',
              libelle: 'Frais payés par',
              rendu: (m) =>
                peutModifier ? (
                  <Choix valeur={m.fraisAuParent ? 'parent' : 'ecole'} onChange={(v) => maj(m.operateur, { fraisAuParent: v === 'parent' })} options={[{ valeur: 'ecole', libelle: 'L’école' }, { valeur: 'parent', libelle: 'Le parent' }]} />
                ) : m.fraisAuParent ? 'Le parent' : 'L’école',
            },
          ]}
        />
        {peutModifier && moyens && (
          <div className="row-actions mt">
            <Bouton variante="primaire" icone={Save} onClick={() => void reussir(() => moyensPaiementHttp.regler(moyens), 'Moyens de paiement enregistrés.')}>
              Enregistrer
            </Bouton>
          </div>
        )}
      </Card>
    </>
  );
}

export function PaiementsEcolePage({ dansParametres }: { dansParametres?: boolean }) {
  if (!MODE_DEMO) return <MoyensPaiementEcoleHttp dansParametres={dansParametres} />;
  return <PaiementsEcoleDemo dansParametres={dansParametres} />;
}

function PaiementsEcoleDemo({ dansParametres }: { dansParametres?: boolean }) {
  const etat = useStore(paiements);
  const { ecole, role, utilisateur } = useSession();
  const ecoleId = ecole?.id ?? '';
  const auteur = utilisateur?.nom ?? '';
  const peutModifier = role === 'fondateur';
  const [edition, ouvrirEdition, fermerEdition] = useOuverture<string>();
  const proposes = etat.operateurs.filter((o) => operateurPropose(o) || configDe(ecoleId, o.id, etat));
  const nomOperateur = (id: string) => etat.operateurs.find((o) => o.id === id)?.nom ?? LIBELLES_MODE[id] ?? id;
  const evenements = useMemo(() => etat.journal.filter((e) => e.portee === ecoleId), [etat.journal, ecoleId]);
  const oEdition = etat.operateurs.find((x) => x.id === edition);

  const titre = 'Moyens de paiement';
  const lectureSeule = !peutModifier && <p className="callout callout-info">Lecture seule : seul le fondateur modifie les moyens de paiement de l’école.</p>;

  return (
    <>
      {dansParametres ? <EnteteParametres titre={titre} /> : <PageHeader titre={titre} sousTitre={ecole?.nom} />}
      {lectureSeule}
      <Card titre="Ce que voient les parents et la caisse" sousTitre="Pour chaque moyen, l’opérateur qui traite les paiements">
        <Tableau
          lignes={MOYENS_MOBILES}
          colonnes={[
            { cle: 'm', libelle: 'Moyen', rendu: (m) => <strong>{LIBELLES_MODE[m]}</strong> },
            {
              cle: 'o',
              libelle: 'Opérateur',
              rendu: (m) => {
                const candidats = etat.operateurs.filter((o) => o.moyens.includes(m) && configDe(ecoleId, o.id, etat)?.actif);
                const actuel = etat.routage[ecoleId]?.[m] ?? '';
                if (!peutModifier) return actuel ? nomOperateur(actuel) : '—';
                if (candidats.length === 0) return <span className="muted small">Activez un opérateur ci-dessous</span>;
                return (
                  <div className="select-compact" aria-label={`Opérateur pour ${LIBELLES_MODE[m]}`}>
                    <Choix
                      valeur={actuel}
                      vide="Ne pas proposer"
                      options={candidats.map((o) => ({ valeur: o.id, libelle: o.nom }))}
                      onChange={(v) => {
                        actionsPaiements.router(ecoleId, m, v || null, auteur);
                        notifier(v ? `${LIBELLES_MODE[m]} : ${nomOperateur(v)}.` : `${LIBELLES_MODE[m]} n’est plus proposé.`);
                      }}
                    />
                  </div>
                );
              },
            },
            {
              cle: 's',
              libelle: 'Disponibilité',
              rendu: (m) => {
                const raison = raisonIndisponible(ecoleId, m, etat);
                if (raison) return <Badge ton={raison === 'Aucun opérateur choisi' ? 'neutre' : 'attention'}>{raison}</Badge>;
                const canaux = (['parent', 'caisse'] as Canal[]).filter((k) => moyensDisponibles(ecoleId, k, etat).some((x) => x.moyen === m));
                return <Badge ton="bon">Disponible · {canaux.map((k) => LIBELLE_CANAL[k]).join(', ')}</Badge>;
              },
            },
          ]}
        />
      </Card>
      <Card titre="Opérateurs" sousTitre="Proposés par la plateforme" className="mt">
        <Tableau
          lignes={proposes}
          colonnes={[
            { cle: 'n', libelle: 'Opérateur', rendu: (o) => <span><strong>{o.nom}</strong><div className="small muted">{o.type === 'agregateur' ? `Agrégateur · ${moyensDe(o)}` : 'Opérateur direct'}</div></span> },
            {
              cle: 's',
              libelle: 'Statut',
              rendu: (o) => {
                const c = configDe(ecoleId, o.id, etat);
                return (
                  <span className="badges">
                    {o.statut !== 'actif' && <Badge ton={STATUT_OPERATEUR[o.statut].ton}>{o.statut === 'maintenance' ? 'Maintenance opérateur' : 'Retiré par la plateforme'}</Badge>}
                    {c && !c.actif ? <Badge ton="neutre">Désactivé</Badge> : <Badge ton={STATUT_CONFIG[c?.statut ?? 'non-configure'].ton}>{STATUT_CONFIG[c?.statut ?? 'non-configure'].libelle}</Badge>}
                  </span>
                );
              },
            },
            { cle: 'c', libelle: 'Compte', rendu: (o) => { const c = configDe(ecoleId, o.id, etat); return c ? LIBELLE_COMPTE[c.compte] : '—'; } },
            { cle: 'k', libelle: 'Canaux', rendu: (o) => { const c = configDe(ecoleId, o.id, etat); return <span className="small">{c?.actif ? canauxDe(c) : '—'}</span>; } },
            { cle: 't', libelle: 'Dernier test', rendu: (o) => <DernierTest v={configDe(ecoleId, o.id, etat)?.verification} /> },
            {
              cle: 'a',
              libelle: '',
              rendu: (o) => {
                const c = configDe(ecoleId, o.id, etat);
                return (
                  <span className="row-actions">
                    {c && (
                      <Bouton
                        variante="fantome"
                        icone={PlugZap}
                        onClick={() => {
                          const v = actionsPaiements.testerEcole(ecoleId, o.id, auteur);
                          notifier(`${o.nom} : ${v.message}`, v.ok ? 'bon' : 'critique');
                        }}
                      >
                        Tester
                      </Bouton>
                    )}
                    {peutModifier && o.statut !== 'desactive' && (
                      <Bouton icone={Settings2} onClick={() => ouvrirEdition(o.id)}>
                        {c ? 'Modifier' : 'Configurer'}
                      </Bouton>
                    )}
                  </span>
                );
              },
            },
          ]}
        />
        {proposes.filter((o) => o.statut === 'maintenance' && o.messageMaintenance).map((o) => (
          <p key={o.id} className="callout callout-attention mt">{o.nom} : {o.messageMaintenance}</p>
        ))}
      </Card>
      <Card titre="Historique" className="mt">
        <Historique evenements={evenements} nomOperateur={nomOperateur} />
      </Card>
      {oEdition && <ConfigurerOperateur o={oEdition} ecoleId={ecoleId} auteur={auteur} fermer={fermerEdition} />}
    </>
  );
}

function ConfigurerOperateur({ o, ecoleId, auteur, fermer }: { o: Operateur; ecoleId: string; auteur: string; fermer: () => void }) {
  const avant = configDe(ecoleId, o.id);
  const compteDefaut: CompteUtilise = avant?.compte ?? (o.compteEcoleAutorise ? 'ecole' : 'plateforme');
  const [actif, setActif] = useState(avant?.actif ?? true);
  const [compte, setCompte] = useState<CompteUtilise>(compteDefaut);
  const [saisis, setSaisis] = useState<Record<string, string>>({});
  const [reversement, setReversement] = useState(avant?.reversement ?? { moyen: o.moyens[0] as MoyenMobile | 'virement', numero: '', frequence: 'hebdomadaire' as const });
  const [canaux, setCanaux] = useState<Record<Canal, boolean>>(avant?.canaux ?? { parent: true, caisse: true });
  const [fraisPayesPar, setFraisPayesPar] = useState<'ecole' | 'parent'>(avant?.fraisPayesPar ?? 'ecole');
  const [resultat, setResultat] = useState<Verification | null>(null);
  const [confirmer, ouvrirConfirmer, fermerConfirmer] = useOuverture();

  const actuels = avant?.compte === 'ecole' ? avant.identifiants : {};
  const manquants = compte === 'ecole' ? champsManquants(o, actuels, saisis) : [];
  const reversementOk = compte === 'ecole' || reversement.numero.replace(/\s/g, '').length >= 8;
  const compteAutorise = compte === 'ecole' ? o.compteEcoleAutorise : o.comptePlateformeAutorise;
  const erreur = !compteAutorise
    ? 'Ce type de compte n’est plus autorisé par la plateforme.'
    : manquants.length
      ? `À renseigner : ${manquants.map((m) => m.libelle).join(', ')}.`
      : !reversementOk
        ? 'Indiquez où recevoir les reversements.'
        : actif && !canaux.parent && !canaux.caisse
          ? 'Ouvrez au moins un canal.'
          : null;
  // Changer la destination de l'argent est sensible : confirmation explicite.
  const destinationChangee =
    (avant?.compte === 'plateforme' && compte === 'plateforme' && avant.reversement && (avant.reversement.numero !== reversement.numero || avant.reversement.moyen !== reversement.moyen)) ||
    (avant && avant.compte !== compte) ||
    (compte === 'ecole' && Object.values(saisis).some((v) => v.trim()) && Object.keys(actuels).length > 0);

  const enregistrer = () => {
    const c = actionsPaiements.enregistrerConfig(ecoleId, o.id, { actif, compte, reversement: compte === 'plateforme' ? reversement : undefined, canaux, fraisPayesPar }, saisis, auteur);
    setSaisis({});
    if (c.compte === 'ecole' && c.verification) {
      setResultat(c.verification);
      if (c.verification.ok) {
        notifier(`${o.nom} enregistré, connexion réussie.`);
        fermer();
      }
    } else {
      notifier(`${o.nom} enregistré.`);
      fermer();
    }
  };

  return (
    <PanneauLateral
      titre={`${avant ? 'Modifier' : 'Configurer'} ${o.nom}`}
      fermer={fermer}
      actions={
        <>
          {avant?.actif && (
            <Bouton
              variante="fantome"
              onClick={() => {
                actionsPaiements.desactiverEcole(ecoleId, o.id, auteur);
                notifier(`${o.nom} désactivé.`, 'info');
                fermer();
              }}
            >
              Désactiver
            </Bouton>
          )}
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton variante="primaire" icone={Save} desactive={!!erreur} titre={erreur ?? undefined} onClick={() => (destinationChangee ? ouvrirConfirmer(true) : enregistrer())}>
            {compte === 'ecole' ? 'Enregistrer et tester' : 'Enregistrer'}
          </Bouton>
        </>
      }
    >
      {o.statut === 'maintenance' && <p className="callout callout-attention">{o.messageMaintenance ?? 'Opérateur en maintenance.'}</p>}
      {resultat && !resultat.ok && (
        <p className="callout callout-critique">
          <XCircle size={14} aria-hidden /> Test échoué : {resultat.message} Vérifiez les identifiants puis réessayez.
        </p>
      )}
      <div className="toggle-row">
        <Interrupteur actif={actif} onChange={setActif} libelle={`Activer ${o.nom}`} />
        <span>{actif ? 'Activé' : 'Désactivé'}</span>
      </div>
      <p className="muted small">Couvre : {moyensDe(o)}.</p>

      <h3 className="small-title mt">Compte qui reçoit les paiements</h3>
      <div className="radio-list">
        <label className={`radio-card ${compte === 'plateforme' ? 'on' : ''} ${o.comptePlateformeAutorise ? '' : 'disabled'}`}>
          <input type="radio" disabled={!o.comptePlateformeAutorise} checked={compte === 'plateforme'} onChange={() => setCompte('plateforme')} />
          <strong>Compte de la plateforme</strong>
          <span className="small muted">
            {o.comptePlateformeAutorise
              ? `Aucun contrat à signer. La plateforme encaisse puis vous reverse. Frais : ${frais(o.fraisOperateur)} + ${frais(o.commissionPlateforme)}.`
              : 'Non proposé par la plateforme pour cet opérateur.'}
          </span>
        </label>
        <label className={`radio-card ${compte === 'ecole' ? 'on' : ''} ${o.compteEcoleAutorise ? '' : 'disabled'}`}>
          <input type="radio" disabled={!o.compteEcoleAutorise} checked={compte === 'ecole'} onChange={() => setCompte('ecole')} />
          <strong>Compte marchand de l’école</strong>
          <span className="small muted">
            {o.compteEcoleAutorise ? `L’argent arrive directement sur votre compte ${o.nom}. Frais de l’opérateur : ${frais(o.fraisOperateur)}.` : 'Non proposé par la plateforme pour cet opérateur.'}
          </span>
        </label>
      </div>

      {compte === 'ecole' ? (
        <>
          <h3 className="small-title mt">Identifiants du compte marchand</h3>
          <ChampsIdentifiants o={o} actuels={actuels} saisis={saisis} setSaisis={setSaisis} />
          <h3 className="small-title mt">URL de notification à déclarer chez l’opérateur</h3>
          <UrlNotification url={urlNotification(o.id, ecoleId)} />
        </>
      ) : (
        <>
          <h3 className="small-title mt">Reversement</h3>
          <Formulaire>
            <Champ libelle="Recevoir par">
              <Choix
                valeur={reversement.moyen}
                onChange={(v) => setReversement({ ...reversement, moyen: v })}
                options={[...MOYENS_MOBILES.map((m) => ({ valeur: m as MoyenMobile | 'virement', libelle: LIBELLES_MODE[m] })), { valeur: 'virement', libelle: 'Virement bancaire' }]}
              />
            </Champ>
            <Champ libelle="Fréquence">
              <Choix
                valeur={reversement.frequence}
                onChange={(v) => setReversement({ ...reversement, frequence: v })}
                options={[{ valeur: 'quotidien', libelle: 'Chaque jour' }, { valeur: 'hebdomadaire', libelle: 'Chaque semaine' }]}
              />
            </Champ>
            <Champ libelle={reversement.moyen === 'virement' ? 'IBAN' : 'Numéro du compte'} large>
              <Texte valeur={reversement.numero} onChange={(v) => setReversement({ ...reversement, numero: v })} placeholder={reversement.moyen === 'virement' ? 'BJ066 …' : '+229 01 …'} />
            </Champ>
          </Formulaire>
        </>
      )}

      <h3 className="small-title mt">Canaux</h3>
      <Case coche={canaux.parent} onChange={(v) => setCanaux({ ...canaux, parent: v })}>
        Paiement par les parents dans l’app
      </Case>
      <Case coche={canaux.caisse} onChange={(v) => setCanaux({ ...canaux, caisse: v })}>
        Paiement initié au guichet par la caisse
      </Case>

      <h3 className="small-title mt">Frais</h3>
      <Segmente libelle="Frais payés par" valeur={fraisPayesPar} onChange={setFraisPayesPar} options={[{ valeur: 'ecole', libelle: 'Payés par l’école' }, { valeur: 'parent', libelle: 'Ajoutés au montant du parent' }]} />

      {confirmer && (
        <Confirmation
          titre="Changer le compte qui reçoit l’argent ?"
          message={
            compte === 'plateforme'
              ? `Les prochains reversements iront vers : ${reversement.moyen === 'virement' ? 'virement' : LIBELLES_MODE[reversement.moyen]} ${reversement.numero}.`
              : `Les paiements ${o.nom} iront vers le compte marchand dont vous venez de saisir les identifiants.`
          }
          consequences={['Le changement est inscrit dans l’historique.', 'Le fondateur est le seul à pouvoir le faire.']}
          libelleAction="Confirmer"
          fermer={fermerConfirmer}
          confirmer={enregistrer}
        />
      )}
      {resultat?.ok && (
        <p className="callout callout-info">
          <CheckCircle2 size={14} aria-hidden /> {resultat.message}
        </p>
      )}
    </PanneauLateral>
  );
}

export const ROUTES_PAIEMENTS: Route[] = [
  { chemin: 'paiements-plateforme', element: <PaiementsPlateformePage /> },
  { chemin: 'parametres/paiements', element: <PaiementsEcolePage dansParametres /> },
  { chemin: 'moyens-paiement', element: <PaiementsEcolePage /> },
];

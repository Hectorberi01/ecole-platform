import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { Clock, Download, FileText, KeyRound, LifeBuoy, MessageSquareReply, Plus, Receipt, SearchX, Send, ShieldOff, Smartphone } from 'lucide-react';
import { Colonnes } from '../../components/charts';
import { Confirmation, Dialogue, useOuverture } from '../../components/dialogue';
import { Champ, Choix, Depot, Formulaire, Texte, Zone } from '../../components/formulaire';
import { Onglets } from '../../components/navigation';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Grille, Infos, PageHeader, StatTile, Tableau, Vide, type Ton } from '../../components/ui';
import { dateCourte, entier, fcfa } from '../../domain/format';
import { actionsPlateforme, ECOLE_COURANTE_ID, plateforme, type EcoleCliente, type FactureSaas, type StatutEcole, type Ticket } from '../../demo/plateforme';
import { NIVEAUX, scolarite } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import type { Route } from '../registre';

// 151-152. Rapports : statistiques ministère et exports
export function RapportsPage() {
  const sco = useStore(scolarite);
  const pf = useStore(plateforme);
  const [onglet, setOnglet] = useState<'ministere' | 'exports'>('ministere');
  const [type, setType] = useState<'Impayés' | 'Effectifs'>('Impayés');
  const [format, setFormat] = useState<'Excel' | 'PDF'>('Excel');
  const parNiveau = NIVEAUX.map((n) => {
    const eleves = sco.eleves.filter((e) => sco.classes.find((c) => c.id === e.classeId)?.niveau === n);
    return { niveau: n, filles: eleves.filter((e) => e.sexe === 'F').length, garcons: eleves.filter((e) => e.sexe === 'M').length };
  }).filter((l) => l.filles + l.garcons > 0);
  const entrees = sco.inscriptions.filter((i) => i.type === 'nouvelle' && i.statut === 'validee').length;
  const transfertsIn = sco.transferts.filter((t) => t.sens === 'entrant' && t.etape >= 5).length;
  const transfertsOut = sco.transferts.filter((t) => t.sens === 'sortant' && t.etape >= 5).length;
  return (
    <>
      <PageHeader titre="Rapports" sousTitre="Année 2026-2027" />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'ministere', libelle: 'Statistiques ministère' },
          { valeur: 'exports', libelle: 'Exports' },
        ]}
      />
      {onglet === 'ministere' ? (
        <div className="stack">
          <Grille colonnes={4}>
            <StatTile libelle="Effectif total" valeur={entier(parNiveau.reduce((s, l) => s + l.filles + l.garcons, 0))} detail={`${entier(parNiveau.reduce((s, l) => s + l.filles, 0))} filles`} />
            <StatTile libelle="Entrées (nouvelles inscriptions)" valeur={entier(entrees)} />
            <StatTile libelle="Transferts entrants" valeur={entier(transfertsIn)} />
            <StatTile libelle="Sorties (transferts sortants)" valeur={entier(transfertsOut)} />
          </Grille>
          <Card
            titre="Effectifs par niveau et par sexe"
            action={
              <Bouton icone={Download} onClick={() => notifier('Statistiques exportées au format du ministère (Excel).', 'info')}>
                Exporter
              </Bouton>
            }
          >
            <Colonnes
              donnees={parNiveau}
              cleX="niveau"
              libelleX="Niveau"
              series={[
                { cle: 'filles', libelle: 'Filles' },
                { cle: 'garcons', libelle: 'Garçons' },
              ]}
              format={entier}
            />
          </Card>
          <p className="small muted">Les effectifs par âge demandent la date de naissance sur les contrats de Reporting (question ouverte RE-03).</p>
        </div>
      ) : (
        <div className="grid grid-main">
          <Card titre="Exports">
            <Tableau
              lignes={pf.exports}
              colonnes={[
                { cle: 't', libelle: 'Export', rendu: (x) => <strong>{x.type}</strong> },
                { cle: 'f', libelle: 'Format', rendu: (x) => x.format },
                { cle: 'd', libelle: 'Demandé le', rendu: (x) => dateCourte(x.date) },
                {
                  cle: 's',
                  libelle: '',
                  align: 'droite',
                  rendu: (x) =>
                    x.statut === 'pret' ? (
                      <Bouton variante="fantome" icone={Download} onClick={() => notifier(`${x.type.toLowerCase()}-${x.date}.${x.format === 'Excel' ? 'xlsx' : 'pdf'} téléchargé.`, 'info')}>
                        Télécharger
                      </Bouton>
                    ) : (
                      <Badge ton="attention">En préparation…</Badge>
                    ),
                },
              ]}
            />
          </Card>
          <Card titre="Planifier un export">
            <Formulaire colonnes={1}>
              <Champ libelle="Contenu">
                <Choix valeur={type} onChange={setType} options={(['Impayés', 'Effectifs'] as const).map((t) => ({ valeur: t, libelle: t }))} />
              </Champ>
              <Champ libelle="Format">
                <Choix valeur={format} onChange={setFormat} options={(['Excel', 'PDF'] as const).map((f) => ({ valeur: f, libelle: f }))} />
              </Champ>
            </Formulaire>
            <div className="wizard-actions">
              <Bouton
                variante="primaire"
                onClick={() => {
                  actionsPlateforme.planifierExport(type, format);
                  notifier('Export lancé : il sera prêt dans quelques instants.', 'info');
                }}
              >
                Lancer l’export
              </Bouton>
            </div>
          </Card>
        </div>
      )}
    </>
  );
}

const STATUT_TICKET: Record<Ticket['statut'], { ton: Ton; libelle: string }> = {
  ouvert: { ton: 'attention', libelle: 'Ouvert' },
  'en-cours': { ton: 'info', libelle: 'En cours' },
  resolu: { ton: 'bon', libelle: 'Résolu' },
};
const PRIORITE: Record<Ticket['priorite'], { ton: Ton; libelle: string }> = {
  haute: { ton: 'critique', libelle: 'Haute' },
  normale: { ton: 'attention', libelle: 'Normale' },
  basse: { ton: 'neutre', libelle: 'Basse' },
};

function CompteARebours({ jusqua }: { jusqua: number }) {
  const [now, setNow] = useState(Date.now());
  useEffect(() => {
    const t = setInterval(() => setNow(Date.now()), 1000);
    return () => clearInterval(t);
  }, []);
  const reste = Math.max(0, jusqua - now);
  const h = Math.floor(reste / 3600_000);
  const m = Math.floor((reste % 3600_000) / 60_000);
  const s = Math.floor((reste % 60_000) / 1000);
  return (
    <strong className="countdown">
      {String(h).padStart(2, '0')}:{String(m).padStart(2, '0')}:{String(s).padStart(2, '0')}
    </strong>
  );
}

function FilTicket({ t, cote }: { t: Ticket; cote: 'ecole' | 'support' }) {
  const [texte, setTexte] = useState('');
  return (
    <>
      <div className="thread-body thread-static">
        {t.echanges.map((e, i) => (
          <div key={i} className={`bubble ${e.de === cote ? 'mine' : ''}`}>
            {e.texte}
            <span className="bubble-time">
              {e.de === 'ecole' ? 'École' : 'Support'} · {e.date}
            </span>
          </div>
        ))}
      </div>
      {t.statut !== 'resolu' && (
        <div className="composer">
          <input className="input" value={texte} onChange={(e) => setTexte(e.target.value)} placeholder="Répondre…" aria-label="Réponse" />
          <Bouton
            variante="primaire"
            icone={MessageSquareReply}
            desactive={!texte.trim()}
            onClick={() => {
              actionsPlateforme.repondre(t.id, cote, texte.trim());
              setTexte('');
            }}
          >
            Envoyer
          </Bouton>
        </div>
      )}
    </>
  );
}

// 153-156. Abonnement de l'école et support
export function AbonnementPage() {
  const pf = useStore(plateforme);
  const [onglet, setOnglet] = useState<'abonnement' | 'support'>('abonnement');
  const [ticket, ouvrirTicket, fermerTicket] = useOuverture();
  const [detail, setDetail] = useState<string | null>(null);
  const [acces, ouvrirAcces, fermerAcces] = useOuverture<Ticket>();
  const ecole = pf.ecoles.find((e) => e.id === ECOLE_COURANTE_ID)!;
  const factures = pf.factures.filter((f) => f.ecoleId === ecole.id);
  const tickets = pf.tickets.filter((t) => t.ecoleId === ecole.id);
  const t = tickets.find((x) => x.id === detail);
  return (
    <>
      <PageHeader
        titre="Abonnement et support"
        actions={
          <Bouton variante="primaire" icone={LifeBuoy} onClick={() => ouvrirTicket(true)}>
            Ouvrir un ticket
          </Bouton>
        }
      />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'abonnement', libelle: 'Abonnement et consommation' },
          { valeur: 'support', libelle: 'Mes tickets', compteur: tickets.filter((x) => x.statut !== 'resolu').length },
        ]}
      />
      {onglet === 'abonnement' ? (
        <div className="stack">
          <Grille colonnes={4}>
            <StatTile libelle="Offre" valeur="Établissement" detail={`${fcfa(ecole.prixParEleve)} par élève et par mois`} statut={{ ton: 'bon', texte: 'Active' }} />
            <StatTile libelle="Effectif facturé" valeur={entier(ecole.eleves)} detail="élèves inscrits au 1er du mois" />
            <StatTile libelle="Quota SMS restant" valeur={entier(ecole.smsRestants)} detail="SMS d’absence, de relance et de bulletins" />
            <StatTile libelle="Fin de l’abonnement" valeur={dateCourte(ecole.finAbonnement!)} detail="renouvellement annuel" />
          </Grille>
          <Card titre="Factures SaaS">
            <Tableau
              lignes={factures}
              colonnes={[
                { cle: 'n', libelle: 'Facture', rendu: (f) => <code>{f.numero}</code> },
                { cle: 'p', libelle: 'Période', rendu: (f) => f.periode },
                { cle: 'm', libelle: 'Montant', align: 'droite', rendu: (f) => fcfa(f.effectif * f.prix) },
                { cle: 's', libelle: 'Statut', rendu: (f) => <StatutFacture f={f} /> },
                {
                  cle: 'a',
                  libelle: '',
                  align: 'droite',
                  rendu: () => (
                    <Bouton variante="fantome" icone={FileText} onClick={() => notifier('Facture PDF téléchargée.', 'info')}>
                      PDF
                    </Bouton>
                  ),
                },
              ]}
            />
          </Card>
        </div>
      ) : (
        <div className="grid grid-main">
          <Card titre="Mes tickets">
            <ul className="list">
              {tickets.map((x) => (
                <li key={x.id} className={`conv-item ${x.id === detail ? 'selected' : ''}`} onClick={() => setDetail(x.id)}>
                  <span>
                    <strong>{x.sujet}</strong>
                    <div className="small muted">
                      {x.numero} · {dateCourte(x.ouvertLe)}
                    </div>
                  </span>
                  <Badge ton={STATUT_TICKET[x.statut].ton}>{STATUT_TICKET[x.statut].libelle}</Badge>
                </li>
              ))}
            </ul>
          </Card>
          <Card titre={t ? `${t.numero} — ${t.sujet}` : 'Détail'}>
            {t ? (
              <>
                {t.acces ? (
                  <div className="callout callout-attention access">
                    <KeyRound size={16} aria-hidden /> Accès d’assistance actif ({t.acces.duree}) — fin dans <CompteARebours jusqua={t.acces.jusqua} />
                    <Bouton
                      variante="danger"
                      icone={ShieldOff}
                      onClick={() => {
                        actionsPlateforme.revoquerAcces(t.id);
                        notifier('Accès d’assistance révoqué.');
                      }}
                    >
                      Révoquer
                    </Bouton>
                  </div>
                ) : (
                  t.statut !== 'resolu' && (
                    <div className="toolbar mb">
                      <Bouton icone={KeyRound} onClick={() => ouvrirAcces(t)}>
                        Accorder un accès d’assistance
                      </Bouton>
                    </div>
                  )
                )}
                <FilTicket t={t} cote="ecole" />
              </>
            ) : (
              <Vide icone={LifeBuoy} titre="Choisissez un ticket" />
            )}
          </Card>
        </div>
      )}
      {ticket && <OuvrirTicket fermer={fermerTicket} />}
      {acces && <AccorderAcces t={acces} fermer={fermerAcces} />}
    </>
  );
}

function OuvrirTicket({ fermer }: { fermer: () => void }) {
  const [sujet, setSujet] = useState('');
  const [description, setDescription] = useState('');
  const [capture, setCapture] = useState<string | null>(null);
  return (
    <Dialogue
      titre="Ouvrir un ticket de support"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            icone={Send}
            desactive={!sujet.trim() || description.trim().length < 10}
            onClick={() => {
              actionsPlateforme.ouvrirTicket({ sujet, description, priorite: 'normale' });
              notifier('Ticket envoyé au support HBA Tech et Trade.');
              fermer();
            }}
          >
            Envoyer
          </Bouton>
        </>
      }
    >
      <Champ libelle="Sujet">
        <Texte valeur={sujet} onChange={setSujet} />
      </Champ>
      <Champ libelle="Description" aide="Écran concerné, étapes, message d’erreur">
        <Zone valeur={description} onChange={setDescription} lignes={5} />
      </Champ>
      <Depot fichier={capture} onChange={setCapture} accepte="image/*" texte="Captures d’écran" />
    </Dialogue>
  );
}

const DUREES: Array<[string, number]> = [
  ['15 min', 15],
  ['1 h', 60],
  ['4 h', 240],
  ['24 h', 1440],
];

function AccorderAcces({ t, fermer }: { t: Ticket; fermer: () => void }) {
  const [duree, setDuree] = useState('1 h');
  return (
    <Dialogue
      titre="Accorder un accès d’assistance"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            onClick={() => {
              actionsPlateforme.accorderAcces(t.id, DUREES.find((d) => d[0] === duree)![1], duree);
              notifier(`Accès accordé pour ${duree}.`);
              fermer();
            }}
          >
            Accorder
          </Bouton>
        </>
      }
    >
      <p>
        Le support pourra consulter les données de l’école en lecture pour traiter le ticket <strong>{t.numero}</strong>. Chaque action est journalisée.
      </p>
      <Champ libelle="Durée">
        <Choix valeur={duree} onChange={setDuree} options={DUREES.map(([d]) => ({ valeur: d, libelle: d }))} />
      </Champ>
    </Dialogue>
  );
}

const STATUT_ECOLE: Record<StatutEcole, { ton: Ton; libelle: string }> = {
  prospect: { ton: 'neutre', libelle: 'Prospect' },
  essai: { ton: 'info', libelle: 'Essai' },
  active: { ton: 'bon', libelle: 'Active' },
  suspendue: { ton: 'critique', libelle: 'Suspendue' },
  resiliee: { ton: 'neutre', libelle: 'Résiliée' },
};

function StatutFacture({ f }: { f: FactureSaas }) {
  return f.statut === 'payee' ? <Badge ton="bon">Payée</Badge> : f.statut === 'en-retard' ? <Badge ton="critique">En retard</Badge> : <Badge ton="attention">Émise</Badge>;
}

// 157-158. Écoles clientes
export function EcolesClientesPage() {
  const pf = useStore(plateforme);
  const naviguer = useNavigate();
  const [creation, ouvrirCreation, fermerCreation] = useOuverture();
  return (
    <>
      <PageHeader
        titre="Écoles clientes"
        actions={
          <Bouton variante="primaire" icone={Plus} onClick={() => ouvrirCreation(true)}>
            Nouvelle école
          </Bouton>
        }
      />
      <Card>
        <TableauDonnees
          lignes={pf.ecoles}
          cle={(e) => e.id}
          recherche={(e) => `${e.nom} ${e.ville}`}
          filtres={[{ libelle: 'Statut', options: (Object.keys(STATUT_ECOLE) as StatutEcole[]).map((s) => ({ valeur: s, libelle: STATUT_ECOLE[s].libelle })), garde: (e, v) => e.statut === v }]}
          onLigne={(e) => naviguer(`/ecoles-clientes/${e.id}`)}
          colonnes={[
            { cle: 'n', libelle: 'École', rendu: (e) => <strong>{e.nom}</strong> },
            { cle: 'v', libelle: 'Ville', rendu: (e) => e.ville },
            { cle: 's', libelle: 'Statut', rendu: (e) => <Badge ton={STATUT_ECOLE[e.statut].ton}>{STATUT_ECOLE[e.statut].libelle}</Badge> },
            { cle: 'e', libelle: 'Élèves', align: 'droite', rendu: (e) => (e.eleves ? entier(e.eleves) : '—') },
            { cle: 'f', libelle: 'Fin d’abonnement', rendu: (e) => (e.finAbonnement ? dateCourte(e.finAbonnement) : '—') },
          ]}
        />
      </Card>
      {creation && <CreerEcole fermer={fermerCreation} />}
    </>
  );
}

function CreerEcole({ fermer }: { fermer: () => void }) {
  const naviguer = useNavigate();
  const [e, setE] = useState({ nom: '', ville: '', contact: '', telephone: '+229 01 ' });
  return (
    <Dialogue
      titre="Créer une école cliente (prospect)"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!e.nom.trim() || !e.ville.trim()}
            onClick={() => {
              const id = actionsPlateforme.creerEcole(e);
              notifier(`${e.nom} créée en prospect.`);
              fermer();
              naviguer(`/ecoles-clientes/${id}`);
            }}
          >
            Créer
          </Bouton>
        </>
      }
    >
      <Formulaire>
        <Champ libelle="Nom de l’école" large>
          <Texte valeur={e.nom} onChange={(nom) => setE({ ...e, nom })} />
        </Champ>
        <Champ libelle="Ville">
          <Texte valeur={e.ville} onChange={(ville) => setE({ ...e, ville })} />
        </Champ>
        <Champ libelle="Contact">
          <Texte valeur={e.contact} onChange={(contact) => setE({ ...e, contact })} placeholder="Fondateur, directeur…" />
        </Champ>
        <Champ libelle="Téléphone" large>
          <Texte type="tel" valeur={e.telephone} onChange={(telephone) => setE({ ...e, telephone })} />
        </Champ>
      </Formulaire>
    </Dialogue>
  );
}

// 159, 161. Détail d'une école cliente
export function EcoleClientePage() {
  const { id } = useParams();
  const pf = useStore(plateforme);
  const naviguer = useNavigate();
  const [suspension, ouvrirSuspension, fermerSuspension] = useOuverture();
  const [sms, ouvrirSms, fermerSms] = useOuverture();
  const e = pf.ecoles.find((x) => x.id === id);
  if (!e) return <Vide icone={SearchX} titre="École introuvable" />;
  const factures = pf.factures.filter((f) => f.ecoleId === e.id);
  const tickets = pf.tickets.filter((t) => t.ecoleId === e.id);
  return (
    <>
      <PageHeader
        titre={e.nom}
        sousTitre={`${e.ville} · ${e.contact} · ${e.telephone}`}
        retour="/ecoles-clientes"
        actions={
          <>
            <Badge ton={STATUT_ECOLE[e.statut].ton}>{STATUT_ECOLE[e.statut].libelle}</Badge>
            {e.statut === 'prospect' && (
              <Bouton
                onClick={() => {
                  actionsPlateforme.changerStatut(e.id, 'essai', '2027-01-09');
                  notifier('Essai de 30 jours démarré.');
                }}
              >
                Démarrer l’essai (30 jours)
              </Bouton>
            )}
            {(e.statut === 'essai' || e.statut === 'suspendue' || e.statut === 'prospect') && (
              <Bouton
                variante="primaire"
                onClick={() => {
                  actionsPlateforme.changerStatut(e.id, 'active', '2027-08-31');
                  notifier('Abonnement activé.');
                }}
              >
                Activer l’abonnement
              </Bouton>
            )}
            {(e.statut === 'active' || e.statut === 'essai') && (
              <Bouton variante="danger" onClick={() => ouvrirSuspension(true)}>
                Suspendre
              </Bouton>
            )}
          </>
        }
      />
      <div className="grid grid-main">
        <Card titre="Abonnement en cours">
          <Infos
            lignes={[
              ['Statut', STATUT_ECOLE[e.statut].libelle],
              ['Élèves facturés', e.eleves ? entier(e.eleves) : '—'],
              ['Prix par élève', fcfa(e.prixParEleve)],
              ['Montant mensuel', fcfa(e.eleves * e.prixParEleve)],
              ['Fin d’abonnement', e.finAbonnement ? dateCourte(e.finAbonnement) : '—'],
            ]}
          />
        </Card>
        <Card
          titre="Portefeuille SMS"
          action={
            <Bouton icone={Smartphone} onClick={() => ouvrirSms(true)}>
              Acheter un pack
            </Bouton>
          }
        >
          <div className="stat-value">{entier(e.smsRestants)} SMS</div>
          {e.smsRestants < 500 && <Badge ton="attention">Quota bas</Badge>}
        </Card>
      </div>
      <div className="grid grid-2 mt">
        <Card titre="Factures">
          <Tableau
            lignes={factures}
            vide="Aucune facture."
            colonnes={[
              { cle: 'n', libelle: 'Facture', rendu: (f) => <code>{f.numero}</code> },
              { cle: 'p', libelle: 'Période', rendu: (f) => f.periode },
              { cle: 'm', libelle: 'Montant', align: 'droite', rendu: (f) => fcfa(f.effectif * f.prix) },
              { cle: 's', libelle: 'Statut', rendu: (f) => <StatutFacture f={f} /> },
            ]}
          />
        </Card>
        <Card titre="Tickets">
          <Tableau
            lignes={tickets}
            vide="Aucun ticket."
            colonnes={[
              { cle: 'n', libelle: 'N°', rendu: (t) => <code>{t.numero}</code> },
              { cle: 's', libelle: 'Sujet', rendu: (t) => <button className="link" onClick={() => naviguer(`/tickets/${t.id}`)}>{t.sujet}</button> },
              { cle: 'st', libelle: 'Statut', rendu: (t) => <Badge ton={STATUT_TICKET[t.statut].ton}>{STATUT_TICKET[t.statut].libelle}</Badge> },
            ]}
          />
        </Card>
      </div>
      {suspension && (
        <Confirmation
          titre={`Suspendre ${e.nom}`}
          message="Les connexions de l’école seront bloquées : les utilisateurs verront « L’accès de votre école est suspendu. Contactez votre fondateur. »"
          motif="obligatoire"
          libelleAction="Suspendre"
          danger
          fermer={fermerSuspension}
          confirmer={() => {
            actionsPlateforme.changerStatut(e.id, 'suspendue');
            notifier('École suspendue.');
          }}
        />
      )}
      {sms && <AcheterSms e={e} fermer={fermerSms} />}
    </>
  );
}

const PACKS: Array<[number, number]> = [
  [1_000, 15_000],
  [5_000, 65_000],
  [10_000, 120_000],
];

function AcheterSms({ e, fermer }: { e: EcoleCliente; fermer: () => void }) {
  const [pack, setPack] = useState(1);
  const [n, prix] = PACKS[pack];
  return (
    <Dialogue
      titre={`Pack SMS — ${e.nom}`}
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            onClick={() => {
              actionsPlateforme.acheterSms(e.id, n);
              notifier(`${entier(n)} SMS ajoutés, facturés ${fcfa(prix)}.`);
              fermer();
            }}
          >
            Confirmer l’achat
          </Bouton>
        </>
      }
    >
      <div className="radio-list">
        {PACKS.map(([nb, p], i) => (
          <label key={nb} className={`radio-card ${pack === i ? 'on' : ''}`}>
            <input type="radio" checked={pack === i} onChange={() => setPack(i)} />
            <strong>{entier(nb)} SMS</strong>
            <span className="small muted">
              {fcfa(p)} · {Math.round(p / nb)} FCFA le SMS
            </span>
          </label>
        ))}
      </div>
      <p className="muted">
        Le montant de {fcfa(prix)} sera ajouté à la prochaine facture SaaS de l’école. Nouveau solde : {entier(e.smsRestants + n)} SMS.
      </p>
    </Dialogue>
  );
}

// 160. Factures SaaS
export function FacturesSaasPage() {
  const pf = useStore(plateforme);
  const [paiement, ouvrirPaiement, fermerPaiement] = useOuverture<FactureSaas>();
  const nom = (id: string) => pf.ecoles.find((e) => e.id === id)?.nom ?? id;
  const impayees = pf.factures.filter((f) => f.statut !== 'payee');
  return (
    <>
      <PageHeader
        titre="Factures SaaS"
        actions={
          <Bouton
            variante="primaire"
            icone={Receipt}
            onClick={() => {
              actionsPlateforme.emettreFactures();
              notifier('Factures de janvier 2027 émises pour les écoles actives.');
            }}
          >
            Émettre les factures
          </Bouton>
        }
      />
      <Grille colonnes={3}>
        <StatTile libelle="Facturé (décembre)" valeur={entier(pf.factures.filter((f) => f.periode === 'Décembre 2026').reduce((s, f) => s + f.effectif * f.prix, 0))} unite="FCFA" />
        <StatTile libelle="Restant à encaisser" valeur={entier(impayees.reduce((s, f) => s + f.effectif * f.prix, 0))} unite="FCFA" />
        <StatTile libelle="En retard" valeur={entier(pf.factures.filter((f) => f.statut === 'en-retard').length)} statut={{ ton: 'critique', texte: 'Relancer' }} />
      </Grille>
      <Card className="mt">
        <TableauDonnees
          lignes={pf.factures}
          cle={(f) => f.numero}
          recherche={(f) => `${f.numero} ${nom(f.ecoleId)}`}
          filtres={[{ libelle: 'Statut', options: [{ valeur: 'emise', libelle: 'Émise' }, { valeur: 'payee', libelle: 'Payée' }, { valeur: 'en-retard', libelle: 'En retard' }], garde: (f, v) => f.statut === v }]}
          parPage={12}
          colonnes={[
            { cle: 'n', libelle: 'Numéro', rendu: (f) => <code>{f.numero}</code> },
            { cle: 'e', libelle: 'École', rendu: (f) => <strong>{nom(f.ecoleId)}</strong> },
            { cle: 'c', libelle: 'Calcul', rendu: (f) => `${entier(f.effectif)} × ${fcfa(f.prix)}` },
            { cle: 'm', libelle: 'Montant', align: 'droite', rendu: (f) => fcfa(f.effectif * f.prix) },
            { cle: 'd', libelle: 'Échéance', rendu: (f) => dateCourte(f.echeance) },
            { cle: 's', libelle: 'Statut', rendu: (f) => <StatutFacture f={f} /> },
            {
              cle: 'a',
              libelle: '',
              align: 'droite',
              rendu: (f) => (
                <span className="row-actions">
                  <Bouton variante="fantome" icone={FileText} onClick={() => notifier(`${f.numero}.pdf téléchargé.`, 'info')}>
                    PDF
                  </Bouton>
                  {f.statut !== 'payee' && (
                    <Bouton variante="fantome" onClick={() => ouvrirPaiement(f)}>
                      Enregistrer un paiement
                    </Bouton>
                  )}
                </span>
              ),
            },
          ]}
        />
      </Card>
      {paiement && (
        <Confirmation
          titre="Enregistrer un paiement"
          message={`${nom(paiement.ecoleId)} — ${paiement.numero} : ${fcfa(paiement.effectif * paiement.prix)} reçus.`}
          libelleAction="Enregistrer"
          fermer={fermerPaiement}
          confirmer={() => {
            actionsPlateforme.enregistrerPaiement(paiement.numero);
            notifier('Paiement enregistré.');
          }}
        />
      )}
    </>
  );
}

// 162. Tickets de support (toutes écoles)
export function TicketsPage() {
  const pf = useStore(plateforme);
  const { id } = useParams();
  const naviguer = useNavigate();
  const t = pf.tickets.find((x) => x.id === id) ?? pf.tickets[0];
  const nom = (eid: string) => pf.ecoles.find((e) => e.id === eid)?.nom ?? eid;
  return (
    <>
      <PageHeader titre="Tickets de support" sousTitre="Toutes les écoles" />
      <div className="grid grid-main">
        <Card>
          <TableauDonnees
            lignes={pf.tickets}
            cle={(x) => x.id}
            filtres={[
              { libelle: 'Statut', options: (Object.keys(STATUT_TICKET) as Ticket['statut'][]).map((s) => ({ valeur: s, libelle: STATUT_TICKET[s].libelle })), garde: (x, v) => x.statut === v },
              { libelle: 'Priorité', options: (Object.keys(PRIORITE) as Ticket['priorite'][]).map((s) => ({ valeur: s, libelle: PRIORITE[s].libelle })), garde: (x, v) => x.priorite === v },
            ]}
            onLigne={(x) => naviguer(`/tickets/${x.id}`)}
            colonnes={[
              { cle: 'n', libelle: 'N°', rendu: (x) => <code>{x.numero}</code> },
              { cle: 'e', libelle: 'École', rendu: (x) => nom(x.ecoleId) },
              { cle: 's', libelle: 'Sujet', rendu: (x) => <strong>{x.sujet}</strong> },
              { cle: 'p', libelle: 'Priorité', rendu: (x) => <Badge ton={PRIORITE[x.priorite].ton}>{PRIORITE[x.priorite].libelle}</Badge> },
              { cle: 'st', libelle: 'Statut', rendu: (x) => <Badge ton={STATUT_TICKET[x.statut].ton}>{STATUT_TICKET[x.statut].libelle}</Badge> },
            ]}
          />
        </Card>
        {t && (
          <Card
            titre={`${t.numero} — ${t.sujet}`}
            sousTitre={nom(t.ecoleId)}
            action={
              t.statut !== 'resolu' && (
                <Bouton
                  onClick={() => {
                    actionsPlateforme.resoudre(t.id);
                    notifier('Ticket résolu.');
                  }}
                >
                  Marquer résolu
                </Bouton>
              )
            }
          >
            {t.acces ? (
              <p className="callout callout-info access">
                <KeyRound size={16} aria-hidden /> Accès d’assistance accordé par l’école ({t.acces.duree}) — fin dans <CompteARebours jusqua={t.acces.jusqua} />
              </p>
            ) : (
              <p className="callout">
                <Clock size={14} aria-hidden /> Aucun accès d’assistance accordé : demandez-le à l’école pour consulter ses données.
              </p>
            )}
            <FilTicket t={t} cote="support" />
          </Card>
        )}
      </div>
    </>
  );
}

export const ROUTES_PLATEFORME: Route[] = [
  { chemin: 'rapports', element: <RapportsPage /> },
  { chemin: 'abonnement', element: <AbonnementPage /> },
  { chemin: 'ecoles-clientes', element: <EcolesClientesPage /> },
  { chemin: 'ecoles-clientes/:id', element: <EcoleClientePage /> },
  { chemin: 'factures-saas', element: <FacturesSaasPage /> },
  { chemin: 'tickets', element: <TicketsPage /> },
  { chemin: 'tickets/:id', element: <TicketsPage /> },
];


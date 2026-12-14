import { useEffect, useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { Ban, BellRing, GraduationCap, CheckCircle2, CircleHelp, CloudUpload, Laptop, LogOut, Mail, Phone, RefreshCw, ScanLine, ShieldCheck, Smartphone } from 'lucide-react';
import { Confirmation, useOuverture } from '../../components/dialogue';
import { Champ, Choix, Interrupteur, MotDePasse, Texte } from '../../components/formulaire';
import { Onglets } from '../../components/navigation';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Infos, PageHeader, Tableau, Vide, type Ton } from '../../components/ui';
import { dateCourte, fcfa } from '../../domain/format';
import { ROLES } from '../../domain/roles';
import { actionsComptes, compteParEmail, compteParTelephone, comptesStore, PLATEFORME_ID, type Compte } from '../../demo/comptes';
import { plateforme } from '../../demo/plateforme';
import { administratif, verifierCarte } from '../../demo/administratif';
import { finance, LIBELLE_MODE } from '../../demo/finance';
import { actionsIdentite, identite, type ActionHorsLigne, type Notification } from '../../demo/identite';
import { classeDe, nomComplet, scolarite } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { useSession } from '../../session/SessionContext';
import { MODE_DEMO } from '../../api/client';
import { executer, reussir } from '../../api/http/executer';
import { chargerPreferences, preferencesHttp } from '../../api/http/synchro/preferences';
import { ConnexionHttp } from './connexionHttp';
import type { Route } from '../registre';

const TYPES_NOTIF: Record<Notification['type'], string> = {
  absence: 'Absence',
  note: 'Note publiée',
  bulletin: 'Bulletin',
  echeance: 'Échéance en retard',
  paiement: 'Paiement reçu',
  transfert: 'Transfert',
};

// 18. Mes notifications
export function NotificationsPage() {
  const { notifications } = useStore(identite);
  return (
    <>
      <PageHeader
        titre="Mes notifications"
        actions={
          <Bouton icone={CheckCircle2} desactive={notifications.every((n) => n.lue)} onClick={() => actionsIdentite.marquerLues()}>
            Tout marquer comme lu
          </Bouton>
        }
      />
      <Card>
        <ul className="list">
          {notifications.map((n) => (
            <li key={n.id} className={n.lue ? '' : 'unread-row'}>
              <span className="cell-person">
                <BellRing size={16} aria-hidden />
                <span>
                  <span className={n.lue ? '' : 'strong'}>{n.texte}</span>
                  <div className="small muted">
                    {TYPES_NOTIF[n.type]} · {n.date}
                  </div>
                </span>
              </span>
              {!n.lue && <Badge ton="info">Nouveau</Badge>}
            </li>
          ))}
        </ul>
      </Card>
    </>
  );
}

// 19-21. Mon compte, préférences, sessions
export function ComptePage() {
  const id = useStore(identite);
  const { utilisateur, role, compte, deconnecter } = useSession();
  const naviguer = useNavigate();
  const [onglet, setOnglet] = useState<'compte' | 'preferences' | 'sessions'>('compte');
  const [revocation, ouvrirRevocation, fermerRevocation] = useOuverture<string>();
  // Mode http : préférences lues sur le serveur à l'ouverture de l'onglet.
  useEffect(() => {
    if (!MODE_DEMO && onglet === 'preferences') void executer(chargerPreferences);
  }, [onglet]);
  return (
    <>
      <PageHeader
        titre="Mon compte"
        actions={
          <Bouton
            variante="danger"
            icone={LogOut}
            onClick={() => {
              deconnecter();
              naviguer('/connexion');
            }}
          >
            Se déconnecter
          </Bouton>
        }
      />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'compte', libelle: 'Mon compte' },
          { valeur: 'preferences', libelle: 'Préférences' },
          { valeur: 'sessions', libelle: 'Mes sessions', compteur: id.sessions.length },
        ]}
      />
      {onglet === 'compte' && (
        <div className="grid grid-main">
          <Card titre="Identité">
            <Infos
              lignes={[
                ['Nom', utilisateur?.nom],
                ['Téléphone', <span className="cell-person"><Phone size={14} /> {compte?.telephone}</span>],
                ['E-mail', <span className="cell-person"><Mail size={14} /> {compte?.email ?? '—'}</span>],
                ['Rôle actif', role ? ROLES[role].libelle : '—'],
              ]}
            />
          </Card>
          <Card titre="Rôles par école">
            <Tableau
              lignes={utilisateur?.rattachements ?? []}
              colonnes={[
                { cle: 'e', libelle: 'École', rendu: (r) => <strong>{r.ecole.nom}</strong> },
                { cle: 'r', libelle: 'Rôles', rendu: (r) => r.roles.map((x) => ROLES[x].libelle).join(', ') },
              ]}
            />
          </Card>
        </div>
      )}
      {onglet === 'preferences' && (
        <Card titre="Préférences de notification">
          <Champ libelle="Langue des messages">
            <Choix
              valeur={id.preferences.langue}
              onChange={(l) => (MODE_DEMO ? actionsIdentite.changerLangue(l) : void reussir(() => preferencesHttp.changerLangue(l), 'Langue enregistrée.'))}
              options={[
                { valeur: 'fr', libelle: 'Français' },
                { valeur: 'fon', libelle: 'Fon' },
                { valeur: 'en', libelle: 'Anglais' },
              ]}
            />
          </Champ>
          <table className="mt">
            <thead>
              <tr>
                <th>Événement</th>
                <th>Application</th>
                <th>SMS</th>
                <th>E-mail</th>
              </tr>
            </thead>
            <tbody>
              {(Object.keys(TYPES_NOTIF) as Notification['type'][]).map((t) => (
                <tr key={t}>
                  <td>{TYPES_NOTIF[t]}</td>
                  {(['push', 'sms', 'email'] as const).map((c) => (
                    <td key={c}>
                      <Interrupteur actif={id.preferences.canaux[t][c]} libelle={`${TYPES_NOTIF[t]} par ${c}`} onChange={() => (MODE_DEMO ? actionsIdentite.basculerCanal(t, c) : void reussir(() => preferencesHttp.basculerCanal(t, c)))}
                      />
                    </td>
                  ))}
                </tr>
              ))}
            </tbody>
          </table>
        </Card>
      )}
      {onglet === 'sessions' && (
        <Card titre="Appareils connectés">
          <ul className="list">
            {id.sessions.map((s) => (
              <li key={s.id}>
                <span className="cell-person">
                  {s.appareil.includes('Android') ? <Smartphone size={18} /> : <Laptop size={18} />}
                  <span>
                    <strong>{s.appareil}</strong>
                    <div className="small muted">
                      {s.lieu} · {s.derniere}
                    </div>
                  </span>
                </span>
                {s.courante ? (
                  <Badge ton="bon">Cet appareil</Badge>
                ) : (
                  <Bouton variante="fantome" onClick={() => ouvrirRevocation(s.id)}>
                    Révoquer
                  </Bouton>
                )}
              </li>
            ))}
          </ul>
        </Card>
      )}
      {revocation && (
        <Confirmation
          titre="Révoquer la session"
          message="L’appareil sera déconnecté immédiatement et devra se reconnecter par code SMS."
          libelleAction="Révoquer"
          danger
          fermer={fermerRevocation}
          confirmer={() => {
            actionsIdentite.revoquerSession(revocation);
            notifier('Session révoquée.');
          }}
        />
      )}
    </>
  );
}

const STATUT_SYNC: Record<ActionHorsLigne['statut'], { ton: Ton; libelle: string }> = {
  envoyee: { ton: 'bon', libelle: 'Envoyée' },
  attente: { ton: 'attention', libelle: 'En attente' },
  echec: { ton: 'critique', libelle: 'En échec' },
};

// 22. File de synchronisation hors ligne
export function SynchronisationPage() {
  const { horsLigne } = useStore(identite);
  const enAttente = horsLigne.filter((h) => h.statut !== 'envoyee').length;
  return (
    <>
      <PageHeader
        titre="Synchronisation"
        sousTitre={enAttente ? `${enAttente} action(s) en attente d’envoi` : 'Tout est synchronisé'}
        actions={
          <Bouton
            variante="primaire"
            icone={RefreshCw}
            desactive={!enAttente}
            onClick={() => {
              actionsIdentite.synchroniser();
              notifier('Synchronisation terminée.');
            }}
          >
            Synchroniser
          </Bouton>
        }
      />
      <Card>
        <Tableau
          lignes={horsLigne}
          colonnes={[
            { cle: 't', libelle: 'Action', rendu: (h) => <span className="cell-person"><CloudUpload size={15} /> <strong>{h.type}</strong></span> },
            { cle: 'd', libelle: 'Détail', rendu: (h) => h.detail },
            { cle: 'h', libelle: 'Enregistrée le', rendu: (h) => h.date },
            { cle: 's', libelle: 'Statut', rendu: (h) => <Badge ton={STATUT_SYNC[h.statut].ton}>{STATUT_SYNC[h.statut].libelle}</Badge> },
          ]}
        />
        {horsLigne.some((h) => h.statut === 'echec') && <p className="callout callout-critique mt">Un encaissement a échoué : le numéro de reçu existe déjà sur le serveur. Contactez la caisse principale.</p>}
      </Card>
    </>
  );
}

// 27. Vérification d'un reçu ou d'un document
export function VerifierPage() {
  const fin = useStore(finance);
  const adm = useStore(administratif);
  const sco = useStore(scolarite);
  const [numero, setNumero] = useState('');
  const [resultat, setResultat] = useState<null | { etat: 'authentique' | 'annule' | 'inconnu'; lignes: Array<[string, string]>; titre?: string }>(null);
  const verifier = () => {
    const n = numero.trim().toUpperCase();
    const recu = fin.recus.find((r) => r.numero === n);
    const doc = adm.registre.find((d) => d.numero === n);
    const carte = verifierCarte(n, adm);
    const nom = (id: string) => nomComplet(sco.eleves.find((e) => e.id === id)!);
    if (recu)
      setResultat({
        etat: recu.annule ? 'annule' : 'authentique',
        lignes: [
          ['Reçu', recu.numero],
          ['Date', `${dateCourte(recu.date)} ${recu.heure}`],
          ['Élève', nom(recu.eleveId)],
          ['Montant', fcfa(recu.montant)],
          ['Mode', LIBELLE_MODE[recu.mode]],
        ],
      });
    else if (doc)
      setResultat({
        etat: doc.statut === 'annule' ? 'annule' : 'authentique',
        lignes: [
          ['Document', doc.numero],
          ['Type', doc.type],
          ['Date', dateCourte(doc.date)],
          ['Élève', nom(doc.eleveId)],
        ],
      });
    else if (carte)
      setResultat({
        etat: carte.statut === 'valide' ? 'authentique' : 'annule',
        titre: carte.statut === 'valide' ? 'Carte valide' : carte.statut === 'remplacee' ? 'Carte remplacée' : 'Carte révoquée',
        lignes: [
          ['Carte', n],
          ['Élève', nomComplet(carte.eleve)],
          ['Classe', classeDe(sco, carte.eleve.classeId)?.nom ?? '—'],
          ...(carte.statut === 'remplacee' ? ([['Remplacée par', carte.carte.numero]] as Array<[string, string]>) : []),
          ...(carte.statut === 'revoquee' ? ([['Motif', carte.carte.historique.find((h) => h.action === 'revocation')?.motif ?? '—']] as Array<[string, string]>) : []),
        ],
      });
    else setResultat({ etat: 'inconnu', lignes: [['Numéro', n]] });
  };
  const ICONES = { authentique: ShieldCheck, annule: Ban, inconnu: CircleHelp };
  const TEXTES = { authentique: 'Authentique', annule: 'Annulé', inconnu: 'Inconnu' };
  return (
    <>
      <PageHeader titre="Vérifier un reçu ou un document" sousTitre="Saisissez le numéro, ou scannez le QR code avec un lecteur relié au poste" />
      <Card>
        <div className="toolbar">
          <div className="search">
            <ScanLine size={16} aria-hidden />
            <input value={numero} onChange={(e) => setNumero(e.target.value)} onKeyDown={(e) => e.key === 'Enter' && verifier()} placeholder="REC-P01-2026-004201, DOC-2026-000153 ou CARTE-2026-…" aria-label="Numéro" />
          </div>
          <Bouton variante="primaire" desactive={!numero.trim()} onClick={verifier}>
            Vérifier
          </Bouton>
        </div>
        <p className="small muted mt">
          Exemples :{' '}
          {[fin.recus[0]?.numero, adm.registre[5]?.numero, 'REC-P01-2026-999999']
            .filter((x): x is string => !!x)
            .map((x, i) => (
              <span key={x}>
                {i > 0 && ' · '}
                <button className="link" onClick={() => setNumero(x)}>
                  {x}
                </button>
              </span>
            ))}
        </p>
      </Card>
      {resultat &&
        (() => {
          const Icone = ICONES[resultat.etat];
          return (
            <Card className={`verify verify-${resultat.etat} mt`}>
              <div className="verify-head">
                <Icone size={30} aria-hidden />
                <strong>{resultat.titre ?? TEXTES[resultat.etat]}</strong>
              </div>
              {resultat.etat === 'inconnu' ? <p>Ce numéro n’existe pas dans les registres de l’école. Le document est peut-être falsifié.</p> : <Infos lignes={resultat.lignes} />}
            </Card>
          );
        })()}
    </>
  );
}

// 2-6. Connexion (hors coque)
type Etape = 'saisie' | 'otp' | 'nouveau-mdp' | 'choix' | 'bloque' | 'desactive';

const DEMO: Array<[string, string, string]> = [
  ['c-demo', 'Tous les rôles', 'demo@ecole.bj'],
  ['c-admin', 'Admin plateforme', 'support@hbatechettrade.com'],
  ['c-fondateur', 'Fondateur (3 écoles)', 'fondateur@leslauriers.bj'],
  ['c-directeur', 'Directrice', 'directeur@leslauriers.bj'],
  ['c-secretaire', 'Secrétaire', 'secretariat@leslauriers.bj'],
  ['c-caissier', 'Caissière', 'caisse@leslauriers.bj'],
  ['c-enseignant', 'Enseignant', '+229 01 97 00 10 07'],
  ['c-parent', 'Parent', '+229 01 97 12 34 56'],
  ['c-eleve', 'Élève', '+229 01 66 45 12 90'],
  ['c-suspendue', 'École suspendue', 'direction@petitsgenies.bj'],
];

function ConnexionDemo() {
  const naviguer = useNavigate();
  const { connecter, choisir } = useSession();
  const { comptes } = useStore(comptesStore);
  const { ecoles } = useStore(plateforme);
  // Retour de « mot de passe oublié » : onglet e-mail, adresse déjà saisie.
  const depuis = useLocation().state as { email?: string } | null;
  const [mode, setMode] = useState<'telephone' | 'email'>(depuis?.email ? 'email' : 'telephone');
  const [etape, setEtape] = useState<Etape>('saisie');
  const [tel, setTel] = useState('+229 01 ');
  const [code, setCode] = useState('');
  const [essais, setEssais] = useState(3);
  const [email, setEmail] = useState(depuis?.email ?? '');
  const [mdp, setMdp] = useState('');
  const [nouveau, setNouveau] = useState({ a: '', b: '' });
  const [erreur, setErreur] = useState('');
  const [compteId, setCompteId] = useState<string | null>(null);
  const compte = comptes.find((c) => c.id === compteId);
  const nomEcole = (id: string) => (id === PLATEFORME_ID ? 'Plateforme École' : (ecoles.find((e) => e.id === id)?.nom ?? id));

  const reinitialiser = (m: typeof mode) => {
    setMode(m);
    setEtape('saisie');
    setErreur('');
    setCode('');
  };

  // Après authentification : entrée directe s'il n'y a qu'un rôle, sinon choix de l'école et du rôle.
  const entrer = (id: string) => {
    const c = comptes.find((x) => x.id === id)!;
    actionsComptes.premiereConnexion(id);
    const choix = c.rattachements.flatMap((r) => r.roles.map((role) => ({ ecoleId: r.ecoleId, role })));
    if (choix.length === 1) {
      connecter(id);
      choisir(choix[0].ecoleId, choix[0].role);
      naviguer('/');
    } else {
      setCompteId(id);
      setEtape('choix');
    }
  };

  const etatCompte = (c: Compte | undefined) => {
    if (c?.statut === 'bloque') return setEtape('bloque');
    if (c?.statut === 'desactive') return setEtape('desactive');
    return null;
  };

  const demanderCode = () => {
    const c = compteParTelephone(tel);
    if (!c) return setErreur('Aucun compte pour ce numéro. Demandez à votre école de vous créer un compte.');
    setErreur('');
    if (etatCompte(c) === null) {
      setCompteId(c.id);
      setEssais(3);
      setEtape('otp');
    }
  };

  const verifierCode = () => {
    if (code === '123456') return entrer(compteId!);
    const reste = essais - 1;
    setEssais(reste);
    setCode('');
    if (reste === 0) {
      actionsComptes.bloquer(compteId!);
      setEtape('bloque');
    } else setErreur(`Code incorrect : ${reste} essai${reste > 1 ? 's' : ''} restant${reste > 1 ? 's' : ''}.`);
  };

  const seConnecterEmail = () => {
    const c = compteParEmail(email);
    if (!c || !c.motDePasse || c.motDePasse !== mdp) return setErreur('Identifiants incorrects');
    setErreur('');
    if (etatCompte(c) !== null) return;
    setCompteId(c.id);
    if (c.provisoire) setEtape('nouveau-mdp');
    else entrer(c.id);
  };

  const remplirDemo = (id: string, identifiant: string) => {
    if (identifiant.includes('@')) {
      reinitialiser('email');
      setEmail(identifiant);
      setMdp('demo');
    } else {
      reinitialiser('telephone');
      setTel(identifiant);
    }
    void id;
  };

  return (
    <div className="login">
      <div className="login-layout">
        <div className="login-card">
          <div className="brand">
            <span className="brand-mark">
              <GraduationCap size={20} aria-hidden />
            </span>
            <div>
              <strong>École</strong>
              <span className="muted small">Connexion</span>
            </div>
          </div>

          {etape === 'saisie' && (
            <>
              <Onglets
                actif={mode}
                onChange={reinitialiser}
                onglets={[
                  { valeur: 'telephone', libelle: 'Téléphone' },
                  { valeur: 'email', libelle: 'E-mail' },
                ]}
              />
              {mode === 'telephone' ? (
                <form
                  className="stack"
                  onSubmit={(e) => {
                    e.preventDefault();
                    demanderCode();
                  }}
                >
                  <Champ libelle="Numéro de téléphone" aide="Un code à 6 chiffres vous sera envoyé par SMS" erreur={erreur || undefined}>
                    <Texte type="tel" valeur={tel} onChange={setTel} />
                  </Champ>
                  <button className="btn btn-primaire btn-block" disabled={tel.replace(/\D/g, '').length < 11}>
                    Recevoir le code
                  </button>
                </form>
              ) : (
                <form
                  className="stack"
                  onSubmit={(e) => {
                    e.preventDefault();
                    seConnecterEmail();
                  }}
                >
                  <Champ libelle="E-mail">
                    <Texte type="email" valeur={email} onChange={setEmail} placeholder="prenom@ecole.bj" />
                  </Champ>
                  <Champ libelle="Mot de passe" erreur={erreur || undefined}>
                    <MotDePasse valeur={mdp} onChange={setMdp} />
                  </Champ>
                  <button className="btn btn-primaire btn-block" disabled={!email || !mdp}>
                    Se connecter
                  </button>
<Link className="link small lien-oubli" to="/mot-de-passe-oublie">
                    Mot de passe oublié ?
                  </Link>
                </form>
              )}
            </>
          )}

          {etape === 'otp' && compte && (
            <form
              className="stack"
              onSubmit={(e) => {
                e.preventDefault();
                if (code.length === 6) verifierCode();
              }}
            >
              <p className="m0">
                Code envoyé au <strong>{compte.telephone}</strong>.
              </p>
              <Champ libelle="Code reçu par SMS" erreur={erreur || undefined} aide="Démo : 123456">
                <input className="input otp" inputMode="numeric" maxLength={6} value={code} onChange={(e) => setCode(e.target.value.replace(/\D/g, ''))} autoFocus aria-label="Code reçu par SMS" />
              </Champ>
              <button className="btn btn-primaire btn-block" disabled={code.length !== 6}>
                Valider
              </button>
              <div className="login-links small">
                <button type="button" className="link" onClick={() => reinitialiser('telephone')}>
                  Changer de numéro
                </button>
                <button type="button" className="link" onClick={() => notifier('Nouveau code envoyé.', 'info')}>
                  Renvoyer le code
                </button>
              </div>
            </form>
          )}

          {etape === 'nouveau-mdp' && compte && (
            <form
              className="stack"
              onSubmit={(e) => {
                e.preventDefault();
                actionsComptes.changerMotDePasse(compte.id, nouveau.a);
                notifier('Mot de passe enregistré.');
                entrer(compte.id);
              }}
            >
              <p className="m0">
                Bienvenue {compte.nom}. Choisissez votre mot de passe pour remplacer le mot de passe provisoire.
              </p>
              <Champ libelle="Nouveau mot de passe" aide="8 caractères minimum">
                <MotDePasse nouveau valeur={nouveau.a} onChange={(a) => setNouveau({ ...nouveau, a })} />
              </Champ>
              <Champ libelle="Confirmer" erreur={nouveau.b && nouveau.a !== nouveau.b ? 'Les deux mots de passe diffèrent.' : undefined}>
                <MotDePasse nouveau valeur={nouveau.b} onChange={(b) => setNouveau({ ...nouveau, b })} />
              </Champ>
              <button className="btn btn-primaire btn-block" disabled={nouveau.a.length < 8 || nouveau.a !== nouveau.b}>
                Enregistrer et continuer
              </button>
            </form>
          )}

          {etape === 'bloque' && (
            <div className="state-block">
              <Ban size={32} className="text-critical" aria-hidden />
              <strong>Compte bloqué</strong>
              <p className="muted">Trop de codes erronés. Contactez la direction de votre école pour débloquer votre compte.</p>
              <button className="link" onClick={() => reinitialiser('telephone')}>
                Retour
              </button>
            </div>
          )}

          {etape === 'desactive' && (
            <div className="state-block">
              <Ban size={32} className="text-critical" aria-hidden />
              <strong>Compte désactivé</strong>
              <p className="muted">Ce compte n’a plus accès à l’application. Contactez votre école.</p>
              <button className="link" onClick={() => reinitialiser('telephone')}>
                Retour
              </button>
            </div>
          )}

          {etape === 'choix' && compte && (
            <>
              <p className="m0">
                Bonjour <strong>{compte.nom}</strong>, choisissez l’école et le rôle.
              </p>
              <div className="stack school-list">
                {compte.rattachements.map((r) => (
                  <div key={r.ecoleId} className="school-card">
                    <strong>{nomEcole(r.ecoleId)}</strong>
                    <div className="cell-badges">
                      {r.roles.map((ro) => (
                        <button
                          key={ro}
                          className="chip"
                          onClick={() => {
                            connecter(compte.id);
                            choisir(r.ecoleId, ro);
                            naviguer('/');
                          }}
                        >
                          {ROLES[ro].libelle}
                        </button>
                      ))}
                    </div>
                  </div>
                ))}
              </div>
            </>
          )}
        </div>

        <aside className="login-demo">
          <strong>Comptes de démonstration</strong>
          <p className="small muted">Code SMS : 123456 · mot de passe : demo</p>
          <ul className="list">
            {DEMO.map(([id, libelle, identifiant]) => (
              <li key={id}>
                <span>
                  {libelle}
                  <div className="small muted">{identifiant}</div>
                </span>
                <Bouton variante="fantome" onClick={() => remplirDemo(id, identifiant)}>
                  Utiliser
                </Bouton>
              </li>
            ))}
          </ul>
        </aside>
      </div>
    </div>
  );
}

export const ConnexionPage = MODE_DEMO ? ConnexionDemo : ConnexionHttp;

// 23. Accès refusé — école suspendue
export function SuspenduPage() {
  const { utilisateur, deconnecter, choisir } = useSession();
  const { ecoles } = useStore(plateforme);
  const naviguer = useNavigate();
  const autres = (utilisateur?.rattachements ?? []).filter((r) => {
    const statut = ecoles.find((e) => e.id === r.ecole.id)?.statut;
    return statut !== 'suspendue' && statut !== 'resiliee';
  });
  return (
    <div className="login">
      <div className="login-card">
        <Vide
          icone={Ban}
          titre="Accès suspendu"
          texte="L’accès de votre école est suspendu. Contactez votre fondateur."
          action={
            <div className="row-actions">
              {autres.length > 0 && (
                <Bouton
                  onClick={() => {
                    choisir(autres[0].ecole.id, autres[0].roles[0]);
                    naviguer('/');
                  }}
                >
                  Aller à {autres[0].ecole.nom}
                </Bouton>
              )}
              <Bouton
                variante="primaire"
                onClick={() => {
                  deconnecter();
                  naviguer('/connexion');
                }}
              >
                Se déconnecter
              </Bouton>
            </div>
          }
        />
      </div>
    </div>
  );
}

export const ROUTES_COMPTE: Route[] = [
  { chemin: 'notifications', element: <NotificationsPage /> },
  { chemin: 'compte', element: <ComptePage /> },
  { chemin: 'synchronisation', element: <SynchronisationPage /> },
  { chemin: 'verifier', element: <VerifierPage /> },
];

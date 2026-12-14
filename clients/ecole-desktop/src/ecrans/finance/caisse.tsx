import { useEffect, useMemo, useRef, useState } from 'react';
import { Navigate, useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { Ban, Banknote, CloudOff, Download, Loader2, Lock, LockOpen, Printer, RefreshCw, Search, Send, SearchX, Smartphone, Undo2 } from 'lucide-react';
import { Confirmation, Dialogue, useOuverture } from '../../components/dialogue';
import { EnteteEcole, Feuille, QrVerification } from '../../components/document';
import { Champ, Choix, Formulaire, Nombre, Texte } from '../../components/formulaire';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Grille, PageHeader, StatTile, Vide } from '../../components/ui';
import { AUJOURDHUI, dateCourte, enLettres, entier, fcfa } from '../../domain/format';
import { MODE_DEMO } from '../../api/client';
import { executer, reussir } from '../../api/http/executer';
import { financeHttp } from '../../api/http/synchro/finance';
import { abandonner, enAttenteDuCaissier, fileCaisse, type EncaissementEnAttente } from '../../api/http/synchro/caisseHorsLigne';
import { reseau } from '../../api/http/reseau';
import { fraisDuParent, MOYEN_DE_OPERATEUR, moyensPaiementHttp, type MoyenPaiementApi } from '../../api/http/synchro/moyensPaiement';
import { moyensDisponibles, paiements } from '../../demo/paiements';
import { useSession } from '../../session/SessionContext';
import { actionsFinance, finance, LIBELLE_MODE, soldeEleve, echeancier, type ModePaiement, type Recu } from '../../demo/finance';
import { classeDe, nomComplet, scolarite } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { CelluleEleve, PhotoEleve } from '../scolarite/commun';
import { TableauTranches } from './echeancier';

// 61. Ouvrir la caisse
function OuvrirCaisse() {
  const [poste, setPoste] = useState('Caisse principale (P01)');
  const [fond, setFond] = useState<number | ''>(50_000);
  return (
    <Card titre="Ouvrir la caisse" sousTitre="Aucune session de caisse n’est ouverte : les encaissements sont bloqués.">
      <Formulaire>
        <Champ libelle="Poste">
          <Choix valeur={poste} onChange={setPoste} options={['Caisse principale (P01)', 'Caisse annexe (P02)'].map((p) => ({ valeur: p, libelle: p }))} />
        </Champ>
        <Champ libelle="Fond de caisse (FCFA)" aide="Espèces présentes dans le tiroir à l’ouverture">
          <Nombre valeur={fond} onChange={setFond} min={0} etape={500} />
        </Champ>
      </Formulaire>
      <div className="wizard-actions">
        <Bouton
          variante="primaire"
          icone={LockOpen}
          desactive={fond === ''}
          onClick={() => {
            if (!MODE_DEMO) {
              void executer(() => financeHttp.ouvrirCaisse(poste, fond as number), 'Caisse ouverte.');
              return;
            }
            actionsFinance.ouvrirCaisse(poste, fond as number);
            notifier('Caisse ouverte.');
          }}
        >
          Ouvrir la caisse
        </Bouton>
      </div>
    </Card>
  );
}

// 62. Écran d'encaissement (+ 64 Mobile Money au guichet, 65 clôture)
export function CaissePage() {
  const fin = useStore(finance);
  const sco = useStore(scolarite);
  const naviguer = useNavigate();
  const [recherche, setRecherche] = useState('');
  const [eleveId, setEleveId] = useState<string | null>(null);
  const [montant, setMontant] = useState<number | ''>('');
  const [mode, setMode] = useState<'especes' | 'mm'>('especes');
  const [choixOperateur, setOperateur] = useState<ModePaiement>('mtn-momo');
  const { ecole } = useSession();
  // Mode http : réglage de l'école lu sur le serveur (opérateurs ouverts au guichet).
  const [reglage, setReglage] = useState<MoyenPaiementApi[]>([]);
  useEffect(() => {
    if (!MODE_DEMO) void moyensPaiementHttp.lire().then(setReglage, () => setReglage([]));
  }, []);
  const etatPaiements = useStore(paiements);
  const disponibles = MODE_DEMO
    ? moyensDisponibles(ecole?.id ?? '', 'caisse', etatPaiements).map((x) => x.moyen as ModePaiement)
    : reglage.filter((m) => m.ouvertCaisse).map((m) => MOYEN_DE_OPERATEUR[m.operateur] as ModePaiement);
  const fraisDe = (m: ModePaiement, total: number) => (MODE_DEMO ? 0 : fraisDuParent(reglage.find((x) => MOYEN_DE_OPERATEUR[x.operateur] === m), total));
  const operateur = disponibles.includes(choixOperateur) ? choixOperateur : disponibles[0];
  const [numero, setNumero] = useState('+229 01 ');
  const [mm, ouvrirMM, fermerMM] = useOuverture();
  const [params] = useSearchParams();
  const [cloture, ouvrirCloture, fermerCloture] = useOuverture(params.get('action') === 'cloturer' && fin.caisse.ouverte ? true : null);

  const resultats = useMemo(() => {
    const t = recherche.trim().toLowerCase();
    if (t.length < 2) return [];
    return sco.eleves.filter((e) => e.classeId && `${e.nom} ${e.prenoms} ${e.matricule}`.toLowerCase().includes(t)).slice(0, 8);
  }, [recherche, sco.eleves]);

  const eleve = sco.eleves.find((e) => e.id === eleveId);
  const solde = eleve ? soldeEleve(eleve.id, fin) : null;
  const montantOk = typeof montant === 'number' && montant > 0;

  const encaisser = (m: ModePaiement) => {
    if (!MODE_DEMO) {
      void executer(() => financeHttp.encaisser(eleve!.id, montant as number)).then((recu) => {
        if (!recu) return;
        notifier(recu.provisoire ? `Hors ligne : reçu provisoire ${recu.numero}, envoyé au serveur dès le retour de la connexion.` : `Reçu ${recu.numero} émis.`, recu.provisoire ? 'info' : undefined);
        naviguer(`/caisse/recu/${recu.numero}`);
      });
      return;
    }
    const recu = actionsFinance.encaisser(eleve!.id, montant as number, m);
    notifier(`Reçu ${recu.numero} émis.`);
    naviguer(`/caisse/recu/${recu.numero}`);
  };

  const duJour = fin.recus.filter((r) => r.date === AUJOURDHUI && !r.annule);
  const { joignable } = useStore(reseau);
  const file = useStore(fileCaisse);
  const enAttente = MODE_DEMO ? [] : enAttenteDuCaissier(file);
  const horsLigne = !MODE_DEMO && !joignable;

  return (
    <>
      <PageHeader
        titre="Caisse"
        sousTitre={fin.caisse.ouverte ? `${fin.caisse.poste} · ouverte depuis ${fin.caisse.ouverteA}` : undefined}
        actions={
          fin.caisse.ouverte && (
            <Bouton icone={Lock} onClick={() => ouvrirCloture(true)}>
              Clôturer la caisse
            </Bouton>
          )
        }
      />
      {!fin.caisse.ouverte ? (
        <>
          <p className="callout callout-critique">Caisse fermée : ouvrez une session pour encaisser.</p>
          <OuvrirCaisse />
        </>
      ) : (
        <>
        {horsLigne && (
          <p className="callout callout-attention">
            <CloudOff size={16} aria-hidden /> Pas de connexion au serveur : les espèces s’encaissent quand même, avec un reçu provisoire. Le Mobile Money attend le retour du réseau.
          </p>
        )}
        {enAttente.length > 0 && <FileAttente attente={enAttente} enCours={file.enCours} horsLigne={horsLigne} />}
        <div className="grid grid-cashier">
          <Card titre="Élève">
            <div className="search search-full">
              <Search size={16} aria-hidden />
              <input autoFocus value={recherche} onChange={(e) => setRecherche(e.target.value)} placeholder="Nom ou matricule" aria-label="Rechercher un élève" />
            </div>
            <ul className="list">
              {resultats.map((e) => (
                <li key={e.id} className={e.id === eleveId ? 'selected' : ''}>
                  <span className="cell-person">
                    <PhotoEleve eleve={e} petite />
                    <span>
                      <strong>{nomComplet(e)}</strong>
                      <div className="small muted">
                        {classeDe(sco, e.classeId)?.nom} · {e.matricule}
                      </div>
                    </span>
                  </span>
                  <Bouton variante={e.id === eleveId ? 'primaire' : 'secondaire'} onClick={() => setEleveId(e.id)}>
                    {e.id === eleveId ? 'Choisi' : 'Choisir'}
                  </Bouton>
                </li>
              ))}
              {recherche.length >= 2 && resultats.length === 0 && <li className="muted">Aucun élève trouvé.</li>}
            </ul>
            <p className="small muted mt">Aujourd’hui : {duJour.length} reçus, {fcfa(duJour.reduce((s, r) => s + r.montant, 0))}</p>
          </Card>
          <Card titre={eleve ? nomComplet(eleve) : 'Solde et échéances'} sousTitre={eleve ? `${classeDe(sco, eleve.classeId)?.nom} · ${eleve.matricule}` : 'Choisissez un élève à gauche.'}>
            {eleve && solde ? (
              <>
                <Grille colonnes={3}>
                  <StatTile libelle="Reste à payer" valeur={entier(solde.reste)} unite="FCFA" />
                  <StatTile libelle="Dont en retard" valeur={entier(solde.retard)} unite="FCFA" statut={solde.retard > 0 ? { ton: 'critique', texte: 'En retard' } : { ton: 'bon', texte: 'À jour' }} />
                  <StatTile libelle="Déjà payé" valeur={entier(solde.paye)} unite="FCFA" />
                </Grille>
                <div className="mt">
                  <TableauTranches tranches={echeancier(eleve.id, fin)} />
                </div>
                <div className="pay-box">
                  <Champ libelle="Montant (FCFA)">
                    <Nombre valeur={montant} onChange={setMontant} min={0} etape={500} />
                  </Champ>
                  <div className="quick">
                    {solde.retard > 0 && (
                      <Bouton variante="fantome" onClick={() => setMontant(solde.retard)}>
                        Retard ({entier(solde.retard)})
                      </Bouton>
                    )}
                    <Bouton variante="fantome" onClick={() => setMontant(solde.reste)}>
                      Solde ({entier(solde.reste)})
                    </Bouton>
                  </div>
                  <div className="radio-list radio-row">
                    <label className={`radio-card ${mode === 'especes' ? 'on' : ''}`}>
                      <input type="radio" checked={mode === 'especes'} onChange={() => setMode('especes')} />
                      <strong>
                        <Banknote size={16} aria-hidden /> Espèces
                      </strong>
                    </label>
                    <label className={`radio-card ${mode === 'mm' ? 'on' : ''} ${disponibles.length && !horsLigne ? '' : 'disabled'}`}>
                      <input type="radio" disabled={!disponibles.length || horsLigne} checked={mode === 'mm' && disponibles.length > 0 && !horsLigne} onChange={() => setMode('mm')} />
                      <strong>
                        <Smartphone size={16} aria-hidden /> Mobile Money
                      </strong>
                      {horsLigne ? (
                        <span className="small muted">Indisponible sans connexion</span>
                      ) : (
                        !disponibles.length && <span className="small muted">Aucun opérateur ouvert à la caisse</span>
                      )}
                    </label>
                  </div>
                  {mode === 'mm' && operateur && (
                    <Formulaire>
                      <Champ libelle="Opérateur">
                        <Choix
                          valeur={operateur}
                          onChange={setOperateur}
                          options={disponibles.map((m) => ({ valeur: m, libelle: LIBELLE_MODE[m] }))}
                        />
                      </Champ>
                      <Champ libelle="Numéro du parent">
                        <Texte type="tel" valeur={numero} onChange={setNumero} />
                      </Champ>
                    </Formulaire>
                  )}
                  <Bouton
                    variante="primaire"
                    desactive={!montantOk || (mode === 'mm' && !horsLigne && (!operateur || numero.replace(/\D/g, '').length < 11))}
                    onClick={() => (mode === 'especes' || horsLigne ? encaisser('especes') : ouvrirMM(true))}
                  >
                    Encaisser {montantOk ? fcfa(montant as number) : ''}
                  </Bouton>
                </div>
              </>
            ) : (
              <Vide icone={Search} titre="Aucun élève choisi" texte="Recherchez un élève par son nom ou son matricule." />
            )}
          </Card>
        </div>
        </>
      )}
      {mm && eleve && operateur && (
        <PaiementMobileMoney
          montant={montant as number}
          frais={fraisDe(operateur, montant as number)}
          operateur={operateur}
          numero={numero}
          fermer={fermerMM}
          lancer={MODE_DEMO ? undefined : () => financeHttp.encaisserMobileMoney(eleve.id, montant as number, operateur, numero)}
          confirme={(recu) => {
            fermerMM();
            if (!MODE_DEMO) {
              notifier(recu ? `Reçu ${recu} émis.` : 'Paiement confirmé.');
              if (recu) naviguer(`/caisse/recu/${recu}`);
              return;
            }
            encaisser(operateur);
          }}
        />
      )}
      {cloture && <CloturerCaisse fermer={fermerCloture} />}
    </>
  );
}

/** Encaissements hors ligne pas encore reçus par le serveur. */
function FileAttente({ attente, enCours, horsLigne }: { attente: EncaissementEnAttente[]; enCours: boolean; horsLigne: boolean }) {
  const sco = useStore(scolarite);
  const [abandon, ouvrirAbandon, fermerAbandon] = useOuverture<EncaissementEnAttente>();
  const total = attente.reduce((s, a) => s + a.montant, 0);
  return (
    <Card
      className="file-caisse"
      titre={`${attente.length} encaissement${attente.length > 1 ? 's' : ''} en attente d’envoi · ${fcfa(total)}`}
      sousTitre="Saisis sans connexion. Ils partent seuls au retour du réseau ; les reçus définitifs remplacent alors les reçus provisoires."
      action={
        <Bouton icone={enCours ? Loader2 : RefreshCw} desactive={enCours || horsLigne} onClick={() => void financeHttp.synchroniserCaisse()}>
          {enCours ? 'Envoi…' : 'Envoyer maintenant'}
        </Bouton>
      }
    >
      {attente.map((a) => {
        const e = sco.eleves.find((x) => x.id === a.eleveId);
        return (
          <div key={a.cle} className="file-ligne">
            <span>
              <strong>{e ? nomComplet(e) : 'Élève'}</strong> · {fcfa(a.montant)}
              <span className="small muted block">
                Reçu provisoire {a.numeroProvisoire} · saisi à {new Date(a.saisieLe).toLocaleTimeString('fr-FR', { hour: '2-digit', minute: '2-digit' })}
              </span>
              {a.erreur && <span className="small text-critical block">Refusé par le serveur : {a.erreur}</span>}
            </span>
            {a.erreur ? <Badge ton="critique">À régler</Badge> : <Badge ton="attention">En attente</Badge>}
            {a.erreur && (
              <Bouton variante="fantome" icone={Undo2} onClick={() => ouvrirAbandon(a)}>
                Abandonner
              </Bouton>
            )}
          </div>
        );
      })}
      {abandon && (
        <Confirmation
          titre="Abandonner l’encaissement"
          message={`Le reçu provisoire ${abandon.numeroProvisoire} de ${fcfa(abandon.montant)} sera retiré. Rendez l’argent à la famille.`}
          libelleAction="Abandonner"
          danger
          fermer={fermerAbandon}
          confirmer={() => {
            abandonner(abandon.cle);
            notifier('Encaissement abandonné : reçu provisoire retiré.');
          }}
        />
      )}
    </Card>
  );
}

// 64. Paiement Mobile Money initié au guichet
function PaiementMobileMoney({
  montant,
  frais,
  operateur,
  numero,
  fermer,
  confirme,
  lancer,
}: {
  montant: number;
  frais: number;
  operateur: ModePaiement;
  numero: string;
  fermer: () => void;
  confirme: (recu?: string | null) => void;
  /** Mode http : envoie la demande et attend l'issue ; absent en démo (confirmation simulée). */
  lancer?: () => Promise<{ reussi: boolean; recu: string | null }>;
}) {
  const [etat, setEtat] = useState<'attente' | 'echec'>('attente');
  const [essai, setEssai] = useState(0);
  const lance = useRef(-1);
  // Fenêtre fermée avant l'issue : le reçu éventuel reste visible dans le journal du jour.
  const ouverte = useRef(true);
  useEffect(() => {
    ouverte.current = true;
    return () => {
      ouverte.current = false;
    };
  }, []);
  useEffect(() => {
    if (etat !== 'attente') return;
    if (!lancer) {
      const t = setTimeout(() => confirme(), 4000);
      return () => clearTimeout(t);
    }
    // Une seule demande par essai (le double rendu de développement ne renvoie rien).
    if (lance.current === essai) return;
    lance.current = essai;
    void executer(lancer).then((issue) => {
      if (!ouverte.current) return void (issue?.reussi && notifier(`Paiement Mobile Money confirmé${issue.recu ? ` : reçu ${issue.recu}` : ''}.`));
      if (issue?.reussi) confirme(issue.recu);
      else setEtat('echec');
    });
  }, [etat, confirme, lancer, essai]);
  const reessayer = () => {
    setEssai(essai + 1);
    setEtat('attente');
  };
  return (
    <Dialogue
      titre={`Paiement ${LIBELLE_MODE[operateur]}`}
      fermer={fermer}
      actions={
        etat === 'attente' ? (
          <>
            {!lancer && (
              <Bouton variante="fantome" onClick={() => setEtat('echec')}>
                Simuler un échec
              </Bouton>
            )}
            <Bouton onClick={fermer}>Annuler</Bouton>
          </>
        ) : (
          <>
            <Bouton onClick={fermer}>Fermer</Bouton>
            <Bouton variante="primaire" onClick={reessayer}>
              Réessayer
            </Bouton>
          </>
        )
      }
    >
      {etat === 'attente' ? (
        <div className="mm-wait">
          <Loader2 className="spin" size={36} aria-hidden />
          <strong>En attente de confirmation du parent</strong>
          <p className="muted">
            Une demande de {fcfa(montant + frais)}
            {frais > 0 && ` (dont ${fcfa(frais)} de frais)`} a été envoyée au {numero}. Le parent valide avec son code secret sur son téléphone.
          </p>
        </div>
      ) : (
        <div className="mm-wait">
          <Ban size={36} className="text-critical" aria-hidden />
          <strong>Paiement échoué</strong>
          <p className="muted">Solde insuffisant ou délai dépassé. Aucun montant n’a été débité.</p>
        </div>
      )}
    </Dialogue>
  );
}

// 65. Clôturer la caisse
function CloturerCaisse({ fermer }: { fermer: () => void }) {
  const fin = finance.lire();
  const especes = fin.recus.filter((r) => r.date === AUJOURDHUI && !r.annule && r.mode === 'especes').reduce((s, r) => s + r.montant, 0);
  const attendu = fin.caisse.fond + especes;
  const [compte, setCompte] = useState<number | ''>('');
  const ecart = typeof compte === 'number' ? compte - attendu : null;
  const enAttente = MODE_DEMO ? 0 : enAttenteDuCaissier().length;
  return (
    <Dialogue
      titre="Clôturer la caisse"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={ecart === null || enAttente > 0}
            onClick={() => {
              if (!MODE_DEMO) {
                void reussir(() => financeHttp.cloturerCaisse(compte as number), ecart === 0 ? 'Caisse clôturée sans écart.' : `Caisse clôturée avec un écart de ${fcfa(ecart!)}.`).then((ok) => ok && fermer());
                return;
              }
              actionsFinance.cloturerCaisse();
              notifier(ecart === 0 ? 'Caisse clôturée sans écart.' : `Caisse clôturée avec un écart de ${fcfa(ecart!)}.`, ecart === 0 ? 'bon' : 'critique');
              fermer();
            }}
          >
            Clôturer
          </Bouton>
        </>
      }
    >
      {enAttente > 0 && (
        <p className="callout callout-critique">
          {enAttente} encaissement{enAttente > 1 ? 's' : ''} hors ligne pas encore envoyé{enAttente > 1 ? 's' : ''} au serveur : la clôture attend le retour de la connexion.
        </p>
      )}
      <dl className="infos infos-1">
        <div>
          <dt>Fond de caisse</dt>
          <dd>{fcfa(fin.caisse.fond)}</dd>
        </div>
        <div>
          <dt>Espèces encaissées</dt>
          <dd>{fcfa(especes)}</dd>
        </div>
        <div>
          <dt>Total attendu dans le tiroir</dt>
          <dd>{fcfa(attendu)}</dd>
        </div>
      </dl>
      <Champ libelle="Montant compté (FCFA)">
        <Nombre valeur={compte} onChange={setCompte} min={0} etape={25} />
      </Champ>
      {ecart !== null && (
        <div className={`ecart ${ecart === 0 ? 'ecart-ok' : 'ecart-ko'}`}>
          Écart : <strong>{ecart > 0 ? '+' : ''}{fcfa(ecart)}</strong> {ecart === 0 ? '— caisse juste' : ecart > 0 ? '— excédent' : '— manquant'}
        </div>
      )}
    </Dialogue>
  );
}

// 63. Reçu (+ 67 annulation)
export function RecuPage({ retour }: { retour: string }) {
  const { numero } = useParams();
  const fin = useStore(finance);
  const sco = useStore(scolarite);
  const [annulation, ouvrirAnnulation, fermerAnnulation] = useOuverture();
  const { remplaces } = useStore(fileCaisse);
  const recu = fin.recus.find((r) => r.numero === numero);
  // Reçu provisoire synchronisé : on passe au reçu définitif.
  if (!recu && numero && remplaces[numero]) return <Navigate to={retour === '/journal' ? `/journal/${remplaces[numero]}` : `${retour}/recu/${remplaces[numero]}`} replace />;
  if (!recu) return <Vide icone={SearchX} titre="Reçu introuvable" />;
  const eleve = sco.eleves.find((e) => e.id === recu.eleveId)!;
  return (
    <>
      <PageHeader
        titre={`Reçu ${recu.numero}`}
        retour={retour}
        actions={
          <>
            {!recu.annule && !recu.provisoire && (
              <Bouton variante="danger" icone={Ban} onClick={() => ouvrirAnnulation(true)}>
                Annuler le reçu
              </Bouton>
            )}
            <Bouton icone={Send} onClick={() => notifier(`Reçu envoyé par SMS au ${eleve.tuteurs[0]?.telephone ?? 'parent'}.`)}>
              Envoyer au parent
            </Bouton>
            <Bouton variante="primaire" icone={Printer} onClick={() => window.print()}>
              Imprimer
            </Bouton>
          </>
        }
      />
      {recu.annule && <p className="callout callout-critique">Reçu annulé : {recu.annule}</p>}
      {recu.provisoire && (
        <p className="callout callout-attention">
          Reçu provisoire, saisi sans connexion. Il sera remplacé par le reçu définitif (avec son QR de vérification) dès que la caisse retrouve le serveur.
        </p>
      )}
      <Feuille format="a5">
        <EnteteEcole ecole="Complexe scolaire Les Lauriers — Abomey-Calavi" />
        <h3>
          {recu.provisoire ? 'REÇU PROVISOIRE' : 'REÇU DE PAIEMENT'} {recu.annule && <span className="stamp">ANNULÉ</span>}
          {recu.provisoire && <span className="stamp stamp-provisoire">EN ATTENTE</span>}
        </h3>
        <table>
          <tbody>
            <tr>
              <th>N°</th>
              <td>{recu.numero}</td>
            </tr>
            <tr>
              <th>Date</th>
              <td>
                {dateCourte(recu.date)} à {recu.heure}
              </td>
            </tr>
            <tr>
              <th>Élève</th>
              <td>
                {nomComplet(eleve)} — {eleve.matricule}
              </td>
            </tr>
            <tr>
              <th>Classe</th>
              <td>{classeDe(sco, eleve.classeId)?.nom}</td>
            </tr>
            <tr>
              <th>Mode</th>
              <td>{LIBELLE_MODE[recu.mode]}</td>
            </tr>
            <tr>
              <th>Montant</th>
              <td>
                <strong>{fcfa(recu.montant)}</strong>
                <div className="small">({enLettres(recu.montant)} francs CFA)</div>
              </td>
            </tr>
          </tbody>
        </table>
        <h4>Imputations</h4>
        <table>
          <tbody>
            {recu.imputations.map((i) => (
              <tr key={i.tranche}>
                <td>{i.tranche}</td>
                <td className="num">{fcfa(i.montant)}</td>
              </tr>
            ))}
          </tbody>
        </table>
        <div className="paper-foot">
          <div className="small">
            Caissier : {recu.caissier}
            <br />
            Signature et cachet
          </div>
          {!recu.provisoire && <QrVerification valeur={recu.numero} />}
        </div>
      </Feuille>
      {annulation && (
        <Confirmation
          titre="Annuler le reçu"
          message={`Le reçu ${recu.numero} de ${fcfa(recu.montant)} sera annulé.`}
          consequences={['Les imputations sur l’échéancier seront retirées.', 'Une sortie de caisse du même montant est enregistrée.', 'Le QR code du reçu affichera « Annulé ».']}
          motif="obligatoire"
          libelleAction="Annuler le reçu"
          danger
          fermer={fermerAnnulation}
          confirmer={(m) => {
            if (!MODE_DEMO) {
              void executer(() => financeHttp.annulerRecu(recu.numero, m), 'Reçu annulé.');
              return;
            }
            actionsFinance.annulerRecu(recu.numero, m);
            notifier('Reçu annulé.');
          }}
        />
      )}
    </>
  );
}

// 66. Journal de caisse
export function JournalVue({ base }: { base: string }) {
  const fin = useStore(finance);
  const sco = useStore(scolarite);
  const naviguer = useNavigate();
  const [jour, setJour] = useState(AUJOURDHUI);
  const lignes = fin.recus.filter((r) => r.date === jour);
  const valides = lignes.filter((r) => !r.annule);
  const modes: ModePaiement[] = ['especes', 'mtn-momo', 'moov-money', 'celtiis-cash'];
  return (
    <>
      <Grille colonnes={5}>
        <StatTile libelle="Total" valeur={entier(valides.reduce((s, r) => s + r.montant, 0))} unite="FCFA" detail={`${valides.length} reçus`} />
        {modes.map((m) => {
          const l = valides.filter((r) => r.mode === m);
          return <StatTile key={m} libelle={LIBELLE_MODE[m]} valeur={entier(l.reduce((s, r) => s + r.montant, 0))} unite="FCFA" detail={`${l.length} reçus`} />;
        })}
      </Grille>
      <Card className="mt">
        <TableauDonnees
          lignes={lignes}
          cle={(r: Recu) => r.numero}
          recherche={(r) => {
            const e = sco.eleves.find((x) => x.id === r.eleveId);
            return `${r.numero} ${e ? nomComplet(e) : ''}`;
          }}
          onLigne={(r) => naviguer(`${base}/${r.numero}`)}
          outils={
            <>
              <input className="input input-inline" type="date" value={jour} onChange={(e) => setJour(e.target.value)} aria-label="Jour" />
              <Bouton icone={Download} onClick={() => notifier('Export Excel du journal généré.', 'info')}>
                Exporter
              </Bouton>
            </>
          }
          vide="Aucun encaissement ce jour."
          colonnes={[
            { cle: 'h', libelle: 'Heure', rendu: (r) => r.heure },
            { cle: 'n', libelle: 'Reçu', rendu: (r) => <code>{r.numero}</code> },
            { cle: 'e', libelle: 'Élève', rendu: (r) => <CelluleEleve eleve={sco.eleves.find((x) => x.id === r.eleveId)} /> },
            { cle: 'm', libelle: 'Mode', rendu: (r) => LIBELLE_MODE[r.mode] },
            { cle: 'mt', libelle: 'Montant', align: 'droite', rendu: (r) => (r.annule ? <s>{fcfa(r.montant)}</s> : fcfa(r.montant)) },
            { cle: 's', libelle: '', rendu: (r) => (r.annule ? <Badge ton="critique">Annulé</Badge> : r.provisoire ? <Badge ton="attention">Provisoire</Badge> : null) },
          ]}
        />
      </Card>
    </>
  );
}

export function JournalPage() {
  return (
    <>
      <PageHeader titre="Journal de caisse" />
      <JournalVue base="/journal" />
    </>
  );
}

import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { CalendarPlus, Lock, Save } from 'lucide-react';
import { MODE_DEMO } from '../../api/client';
import { reussir } from '../../api/http/executer';
import { parametresHttp } from '../../api/http/synchro/parametres';
import { Confirmation, useOuverture } from '../../components/dialogue';
import { lireFichier } from '../../components/export';
import { BoutonFichier, Champ, Choix, Formulaire, Texte } from '../../components/formulaire';
import { Etapes } from '../../components/navigation';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Infos, PageHeader, type Ton } from '../../components/ui';
import { dateCourte } from '../../domain/format';
import { actionsIdentite, identite, type ParametresEcole } from '../../demo/identite';
import { actionsScolarite, scolarite, type AnneeScolaire, type Periode } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { OngletsRoutes } from './commun';

const ONGLETS = [
  { chemin: '/parametres', libelle: 'École' },
  { chemin: '/parametres/utilisateurs', libelle: 'Utilisateurs' },
  { chemin: '/parametres/annees', libelle: 'Années scolaires' },
  { chemin: '/parametres/paiements', libelle: 'Moyens de paiement' },
];

export function EnteteParametres({ titre, actions }: { titre: string; actions?: React.ReactNode }) {
  return (
    <>
      <PageHeader titre={titre} actions={actions} />
      <OngletsRoutes onglets={ONGLETS} />
    </>
  );
}

// 28. Paramètres de l'école
export function ParametresEcolePage() {
  const { parametres } = useStore(identite);
  const [p, setP] = useState<ParametresEcole>(parametres);
  // Mode http : logo choisi, envoyé à l'enregistrement.
  const [nouveauLogo, setNouveauLogo] = useState<File | null>(null);
  // Valeurs rechargées du serveur (synchro, enregistrement) : le formulaire repart d'elles.
  useEffect(() => setP(parametres), [parametres]);
  const maj = <K extends keyof ParametresEcole>(k: K) => (v: ParametresEcole[K]) => setP({ ...p, [k]: v });
  const modifie = JSON.stringify(p) !== JSON.stringify(parametres);
  return (
    <>
      <EnteteParametres
        titre="Paramètres de l’école"
        actions={
          <Bouton
            variante="primaire"
            icone={Save}
            desactive={!modifie}
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => parametresHttp.enregistrer(p, nouveauLogo), 'Paramètres enregistrés.').then((ok) => ok && setNouveauLogo(null));
              actionsIdentite.enregistrerParametres(p);
              notifier('Paramètres enregistrés.');
            }}
          >
            Enregistrer
          </Bouton>
        }
      />
      {!MODE_DEMO && <p className="callout callout-info">Le nom de l’école est géré par la plateforme. La langue et l’arrondi ne sont pas encore enregistrés par le serveur.</p>}
      <div className="grid grid-main">
        <Card titre="Identité">
          <Formulaire>
            <Champ libelle="Nom de l’école" large>
              <Texte valeur={p.nom} onChange={maj('nom')} desactive={!MODE_DEMO} />
            </Champ>
            <Champ libelle="Adresse" large>
              <Texte valeur={p.adresse} onChange={maj('adresse')} />
            </Champ>
            <Champ libelle="Téléphone">
              <Texte type="tel" valeur={p.telephone} onChange={maj('telephone')} />
            </Champ>
            <Champ libelle="E-mail">
              <Texte type="email" valeur={p.email} onChange={maj('email')} />
            </Champ>
          </Formulaire>
        </Card>
        <Card titre="Logo">
          <div className="logo-preview">
            {p.logo ? <img className="logo-image" src={p.logo} alt="Logo de l’école" /> : <span className="brand-mark brand-mark-lg">LL</span>}
            <BoutonFichier
              accepte=".png,.jpg,.jpeg"
              onFichier={async (f) => {
                if (!/^image\/(png|jpeg)$/.test(f.type)) return notifier('Format accepté : PNG ou JPG.', 'critique');
                if (f.size > 1024 * 1024) return notifier('Image trop lourde : 1 Mo au plus.', 'critique');
                setP({ ...p, logo: await lireFichier(f) });
                setNouveauLogo(f);
                notifier('Nouveau logo prêt : cliquez sur Enregistrer pour l’appliquer.', 'info');
              }}
            >
              Changer le logo
            </BoutonFichier>
            <span className="small muted">PNG ou JPG, 512 × 512 px conseillé. Imprimé sur les reçus, bulletins et cartes.</span>
          </div>
        </Card>
      </div>
      <Card titre="Pédagogie">
        <Formulaire colonnes={3}>
          <Champ libelle="Langue par défaut" aide="Langue des SMS et des documents envoyés aux familles">
            <Choix
              valeur={p.langue}
              onChange={maj('langue')}
              desactive={!MODE_DEMO}
              options={[
                { valeur: 'fr', libelle: 'Français' },
                { valeur: 'fon', libelle: 'Fon' },
                { valeur: 'en', libelle: 'Anglais' },
              ]}
            />
          </Champ>
          <Champ libelle="Arrondi des moyennes">
            <Choix
              valeur={p.arrondi}
              onChange={maj('arrondi')}
              desactive={!MODE_DEMO}
              options={[
                { valeur: '0.01', libelle: 'Au centième (12,37)' },
                { valeur: '0.25', libelle: 'Au quart de point (12,25)' },
                { valeur: '0.5', libelle: 'Au demi-point (12,5)' },
              ]}
            />
          </Champ>
          <Champ libelle="Découpage par défaut">
            <Choix
              valeur={p.decoupage}
              onChange={maj('decoupage')}
              options={[
                { valeur: 'trimestres', libelle: '3 trimestres' },
                { valeur: 'semestres', libelle: '2 semestres' },
              ]}
            />
          </Champ>
        </Formulaire>
      </Card>
    </>
  );
}

const STATUT_ANNEE: Record<AnneeScolaire['statut'], { ton: Ton; libelle: string }> = {
  preparation: { ton: 'info', libelle: 'En préparation' },
  ouverte: { ton: 'bon', libelle: 'Ouverte' },
  cloturee: { ton: 'neutre', libelle: 'Clôturée' },
};

// 33, 35
export function AnneesPage() {
  const { annees } = useStore(scolarite);
  const naviguer = useNavigate();
  const [cloture, ouvrirCloture, fermerCloture] = useOuverture<AnneeScolaire>();
  return (
    <>
      <EnteteParametres
        titre="Années scolaires"
        actions={
          <Bouton variante="primaire" icone={CalendarPlus} onClick={() => naviguer('/parametres/annees/ouvrir')}>
            Ouvrir une année scolaire
          </Bouton>
        }
      />
      <Card>
        <TableauDonnees
          lignes={[...annees].reverse()}
          cle={(a) => a.id}
          colonnes={[
            { cle: 'lib', libelle: 'Année', rendu: (a) => <strong>{a.libelle}</strong> },
            { cle: 'dates', libelle: 'Dates', rendu: (a) => `${dateCourte(a.debut)} → ${dateCourte(a.fin)}` },
            { cle: 'dec', libelle: 'Découpage', rendu: (a) => (a.periodes.length ? `${a.periodes.length} ${a.periodes.length === 3 ? 'trimestres' : 'semestres'}` : '—') },
            { cle: 'statut', libelle: 'Statut', rendu: (a) => <Badge ton={STATUT_ANNEE[a.statut].ton}>{STATUT_ANNEE[a.statut].libelle}</Badge> },
            {
              cle: 'act',
              libelle: '',
              align: 'droite',
              rendu: (a) =>
                a.statut === 'ouverte' ? (
                  <Bouton variante="fantome" icone={Lock} onClick={() => ouvrirCloture(a)}>
                    Clôturer
                  </Bouton>
                ) : a.statut === 'preparation' ? (
                  MODE_DEMO && (
                  <Bouton
                    variante="fantome"
                    desactive={annees.some((x) => x.statut === 'ouverte')}
                    titre="Une autre année est déjà ouverte"
                    onClick={() => {
                      actionsScolarite.activerAnnee(a.id);
                      notifier(`Année ${a.libelle} ouverte.`);
                    }}
                  >
                    Ouvrir
                  </Bouton>
                  )
                ) : null,
            },
          ]}
        />
      </Card>
      {cloture && (
        <Confirmation
          titre={`Clôturer l’année ${cloture.libelle}`}
          message="Cette action est irréversible."
          consequences={['Plus aucune note, absence ni inscription ne pourra être saisie sur cette année.', 'Les bulletins non publiés resteront en brouillon.', 'Les dossiers sont archivés.']}
          libelleAction="Clôturer définitivement"
          danger
          fermer={fermerCloture}
          confirmer={() => {
            if (!MODE_DEMO) return void reussir(() => parametresHttp.cloturerAnnee(cloture.id), `Année ${cloture.libelle} clôturée.`);
            actionsScolarite.cloturerAnnee(cloture.id);
            notifier(`Année ${cloture.libelle} clôturée.`);
          }}
        />
      )}
    </>
  );
}

function periodesParDefaut(debutAnnee: number, decoupage: 'trimestres' | 'semestres'): Periode[] {
  const a = debutAnnee;
  const b = a + 1;
  return decoupage === 'trimestres'
    ? [
        { libelle: '1er trimestre', debut: `${a}-09-13`, fin: `${a}-12-18` },
        { libelle: '2e trimestre', debut: `${b}-01-04`, fin: `${b}-03-26` },
        { libelle: '3e trimestre', debut: `${b}-04-12`, fin: `${b}-07-02` },
      ]
    : [
        { libelle: '1er semestre', debut: `${a}-09-13`, fin: `${b}-01-29` },
        { libelle: '2e semestre', debut: `${b}-02-01`, fin: `${b}-07-02` },
      ];
}

// 34. Assistant en 3 étapes
export function OuvrirAnneePage() {
  const naviguer = useNavigate();
  const { annees } = useStore(scolarite);
  const { parametres } = useStore(identite);
  const [etape, setEtape] = useState(0);
  const [debut, setDebut] = useState('2027-09-13');
  const [fin, setFin] = useState('2028-07-02');
  const [decoupage, setDecoupage] = useState(parametres.decoupage);
  const [periodes, setPeriodes] = useState<Periode[]>(periodesParDefaut(2027, parametres.decoupage));
  const libelle = `${debut.slice(0, 4)}-${fin.slice(0, 4)}`;
  const ouverte = annees.find((a) => a.statut === 'ouverte');
  const doublon = annees.some((a) => a.libelle === libelle);
  const datesOk = debut < fin && !doublon && (MODE_DEMO || !ouverte);

  return (
    <>
      <PageHeader titre="Ouvrir une année scolaire" retour="/parametres/annees" />
      <Card>
        <Etapes etapes={['Dates', 'Découpage', 'Récapitulatif']} courante={etape} />
        {ouverte &&
          (MODE_DEMO ? (
            <p className="callout callout-attention">L’année {ouverte.libelle} est encore ouverte : la nouvelle année sera créée « En préparation » et ouverte après la clôture.</p>
          ) : (
            <p className="callout callout-attention">L’année {ouverte.libelle} est encore ouverte : clôturez-la (après sa date de fin) avant d’ouvrir la suivante.</p>
          ))}
        {etape === 0 && (
          <Formulaire>
            <Champ libelle="Date de rentrée">
              <Texte type="date" valeur={debut} onChange={setDebut} />
            </Champ>
            <Champ libelle="Date de fin" erreur={doublon ? `L’année ${libelle} existe déjà.` : debut >= fin ? 'La fin doit suivre la rentrée.' : undefined}>
              <Texte type="date" valeur={fin} onChange={setFin} />
            </Champ>
          </Formulaire>
        )}
        {etape === 1 && (
          <>
            <div className="radio-list radio-row">
              {(['trimestres', 'semestres'] as const).map((d) => (
                <label key={d} className={`radio-card ${decoupage === d ? 'on' : ''}`}>
                  <input
                    type="radio"
                    checked={decoupage === d}
                    onChange={() => {
                      setDecoupage(d);
                      setPeriodes(periodesParDefaut(Number(debut.slice(0, 4)), d));
                    }}
                  />
                  <strong>{d === 'trimestres' ? '3 trimestres' : '2 semestres'}</strong>
                </label>
              ))}
            </div>
            <table className="mt">
              <thead>
                <tr>
                  <th>Période</th>
                  <th>Début</th>
                  <th>Fin</th>
                </tr>
              </thead>
              <tbody>
                {periodes.map((p, i) => (
                  <tr key={p.libelle}>
                    <td>
                      <strong>{p.libelle}</strong>
                    </td>
                    {(['debut', 'fin'] as const).map((k) => (
                      <td key={k}>
                        <input className="input" type="date" value={p[k]} onChange={(e) => setPeriodes(periodes.map((x, j) => (j === i ? { ...x, [k]: e.target.value } : x)))} />
                      </td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </>
        )}
        {etape === 2 && (
          <Infos
            lignes={[
              ['Année', libelle],
              ['Rentrée', dateCourte(debut)],
              ['Fin', dateCourte(fin)],
              ['Découpage', periodes.map((p) => `${p.libelle} (${dateCourte(p.debut)} → ${dateCourte(p.fin)})`).join(' · ')],
              ['Statut à la création', ouverte ? 'En préparation' : 'Ouverte'],
            ]}
          />
        )}
        <div className="wizard-actions">
          {etape > 0 && <Bouton onClick={() => setEtape(etape - 1)}>Précédent</Bouton>}
          {etape < 2 ? (
            <Bouton variante="primaire" desactive={!datesOk} onClick={() => setEtape(etape + 1)}>
              Suivant
            </Bouton>
          ) : (
            <Bouton
              variante="primaire"
              onClick={() => {
                if (!MODE_DEMO) return void reussir(() => parametresHttp.ouvrirAnnee(debut, fin, periodes), `Année ${libelle} ouverte.`).then((ok) => ok && naviguer('/parametres/annees'));
                actionsScolarite.ouvrirAnnee({ libelle, debut, fin, periodes });
                if (!ouverte) actionsScolarite.activerAnnee(scolarite.lire().annees.at(-1)!.id);
                notifier(`Année ${libelle} créée.`);
                naviguer('/parametres/annees');
              }}
            >
              Ouvrir l’année
            </Bouton>
          )}
        </div>
      </Card>
    </>
  );
}

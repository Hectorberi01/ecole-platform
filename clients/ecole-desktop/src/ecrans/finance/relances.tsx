import { useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { FileWarning, History, Mail, MessageSquare, Phone, PhoneCall, Printer, SearchX } from 'lucide-react';
import { Dialogue, PanneauLateral, useOuverture } from '../../components/dialogue';
import { EnteteEcole, Feuille } from '../../components/document';
import { Case, Champ, Choix, Formulaire, Texte, Zone } from '../../components/formulaire';
import { Onglets } from '../../components/navigation';
import { TableauDonnees } from '../../components/tableau';
import { Badge, Bouton, Card, Chargement, Erreur, Grille, PageHeader, StatTile, Vide, type Ton } from '../../components/ui';
import { AUJOURDHUI, dateCourte, enLettres, entier, fcfa } from '../../domain/format';
import { useDonnees } from '../../domain/useDonnees';
import { MODE_DEMO } from '../../api/client';
import { reussir } from '../../api/http/executer';
import { relancesHttp } from '../../api/http/synchro/relances';
import { echeancier, finance } from '../../demo/finance';
import {
  joursEntre,
  LIBELLE_ACTION,
  LIBELLE_PALIER,
  LIBELLE_RESULTAT,
  relancesDemo,
  type ActionRelance,
  type DossierRelance,
  type Palier,
  type ResultatAppel,
} from '../../demo/relances';
import { classeDe, nomComplet, scolarite, type Eleve } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { CelluleEleve } from '../scolarite/commun';

const source = MODE_DEMO ? relancesDemo : relancesHttp;

const TON_PALIER: Record<Palier, Ton> = { rappel: 'info', relance: 'attention', appel: 'serieux', 'mise-en-demeure': 'critique' };

type Vue = 'a-traiter' | 'promesses' | 'tous';

/** À traiter : un appel à passer, ou une mise en demeure pas encore remise. Une promesse en cours met le dossier en attente. */
const aTraiter = (d: DossierRelance) => !d.promesseJusquau && (d.palier === 'appel' || (d.palier === 'mise-en-demeure' && !d.courrierRemis));

const heure = (iso: string) => new Date(iso).toLocaleTimeString('fr-FR', { hour: '2-digit', minute: '2-digit' });

export function RelancesPage() {
  const sco = useStore(scolarite);
  const fin = useStore(finance);
  const naviguer = useNavigate();
  const [vue, setVue] = useState<Vue>('a-traiter');
  const [version, setVersion] = useState(0);
  const { donnees, erreur, horsLigne, recharger } = useDonnees(() => source.lister(), [version, fin.recus.length]);
  const [appel, ouvrirAppel, fermerAppel] = useOuverture<DossierRelance>();
  const [historique, ouvrirHistorique, fermerHistorique] = useOuverture<DossierRelance>();
  const actualiser = () => setVersion((v) => v + 1);

  if (erreur) return <Erreur message={erreur} horsLigne={horsLigne} reessayer={recharger} />;
  if (!donnees) return <Chargement />;

  const eleve = (d: DossierRelance) => sco.eleves.find((e) => e.id === d.eleveId);
  const lignes = vue === 'a-traiter' ? donnees.filter(aTraiter) : vue === 'promesses' ? donnees.filter((d) => d.promesseJusquau) : donnees;
  const total = donnees.reduce((s, d) => s + d.reste, 0);

  const sms = (d: DossierRelance) => void reussir(() => source.envoyerSms(d.id), 'SMS de relance envoyé aux parents.').then((ok) => ok && actualiser());

  return (
    <>
      <PageHeader titre="Relances d’impayés" sousTitre="Les SMS partent seuls aux jours 0 et 7 ; les appels (jour 15) et les mises en demeure (jour 30) attendent votre action." />
      <Grille colonnes={4}>
        <StatTile libelle="Montant en retard" valeur={entier(total)} unite="FCFA" detail={`${donnees.length} dossier${donnees.length > 1 ? 's' : ''} ouvert${donnees.length > 1 ? 's' : ''}`} />
        <StatTile libelle="Appels à passer" icone={PhoneCall} valeur={entier(donnees.filter((d) => aTraiter(d) && d.palier === 'appel').length)} />
        <StatTile libelle="Mises en demeure à remettre" icone={FileWarning} valeur={entier(donnees.filter((d) => aTraiter(d) && d.palier === 'mise-en-demeure').length)} />
        <StatTile libelle="Promesses de paiement" valeur={entier(donnees.filter((d) => d.promesseJusquau).length)} detail="paliers suspendus jusqu’à la date promise" />
      </Grille>
      <Card className="mt">
        <Onglets
          actif={vue}
          onChange={setVue}
          onglets={[
            { valeur: 'a-traiter', libelle: 'À traiter', compteur: donnees.filter(aTraiter).length },
            { valeur: 'promesses', libelle: 'Promesses', compteur: donnees.filter((d) => d.promesseJusquau).length },
            { valeur: 'tous', libelle: 'Tous les dossiers', compteur: donnees.length },
          ]}
        />
        <TableauDonnees
          lignes={lignes}
          cle={(d) => d.id}
          recherche={(d) => {
            const e = eleve(d);
            return e ? `${nomComplet(e)} ${e.matricule} ${e.tuteurs.map((t) => `${t.nom} ${t.telephone}`).join(' ')}` : '';
          }}
          placeholder="Élève, parent ou téléphone…"
          vide={vue === 'a-traiter' ? 'Rien à traiter aujourd’hui : les SMS automatiques suivent leur cours.' : 'Aucun dossier.'}
          colonnes={[
            {
              cle: 'eleve',
              libelle: 'Élève',
              rendu: (d) => {
                const e = eleve(d);
                return (
                  <CelluleEleve eleve={e}>
                    <span>
                      <strong>{e ? nomComplet(e) : '—'}</strong>
                      <span className="muted small block">{classeDe(sco, e?.classeId ?? null)?.nom ?? ''}</span>
                    </span>
                  </CelluleEleve>
                );
              },
            },
            {
              cle: 'parent',
              libelle: 'Parent',
              rendu: (d) => {
                const t = eleve(d)?.tuteurs[0];
                return t ? (
                  <span>
                    {t.nom}
                    <a className="small block" href={`tel:${t.telephone.replace(/\s/g, '')}`}>
                      {t.telephone}
                    </a>
                  </span>
                ) : (
                  '—'
                );
              },
            },
            {
              cle: 'reste',
              libelle: 'En retard',
              align: 'droite',
              rendu: (d) => (
                <span>
                  <strong>{fcfa(d.reste)}</strong>
                  <span className="muted small block">depuis {joursEntre(d.enRetardDepuis, AUJOURDHUI)} j</span>
                </span>
              ),
            },
            {
              cle: 'palier',
              libelle: 'Palier',
              rendu: (d) => (
                <span>
                  <Badge ton={d.promesseJusquau ? 'bon' : TON_PALIER[d.palier]}>{d.promesseJusquau ? `Promesse au ${dateCourte(d.promesseJusquau)}` : LIBELLE_PALIER[d.palier]}</Badge>
                  {d.palier === 'mise-en-demeure' && d.courrierRemis && <span className="muted small block">courrier remis</span>}
                </span>
              ),
            },
            {
              cle: 'derniere',
              libelle: 'Dernière action',
              rendu: (d) =>
                d.derniere ? (
                  <span className="small">
                    {LIBELLE_ACTION[d.derniere.type]}
                    {d.derniere.resultat && ` · ${LIBELLE_RESULTAT[d.derniere.resultat]}`}
                    <span className="muted block">le {dateCourte(d.derniere.le)}</span>
                  </span>
                ) : (
                  '—'
                ),
            },
            {
              cle: 'actions',
              libelle: '',
              align: 'droite',
              rendu: (d) => (
                <span className="actions-ligne">
                  {d.palier === 'mise-en-demeure' && (
                    <Bouton variante={d.courrierRemis ? 'fantome' : 'primaire'} icone={Mail} onClick={() => naviguer(`/relances/${d.id}/mise-en-demeure`)}>
                      Mise en demeure
                    </Bouton>
                  )}
                  {d.palier === 'mise-en-demeure' ? (
                    <Bouton variante="fantome" icone={Phone} titre="Noter un appel" onClick={() => ouvrirAppel(d)}>
                      {''}
                    </Bouton>
                  ) : (
                    <Bouton variante={d.palier === 'appel' && !d.promesseJusquau ? 'primaire' : 'secondaire'} icone={Phone} onClick={() => ouvrirAppel(d)}>
                      Noter l’appel
                    </Bouton>
                  )}
                  <Bouton variante="fantome" icone={MessageSquare} titre="Envoyer un SMS de relance maintenant" onClick={() => sms(d)}>
                    {''}
                  </Bouton>
                  <Bouton variante="fantome" icone={History} titre="Historique des relances" onClick={() => ouvrirHistorique(d)}>
                    {''}
                  </Bouton>
                </span>
              ),
            },
          ]}
        />
      </Card>
      {appel && <NoterAppel dossier={appel} eleve={eleve(appel)} fermer={fermerAppel} apres={actualiser} />}
      {historique && <Historique dossier={historique} eleve={eleve(historique)} fermer={fermerHistorique} />}
    </>
  );
}

const lendemain = () => new Date(Date.parse(AUJOURDHUI) + 86_400_000).toISOString().slice(0, 10);

function NoterAppel({ dossier, eleve, fermer, apres }: { dossier: DossierRelance; eleve: Eleve | undefined; fermer: () => void; apres: () => void }) {
  const [resultat, setResultat] = useState<ResultatAppel>('joint');
  const [note, setNote] = useState('');
  const [promet, setPromet] = useState(false);
  const [promesse, setPromesse] = useState(lendemain());
  const tuteur = eleve?.tuteurs[0];
  const promesseOk = !promet || (promesse > AUJOURDHUI && joursEntre(AUJOURDHUI, promesse) <= 60);
  const enregistrer = () =>
    void reussir(() => source.noterAppel(dossier.id, resultat, note, resultat === 'joint' && promet ? promesse : undefined), 'Appel noté.').then((ok) => {
      if (!ok) return;
      fermer();
      apres();
    });
  return (
    <Dialogue
      titre={`Appel à la famille de ${eleve ? nomComplet(eleve) : 'l’élève'}`}
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton variante="primaire" desactive={!promesseOk || note.length > 500} onClick={enregistrer}>
            Enregistrer
          </Bouton>
        </>
      }
    >
      <p className="callout">
        {tuteur ? (
          <>
            {tuteur.lien} : <strong>{tuteur.nom}</strong> · <a href={`tel:${tuteur.telephone.replace(/\s/g, '')}`}>{tuteur.telephone}</a>
          </>
        ) : (
          'Aucun tuteur enregistré.'
        )}{' '}
        · En retard : <strong>{fcfa(dossier.reste)}</strong>
      </p>
      <Formulaire colonnes={1}>
        <Champ libelle="Résultat de l’appel">
          <Choix valeur={resultat} onChange={setResultat} options={(Object.keys(LIBELLE_RESULTAT) as ResultatAppel[]).map((r) => ({ valeur: r, libelle: LIBELLE_RESULTAT[r] }))} />
        </Champ>
        {resultat === 'joint' && (
          <Case coche={promet} onChange={setPromet}>
            Le parent promet de payer à une date précise
          </Case>
        )}
        {resultat === 'joint' && promet && (
          <Champ libelle="Date promise" aide="Les relances s’arrêtent jusqu’à cette date (60 jours au plus)." erreur={promesseOk ? undefined : 'Choisissez une date dans les 60 prochains jours.'}>
            <Texte type="date" valeur={promesse} onChange={setPromesse} />
          </Champ>
        )}
        <Champ libelle="Note" aide="Ce que le parent a dit, à qui vous avez parlé…" erreur={note.length > 500 ? '500 caractères au plus.' : undefined}>
          <Zone valeur={note} onChange={setNote} />
        </Champ>
      </Formulaire>
    </Dialogue>
  );
}

function Historique({ dossier, eleve, fermer }: { dossier: DossierRelance; eleve: Eleve | undefined; fermer: () => void }) {
  const { donnees, erreur, horsLigne, recharger } = useDonnees(() => source.historique(dossier.eleveId), [dossier.eleveId]);
  return (
    <PanneauLateral titre={`Relances — ${eleve ? nomComplet(eleve) : 'élève'}`} fermer={fermer}>
      {erreur ? (
        <Erreur message={erreur} horsLigne={horsLigne} reessayer={recharger} />
      ) : !donnees ? (
        <Chargement />
      ) : donnees.length === 0 ? (
        <p className="empty">Aucune relance pour cet élève.</p>
      ) : (
        <ol className="frise-relances">
          {donnees.map((a: ActionRelance, i) => (
            <li key={i} className={a.dossierClos ? 'clos' : undefined}>
              <span className="frise-date">
                {dateCourte(a.le)} · {heure(a.le)}
              </span>
              <strong>{LIBELLE_ACTION[a.type]}</strong>
              {a.resultat && <span> · {LIBELLE_RESULTAT[a.resultat]}</span>}
              <span className="muted small block">Palier : {LIBELLE_PALIER[a.palier]}{a.dossierClos ? ' · impayé réglé depuis' : ''}</span>
              {a.promesse && <span className="small block">Promesse de paiement au {dateCourte(a.promesse)}</span>}
              {a.note && <q className="small block">{a.note}</q>}
            </li>
          ))}
        </ol>
      )}
    </PanneauLateral>
  );
}

/** Lettre de mise en demeure, imprimée puis remise à la famille. */
export function MiseEnDemeurePage() {
  const { id } = useParams();
  const naviguer = useNavigate();
  const sco = useStore(scolarite);
  const fin = useStore(finance);
  const { donnees, erreur, horsLigne, recharger } = useDonnees(() => source.lister(), []);
  if (erreur) return <Erreur message={erreur} horsLigne={horsLigne} reessayer={recharger} />;
  if (!donnees) return <Chargement />;
  const dossier = donnees.find((d) => d.id === id);
  const eleve = sco.eleves.find((e) => e.id === dossier?.eleveId);
  if (!dossier || !eleve) return <Vide icone={SearchX} titre="Dossier introuvable" texte="L’impayé a peut-être été réglé entre-temps." />;
  const tuteur = eleve.tuteurs[0];
  const retards = echeancier(eleve.id, fin).filter((t) => t.statut === 'en-retard');
  const limite = new Date(Date.parse(AUJOURDHUI) + 8 * 86_400_000).toISOString().slice(0, 10);
  const remise = () => void reussir(() => source.noterCourrier(dossier.id), 'Mise en demeure notée comme remise.').then((ok) => ok && naviguer('/relances'));
  return (
    <>
      <PageHeader
        titre="Mise en demeure"
        sousTitre={`${nomComplet(eleve)} · ${fcfa(dossier.reste)} en retard`}
        retour="/relances"
        actions={
          <>
            <Bouton icone={Printer} onClick={() => window.print()}>
              Imprimer
            </Bouton>
            <Bouton variante="primaire" icone={Mail} desactive={dossier.courrierRemis} onClick={remise}>
              {dossier.courrierRemis ? 'Déjà remise' : 'Noter comme remise'}
            </Bouton>
          </>
        }
      />
      <Feuille format="a4">
        <EnteteEcole ecole="Complexe scolaire Les Lauriers — Abomey-Calavi" sousTitre="Service de la comptabilité" />
        <p className="lettre-date">Abomey-Calavi, le {dateCourte(AUJOURDHUI)}</p>
        <p className="lettre-destinataire">
          À l’attention de {tuteur ? `${tuteur.nom} (${tuteur.lien.toLowerCase()})` : 'la famille'}
          <br />
          Parent de {nomComplet(eleve)}, {classeDe(sco, eleve.classeId)?.nom ?? ''} — matricule {eleve.matricule}
        </p>
        <p>
          <strong>Objet : mise en demeure de payer les frais de scolarité</strong>
        </p>
        <p>Madame, Monsieur,</p>
        <p>
          Malgré nos SMS et nos appels, les frais de scolarité de votre enfant restent impayés depuis le {dateCourte(dossier.enRetardDepuis)}. À ce jour, vous
          restez devoir la somme de <strong>{fcfa(dossier.reste)}</strong> ({enLettres(dossier.reste)} francs CFA), détaillée ci-dessous.
        </p>
        <table>
          <thead>
            <tr>
              <th>Échéance</th>
              <th>Date limite</th>
              <th className="num">Reste dû</th>
            </tr>
          </thead>
          <tbody>
            {retards.map((t) => (
              <tr key={t.libelle}>
                <td>{t.libelle}</td>
                <td>{dateCourte(t.echeance)}</td>
                <td className="num">{fcfa(t.montant - t.paye)}</td>
              </tr>
            ))}
          </tbody>
        </table>
        <p>
          Nous vous mettons en demeure de régler cette somme au plus tard le <strong>{dateCourte(limite)}</strong>, à la caisse de l’école ou par Mobile Money. Si
          vous rencontrez une difficulté, prenez contact avec la comptabilité avant cette date : un échéancier peut être étudié.
        </p>
        <p>Veuillez agréer, Madame, Monsieur, nos salutations distinguées.</p>
        <p className="lettre-signature">La Direction</p>
      </Feuille>
    </>
  );
}

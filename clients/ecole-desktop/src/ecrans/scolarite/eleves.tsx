import { useEffect, useMemo, useState, type ReactNode } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { ArrowRightLeft, Download, FileSpreadsheet, ImageUp, Paperclip, Pencil, Phone, SearchX, Trash2, Undo2, Unlink, Upload, UserCheck, UserPlus, Users } from 'lucide-react';
import { Confirmation, Dialogue, useOuverture } from '../../components/dialogue';
import { blobDepuisDataUrl, lireFichier, telecharger, telechargerCsv } from '../../components/export';
import { BoutonFichier, Case, Champ, Choix, Depot, Formulaire, Texte } from '../../components/formulaire';
import { Etapes, Onglets } from '../../components/navigation';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Infos, PageHeader, Tableau, Vide } from '../../components/ui';
import { dateCourte } from '../../domain/format';
import {
  actionsScolarite,
  classeDe,
  elevesConnusPlateforme,
  elevesSimilaires,
  erreurEtatCivil,
  telephoneBeninValide,
  type EleveConnu,
  FICHIERS_PIECES,
  MAX_PIECES,
  nomComplet,
  scolarite,
  tuteurParTelephone,
  type Eleve,
  type Tuteur,
} from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { PhotoEleve, STATUT_INSCRIPTION, TYPE_INSCRIPTION } from './commun';
import { ONGLETS_FICHE_SUPPLEMENTAIRES } from './ficheOnglets';
import { MODE_DEMO } from '../../api/client';
import { executer, reussir } from '../../api/http/executer';
import { usePhotoServeur } from '../../api/http/photos';
import { chargerFiche, scolariteHttp } from '../../api/http/synchro/scolarite';

// 39. Recherche d'élèves
export function ElevesPage() {
  const etat = useStore(scolarite);
  const naviguer = useNavigate();
  const statutDe = (e: Eleve) => {
    const ins = etat.inscriptions.filter((i) => i.eleveId === e.id).at(-1);
    return ins ? STATUT_INSCRIPTION[ins.statut] : { ton: 'neutre' as const, libelle: 'Non inscrit' };
  };
  return (
    <>
      <PageHeader
        titre="Élèves"
        sousTitre={`${etat.eleves.filter((e) => e.classeId).length} élèves inscrits en 2026-2027`}
        actions={
          <>
            <Bouton icone={Upload} onClick={() => naviguer('/eleves/import')}>
              Importer depuis Excel
            </Bouton>
            <Bouton variante="primaire" icone={UserPlus} onClick={() => naviguer('/eleves/nouveau')}>
              Créer un élève
            </Bouton>
          </>
        }
      />
      <Card>
        <TableauDonnees
          lignes={etat.eleves}
          cle={(e) => e.id}
          recherche={(e) => `${e.nom} ${e.prenoms} ${e.matricule} ${e.identifiant}`}
          placeholder="Nom, prénoms, matricule ou identifiant EL-…"
          filtres={[
            { libelle: 'Classe', options: etat.classes.map((c) => ({ valeur: c.id, libelle: c.nom })), garde: (e, v) => e.classeId === v },
            { libelle: 'Année', options: [{ valeur: '2026-2027', libelle: '2026-2027' }, { valeur: '2025-2026', libelle: '2025-2026' }], garde: (e, v) => etat.inscriptions.some((i) => i.eleveId === e.id && i.annee === v) },
          ]}
          parPage={12}
          onLigne={(e) => naviguer(`/eleves/${e.id}`)}
          colonnes={[
            { cle: 'photo', libelle: '', rendu: (e) => <PhotoEleve eleve={e} petite /> },
            { cle: 'nom', libelle: 'Nom', rendu: (e) => <strong>{e.nom}</strong> },
            { cle: 'prenoms', libelle: 'Prénoms', rendu: (e) => e.prenoms },
            { cle: 'mat', libelle: 'Matricule', rendu: (e) => <code>{e.matricule}</code> },
            { cle: 'classe', libelle: 'Classe', rendu: (e) => classeDe(etat, e.classeId)?.nom ?? '—' },
            { cle: 'statut', libelle: 'Inscription', rendu: (e) => <Badge ton={statutDe(e).ton}>{statutDe(e).libelle}</Badge> },
          ]}
        />
      </Card>
    </>
  );
}

type OngletFiche = 'etat-civil' | 'tuteurs' | 'pieces' | 'inscriptions' | 'parcours' | string;

// 40. Fiche élève (+ 56 bandeau d'arrivée par transfert)
export function FicheElevePage() {
  const { id } = useParams();
  const etat = useStore(scolarite);
  // Mode http : les tuteurs viennent de la fiche complète.
  useEffect(() => {
    if (!MODE_DEMO && id) void executer(() => chargerFiche(id));
  }, [id]);
  const naviguer = useNavigate();
  const [onglet, setOnglet] = useState<OngletFiche>('etat-civil');
  const [tuteur, ouvrirTuteur, fermerTuteur] = useOuverture();
  const [piece, ouvrirPiece, fermerPiece] = useOuverture<string>();
  const eleve = etat.eleves.find((e) => e.id === id);
  if (!eleve) return <Vide icone={SearchX} titre="Élève introuvable" />;
  const classe = classeDe(etat, eleve.classeId);
  const inscriptions = etat.inscriptions.filter((i) => i.eleveId === eleve.id);
  const fratrie = etat.eleves.filter((x) => x.id !== eleve.id && x.tuteurs.some((t) => eleve.tuteurs.some((u) => u.telephone === t.telephone)));
  const supplementaires = ONGLETS_FICHE_SUPPLEMENTAIRES;

  const contenu: Record<string, ReactNode> = {
    'etat-civil': (
      <div className="fiche-civil">
        <PhotoEleve eleve={eleve} />
        <Infos
          lignes={[
            ['Nom', eleve.nom],
            ['Prénoms', eleve.prenoms],
            ['Né(e) le', `${dateCourte(eleve.naissance)} à ${eleve.lieu}`],
            ['Sexe', eleve.sexe === 'F' ? 'Féminin' : 'Masculin'],
            ['Matricule', <code>{eleve.matricule}</code>],
            ['Identifiant plateforme', <code>{eleve.identifiant}</code>],
            ['Classe', classe?.nom ?? 'Non affecté'],
            ...(eleve.modifications?.length ? ([['Dernière modification', `${eleve.modifications[0].quoi} le ${dateCourte(eleve.modifications[0].date)}`]] as Array<[string, string]>) : []),
          ]}
        />
      </div>
    ),
    tuteurs: (
      <>
        <div className="section-head">
          <h3>Tuteurs</h3>
          <Bouton variante="fantome" icone={UserPlus} onClick={() => ouvrirTuteur(true)}>
            Rattacher un tuteur
          </Bouton>
        </div>
        <Tableau
          lignes={eleve.tuteurs}
          vide="Aucun tuteur rattaché."
          colonnes={[
            { cle: 'nom', libelle: 'Nom', rendu: (t) => <strong>{t.nom}</strong> },
            { cle: 'lien', libelle: 'Lien', rendu: (t) => t.lien },
            { cle: 'tel', libelle: 'Téléphone', rendu: (t) => t.telephone },
            { cle: 'urg', libelle: 'Contact', rendu: (t) => (t.urgence ? <Badge ton="info">Contact principal</Badge> : '') },
          ]}
        />
        {fratrie.length > 0 && (
          <>
            <h3 className="mt">Fratrie détectée</h3>
            <ul className="list">
              {fratrie.map((f) => (
                <li key={f.id}>
                  <Link to={`/eleves/${f.id}`}>{nomComplet(f)}</Link>
                  <span className="muted">{classeDe(etat, f.classeId)?.nom}</span>
                </li>
              ))}
            </ul>
          </>
        )}
      </>
    ),
    pieces: (
      <ul className="list">
        {eleve.pieces.map((p) => (
          <li key={p}>
            <span className="cell-person">
              <Paperclip size={16} aria-hidden /> {p}
            </span>
            <Bouton variante="fantome" onClick={() => ouvrirPiece(p)}>
              Ouvrir
            </Bouton>
          </li>
        ))}
        <li>
          <span className="muted">
            {eleve.pieces.length >= MAX_PIECES ? `Limite de ${MAX_PIECES} pièces atteinte` : `Ajouter une pièce (PDF, JPG, PNG · 5 Mo au plus)`}
          </span>
          {eleve.pieces.length < MAX_PIECES && (
            <BoutonFichier
              icone={Upload}
              accepte=".pdf,.jpg,.jpeg,.png"
              onFichier={async (f) => {
                if (f.size > 5 * 1024 * 1024) return notifier('Fichier trop lourd : 5 Mo au plus.', 'critique');
                if (!/\.(pdf|jpe?g|png)$/i.test(f.name)) return notifier('Format accepté : PDF, JPG ou PNG.', 'critique');
                actionsScolarite.ajouterPiece(eleve.id, f.name, await lireFichier(f));
                notifier(`« ${f.name} » ajouté au dossier.`);
              }}
            >
              Téléverser
            </BoutonFichier>
          )}
        </li>
      </ul>
    ),
    inscriptions: (
      <Tableau
        lignes={inscriptions}
        colonnes={[
          { cle: 'annee', libelle: 'Année', rendu: (i) => i.annee },
          { cle: 'classe', libelle: 'Classe', rendu: (i) => classeDe(etat, i.classeId)?.nom },
          { cle: 'type', libelle: 'Type', rendu: (i) => TYPE_INSCRIPTION[i.type] },
          { cle: 'date', libelle: 'Date', rendu: (i) => dateCourte(i.date) },
          { cle: 'statut', libelle: 'Statut', rendu: (i) => <Badge ton={STATUT_INSCRIPTION[i.statut].ton}>{STATUT_INSCRIPTION[i.statut].libelle}</Badge> },
        ]}
      />
    ),
    parcours: (
      <Tableau
        lignes={[...eleve.parcours, ...(classe ? [{ annee: '2026-2027', ecole: 'CS Les Lauriers Calavi', classe: classe.nom }] : [])]}
        vide="Aucune école précédente."
        colonnes={[
          { cle: 'a', libelle: 'Année', rendu: (p) => p.annee },
          { cle: 'e', libelle: 'École', rendu: (p) => p.ecole },
          { cle: 'c', libelle: 'Classe', rendu: (p) => p.classe },
        ]}
      />
    ),
  };
  for (const s of supplementaires) contenu[s.valeur] = <s.composant eleve={eleve} />;

  return (
    <>
      <PageHeader
        titre={nomComplet(eleve)}
        sousTitre={`${classe?.nom ?? 'Non affecté'} · ${eleve.matricule}`}
        retour="/eleves"
        actions={
          <>
            <Bouton icone={Pencil} onClick={() => naviguer(`/eleves/${eleve.id}/modifier`)}>
              Modifier le dossier
            </Bouton>
            <Bouton icone={ArrowRightLeft} onClick={() => naviguer(`/transferts/nouveau?eleve=${eleve.id}`)}>
              Demander un transfert
            </Bouton>
          </>
        }
      />
      {eleve.arriveParTransfert && (
        <p className="callout callout-info">
          Arrivé(e) par transfert depuis <strong>{eleve.arriveParTransfert}</strong> — bulletins et parcours reçus. Les paiements, impayés et sanctions de l’école d’origine ne sont pas transférés.
        </p>
      )}
      <Card>
        <Onglets
          actif={onglet}
          onChange={setOnglet}
          onglets={[
            { valeur: 'etat-civil', libelle: 'État civil' },
            { valeur: 'tuteurs', libelle: 'Tuteurs', compteur: eleve.tuteurs.length },
            { valeur: 'pieces', libelle: 'Pièces jointes', compteur: eleve.pieces.length },
            { valeur: 'inscriptions', libelle: 'Inscriptions' },
            { valeur: 'parcours', libelle: 'Parcours' },
            ...supplementaires.map((s) => ({ valeur: s.valeur, libelle: s.libelle })),
          ]}
        />
        <div className="tab-body">{contenu[onglet]}</div>
      </Card>
      {tuteur && <RattacherTuteur eleve={eleve} fermer={fermerTuteur} />}
      {piece && <ApercuPiece eleve={eleve} nom={piece} fermer={fermerPiece} />}
    </>
  );
}

// 41. Créer un élève, avec détection des doublons (165 : élève déjà connu de la plateforme)
export function CreerElevePage() {
  const naviguer = useNavigate();
  const [f, setF] = useState({ nom: '', prenoms: '', naissance: '', lieu: '', sexe: 'F' as 'F' | 'M', identifiant: '', tuteur: '', lien: 'Père' as Tuteur['lien'], telephone: '+229 01 ' });
  const [repris, setRepris] = useState<EleveConnu | null>(null);
  const [photo, setPhoto] = useState<string | undefined>();
  const maj = (k: keyof typeof f) => (v: string) => setF({ ...f, [k]: v });
  const similaires = useMemo(() => elevesSimilaires(f.nom, f.prenoms, f.naissance), [f.nom, f.prenoms, f.naissance]);
  const connus = useMemo(() => (repris ? [] : elevesConnusPlateforme(f.nom, f.prenoms, f.naissance, f.identifiant)), [f.nom, f.prenoms, f.naissance, f.identifiant, repris]);
  const etat = useStore(scolarite);
  const valide = !erreurEtatCivil(f);
  const reprendre = (x: EleveConnu) => {
    setRepris(x);
    setF({ ...f, nom: x.nom, prenoms: x.prenoms, naissance: x.naissance, lieu: x.lieu, sexe: x.sexe, identifiant: x.identifiant });
  };
  return (
    <>
      <PageHeader titre="Créer un élève" retour="/eleves" />
      {similaires.length > 0 && !repris && (
        <div className="callout callout-attention">
          <strong>{similaires.length} élève(s) similaire(s) existe(nt) déjà.</strong> Vérifiez avant de créer un doublon :
          <ul>
            {similaires.slice(0, 4).map((e) => (
              <li key={e.id}>
                <Link to={`/eleves/${e.id}`}>{nomComplet(e)}</Link> — né(e) le {dateCourte(e.naissance)}, {classeDe(etat, e.classeId)?.nom ?? 'sans classe'}
              </li>
            ))}
          </ul>
        </div>
      )}
      {connus.length > 0 && (
        <div className="callout callout-info">
          <strong>Élève déjà connu de la plateforme.</strong> Reprenez son identité pour garder son identifiant et son parcours, plutôt que d’en créer un nouveau.
          <ul className="list mt">
            {connus.map((x) => (
              <li key={x.identifiant}>
                <span>
                  <strong>
                    {x.prenoms} {x.nom}
                  </strong>{' '}
                  <span className="muted small">
                    · né(e) le {dateCourte(x.naissance)} à {x.lieu} · {x.classe}, {x.ecole} ({x.annee}) · <code>{x.identifiant}</code>
                  </span>
                </span>
                <Bouton variante="primaire" icone={UserCheck} onClick={() => reprendre(x)}>
                  Reprendre son identité
                </Bouton>
              </li>
            ))}
          </ul>
        </div>
      )}
      {repris && (
        <div className="callout callout-bon">
          Identité reprise : <code>{repris.identifiant}</code>, parcours à {repris.ecole} ({repris.classe}, {repris.annee}) importé. Les notes, paiements et sanctions de l’autre école ne sont pas repris.{' '}
          <Bouton variante="fantome" icone={Undo2} onClick={() => setRepris(null)}>
            Annuler la reprise
          </Bouton>
        </div>
      )}
      <div className="grid grid-main">
        <Card titre="État civil">
          {repris ? (
            <Infos
              lignes={[
                ['Nom', repris.nom],
                ['Prénoms', repris.prenoms],
                ['Né(e) le', `${dateCourte(repris.naissance)} à ${repris.lieu}`],
                ['Sexe', repris.sexe === 'F' ? 'Féminin' : 'Masculin'],
                ['Identifiant plateforme', <code key="i">{repris.identifiant}</code>],
              ]}
            />
          ) : (
            <Formulaire>
              <Champ libelle="Nom">
                <Texte valeur={f.nom} onChange={maj('nom')} placeholder="Agbo" />
              </Champ>
              <Champ libelle="Prénoms">
                <Texte valeur={f.prenoms} onChange={maj('prenoms')} placeholder="Sèna" />
              </Champ>
              <Champ libelle="Date de naissance">
                <Texte type="date" valeur={f.naissance} onChange={maj('naissance')} />
              </Champ>
              <Champ libelle="Lieu de naissance">
                <Texte valeur={f.lieu} onChange={maj('lieu')} placeholder="Cotonou" />
              </Champ>
              <Champ libelle="Sexe">
                <Choix valeur={f.sexe} onChange={maj('sexe')} options={[{ valeur: 'F', libelle: 'Féminin' }, { valeur: 'M', libelle: 'Masculin' }]} />
              </Champ>
              <Champ libelle="Identifiant plateforme (facultatif)" aide="Si l’élève vient d’une école de la plateforme">
                <Texte valeur={f.identifiant} onChange={maj('identifiant')} placeholder="EL-XXXX-XXXX" />
              </Champ>
            </Formulaire>
          )}
        </Card>
        <Card titre="Photo">
          <ChoixPhoto photo={photo} onChange={setPhoto} />
        </Card>
      </div>
      <Card titre="Tuteur principal">
        <Formulaire colonnes={3}>
          <Champ libelle="Nom complet">
            <Texte valeur={f.tuteur} onChange={maj('tuteur')} />
          </Champ>
          <Champ libelle="Lien">
            <Choix valeur={f.lien} onChange={maj('lien')} options={(['Père', 'Mère', 'Tuteur légal'] as const).map((l) => ({ valeur: l, libelle: l }))} />
          </Champ>
          <Champ libelle="Téléphone">
            <Texte type="tel" valeur={f.telephone} onChange={maj('telephone')} />
          </Champ>
        </Formulaire>
        <div className="wizard-actions">
          <Bouton onClick={() => naviguer('/eleves')}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!valide}
            onClick={() => {
              const dossier = {
                nom: f.nom.trim(),
                prenoms: f.prenoms.trim(),
                naissance: f.naissance,
                lieu: f.lieu.trim(),
                sexe: f.sexe,
                classeId: null,
                tuteurs: f.tuteur.trim() ? [{ id: 'nouveau', nom: f.tuteur.trim(), lien: f.lien, telephone: f.telephone, urgence: true }] : [],
                pieces: [],
                parcours: [],
              };
              if (!MODE_DEMO) {
                void executer(() => scolariteHttp.creerEleve(dossier), `${f.prenoms} ${f.nom} créé(e).`).then((nouveau) => nouveau && naviguer(`/eleves/${nouveau}`));
                return;
              }
              const id = actionsScolarite.creerEleve(
                {
                  nom: f.nom.trim(),
                  prenoms: f.prenoms.trim(),
                  naissance: f.naissance,
                  lieu: f.lieu.trim(),
                  sexe: f.sexe,
                  classeId: null,
                  tuteurs: f.tuteur.trim() ? [{ id: 'nouveau', nom: f.tuteur.trim(), lien: f.lien, telephone: f.telephone, urgence: true }] : [],
                  pieces: [],
                  parcours: repris ? [{ annee: repris.annee, ecole: repris.ecole, classe: repris.classe }] : [],
                  photo,
                },
                repris?.identifiant,
              );
              notifier(repris ? `${f.prenoms} ${f.nom} ajouté(e) avec son identifiant ${repris.identifiant}.` : `${f.prenoms} ${f.nom} créé(e).`);
              naviguer(`/eleves/${id}`);
            }}
          >
            Créer l’élève
          </Bouton>
        </div>
      </Card>
    </>
  );
}

/** Photo d'identité : JPG ou PNG, 2 Mo au plus. */
function ChoixPhoto({ photo, onChange }: { photo: string | undefined; onChange: (v: string | undefined) => void }) {
  return (
    <div className="photo-edition">
      {photo ? <img className="avatar avatar-xl photo" src={photo} alt="Photo d’identité" /> : <span className="avatar avatar-xl" aria-hidden />}
      <div className="stack">
        <BoutonFichier
          icone={ImageUp}
          accepte=".jpg,.jpeg,.png"
          onFichier={async (f) => {
            if (f.size > 2 * 1024 * 1024) return notifier('Photo trop lourde : 2 Mo au plus.', 'critique');
            if (!/\.(jpe?g|png)$/i.test(f.name)) return notifier('Format accepté : JPG ou PNG.', 'critique');
            onChange(await lireFichier(f));
          }}
        >
          {photo ? 'Remplacer la photo' : 'Choisir une photo'}
        </BoutonFichier>
        {photo && (
          <Bouton variante="fantome" icone={Trash2} onClick={() => onChange(undefined)}>
            Retirer la photo
          </Bouton>
        )}
        <span className="small muted">JPG ou PNG, 2 Mo au plus.</span>
      </div>
    </div>
  );
}

// 164. Modifier le dossier d'un élève
export function ModifierElevePage() {
  const { id } = useParams();
  const etat = useStore(scolarite);
  const naviguer = useNavigate();
  const eleve = etat.eleves.find((e) => e.id === id);
  const [ec, setEc] = useState(() => (eleve ? { nom: eleve.nom, prenoms: eleve.prenoms, sexe: eleve.sexe, naissance: eleve.naissance, lieu: eleve.lieu } : null));
  const [tuteurs, setTuteurs] = useState(() => eleve?.tuteurs.map((t) => ({ id: t.id, telephone: t.telephone, urgence: t.urgence })) ?? []);
  const [detacher, ouvrirDetacher, fermerDetacher] = useOuverture<Tuteur>();
  const [retrait, ouvrirRetrait, fermerRetrait] = useOuverture<string>();
  const [tente, setTente] = useState(false);
  const photoServeur = usePhotoServeur(eleve?.id ?? '', MODE_DEMO ? undefined : eleve?.photoVersion);
  if (!eleve || !ec) return <Vide icone={SearchX} titre="Élève introuvable" />;
  const erreurEc = erreurEtatCivil(ec);
  const actifs = tuteurs.filter((t) => eleve.tuteurs.some((x) => x.id === t.id));
  const erreurTuteurs = actifs.some((t) => !telephoneBeninValide(t.telephone))
    ? 'Téléphone d’un tuteur invalide : 01 suivi de 8 chiffres.'
    : actifs.length && !actifs.some((t) => t.urgence)
      ? 'Choisissez le contact principal.'
      : null;
  // Un seul contact principal : le cocher le retire aux autres tuteurs.
  const majTuteur = (tid: string, v: Partial<{ telephone: string; urgence: boolean }>) =>
    setTuteurs(tuteurs.map((t) => (t.id === tid ? { ...t, ...v } : v.urgence ? { ...t, urgence: false } : t)));
  return (
    <>
      <PageHeader titre={`Modifier le dossier de ${nomComplet(eleve)}`} sousTitre={`Matricule ${eleve.matricule} · identifiant ${eleve.identifiant}`} retour={`/eleves/${eleve.id}`} />
      <div className="grid grid-main">
        <Card titre="État civil">
          <Formulaire>
            <Champ libelle="Nom">
              <Texte valeur={ec.nom} onChange={(nom) => setEc({ ...ec, nom })} />
            </Champ>
            <Champ libelle="Prénoms">
              <Texte valeur={ec.prenoms} onChange={(prenoms) => setEc({ ...ec, prenoms })} />
            </Champ>
            <Champ libelle="Date de naissance">
              <Texte type="date" valeur={ec.naissance} onChange={(naissance) => setEc({ ...ec, naissance })} />
            </Champ>
            <Champ libelle="Lieu de naissance">
              <Texte valeur={ec.lieu} onChange={(lieu) => setEc({ ...ec, lieu })} />
            </Champ>
            <Champ libelle="Sexe">
              <Choix valeur={ec.sexe} onChange={(sexe) => setEc({ ...ec, sexe })} options={[{ valeur: 'F', libelle: 'Féminin' }, { valeur: 'M', libelle: 'Masculin' }]} />
            </Champ>
          </Formulaire>
          <p className="small muted">Le matricule et l’identifiant plateforme ne changent pas.</p>
        </Card>
        <Card titre="Photo" sousTitre="Enregistrée dès qu’elle est choisie">
          <ChoixPhoto
            photo={MODE_DEMO ? eleve.photo : (photoServeur ?? undefined)}
            onChange={(photo) => {
              if (!MODE_DEMO) return void reussir(() => scolariteHttp.changerPhoto(eleve.id, photo), photo ? 'Photo enregistrée.' : 'Photo retirée.');
              actionsScolarite.definirPhoto(eleve.id, photo);
              notifier(photo ? 'Photo enregistrée.' : 'Photo retirée.');
            }}
          />
        </Card>
      </div>
      <Card titre="Tuteurs" className="mt">
        <Tableau
          lignes={eleve.tuteurs}
          vide="Aucun tuteur rattaché."
          colonnes={[
            { cle: 'n', libelle: 'Nom', rendu: (t) => <strong>{t.nom}</strong> },
            { cle: 'l', libelle: 'Lien', rendu: (t) => t.lien },
            {
              cle: 't',
              libelle: 'Téléphone',
              rendu: (t) => (
                <label>
                  <span className="sr-only">Téléphone de {t.nom}</span>
                  <Texte type="tel" valeur={tuteurs.find((x) => x.id === t.id)?.telephone ?? t.telephone} onChange={(telephone) => majTuteur(t.id, { telephone })} />
                </label>
              ),
            },
            {
              cle: 'u',
              libelle: 'Contact principal',
              rendu: (t) => (
                <Case coche={tuteurs.find((x) => x.id === t.id)?.urgence ?? t.urgence} onChange={(urgence) => majTuteur(t.id, { urgence })}>
                  <span className="sr-only">Contact principal : {t.nom}</span>
                </Case>
              ),
            },
            {
              cle: 'a',
              libelle: '',
              align: 'droite',
              rendu: (t) => (
                <Bouton variante="fantome" icone={Unlink} desactive={eleve.tuteurs.length < 2} titre={eleve.tuteurs.length < 2 ? 'Un élève garde au moins un tuteur' : undefined} onClick={() => ouvrirDetacher(t)}>
                  Détacher
                </Bouton>
              ),
            },
          ]}
        />
      </Card>
      <Card titre="Pièces jointes" sousTitre="Retrait immédiat" className="mt">
        <ul className="list">
          {eleve.pieces.map((p) => (
            <li key={p}>
              <span className="cell-person">
                <Paperclip size={16} aria-hidden /> {p}
              </span>
              <Bouton variante="fantome" icone={Trash2} onClick={() => ouvrirRetrait(p)}>
                Retirer
              </Bouton>
            </li>
          ))}
          {eleve.pieces.length === 0 && <li className="muted">Aucune pièce. Les pièces s’ajoutent depuis la fiche de l’élève.</li>}
        </ul>
      </Card>
      {tente && (erreurEc || erreurTuteurs) && <p className="callout callout-critique mt">{erreurEc ?? erreurTuteurs}</p>}
      <div className="wizard-actions">
        <Bouton onClick={() => naviguer(`/eleves/${eleve.id}`)}>Annuler</Bouton>
        <Bouton
          variante="primaire"
          onClick={() => {
            setTente(true);
            if (erreurEc || erreurTuteurs) return;
            if (!MODE_DEMO) {
              const changes = actifs.filter((t) => t.telephone.replace(/\s/g, '') !== eleve.tuteurs.find((x) => x.id === t.id)?.telephone.replace(/\s/g, ''));
              const ecChange = JSON.stringify(ec) !== JSON.stringify({ nom: eleve.nom, prenoms: eleve.prenoms, sexe: eleve.sexe, naissance: eleve.naissance, lieu: eleve.lieu });
              const principal = actifs.find((t) => t.urgence && !eleve.tuteurs.find((x) => x.id === t.id)?.urgence);
              void reussir(async () => {
                if (ecChange) await scolariteHttp.corrigerEtatCivil(eleve.id, ec);
                for (const t of changes) await scolariteHttp.modifierTelephoneTuteur(eleve.id, t.id, t.telephone);
                if (principal) await scolariteHttp.designerContactPrincipal(eleve.id, principal.id);
              }, changes.length ? 'Dossier mis à jour : les comptes parents suivent les nouveaux numéros.' : 'Dossier mis à jour.').then((ok) => ok && naviguer(`/eleves/${eleve.id}`));
              return;
            }
            actionsScolarite.modifierEtatCivil(eleve.id, ec);
            if (actifs.length) actionsScolarite.modifierTuteurs(eleve.id, actifs);
            notifier('Dossier mis à jour.');
            naviguer(`/eleves/${eleve.id}`);
          }}
        >
          Enregistrer les modifications
        </Bouton>
      </div>
      {detacher && (
        <Confirmation
          titre={`Détacher ${detacher.nom} ?`}
          message="Ce tuteur ne recevra plus les notifications et ne verra plus l’élève dans son application."
          consequences={detacher.urgence && eleve.tuteurs.filter((t) => t.urgence).length === 1 ? ['Le contact principal passera au premier tuteur restant.'] : undefined}
          libelleAction="Détacher"
          danger
          fermer={fermerDetacher}
          confirmer={() => {
            if (!MODE_DEMO) {
              void reussir(() => scolariteHttp.detacherTuteur(eleve.id, detacher.id), `${detacher.nom} détaché(e) du dossier.`).then((ok) => {
                if (!ok) return;
                const restants = scolarite.lire().eleves.find((x) => x.id === eleve.id)?.tuteurs ?? [];
                setTuteurs(restants.map((t) => ({ id: t.id, telephone: t.telephone, urgence: t.urgence })));
              });
              return;
            }
            if (!actionsScolarite.detacherTuteur(eleve.id, detacher.id)) return;
            // Le contact principal a pu changer de tuteur : on repart du dossier, téléphones saisis conservés.
            const restants = scolarite.lire().eleves.find((x) => x.id === eleve.id)?.tuteurs ?? [];
            setTuteurs(restants.map((t) => ({ id: t.id, telephone: tuteurs.find((x) => x.id === t.id)?.telephone ?? t.telephone, urgence: t.urgence })));
            notifier(`${detacher.nom} détaché(e) du dossier.`);
          }}
        />
      )}
      {retrait && (
        <Confirmation
          titre="Retirer cette pièce ?"
          message={`« ${retrait} » sera retirée du dossier de l’élève.`}
          libelleAction="Retirer"
          danger
          fermer={fermerRetrait}
          confirmer={() => {
            actionsScolarite.retirerPiece(eleve.id, retrait);
            notifier('Pièce retirée.');
          }}
        />
      )}
    </>
  );
}

const ERREURS_IMPORT = [
  { ligne: 14, message: 'Date de naissance invalide : « 31/02/2014 »' },
  { ligne: 37, message: 'Nom manquant' },
  { ligne: 52, message: 'Classe inconnue : « 6eme D »' },
  { ligne: 88, message: 'Téléphone du tuteur invalide : « 97 12 34 »' },
  { ligne: 121, message: 'Doublon dans le fichier (ligne 119)' },
  { ligne: 160, message: 'Sexe attendu : M ou F' },
];

function ApercuPiece({ eleve, nom, fermer }: { eleve: Eleve; nom: string; fermer: () => void }) {
  const contenu = FICHIERS_PIECES.get(`${eleve.id}/${nom}`);
  return (
    <Dialogue titre={nom} fermer={fermer} large actions={<Bouton onClick={fermer}>Fermer</Bouton>}>
      {!contenu ? (
        <Vide icone={Paperclip} titre="Aperçu indisponible" texte="Pièce enregistrée avant cette session : son fichier n’est pas inclus dans les données de démonstration." />
      ) : contenu.startsWith('data:application/pdf') ? (
        <Vide
          icone={Paperclip}
          titre="Document PDF"
          texte="Ouvrez-le avec votre lecteur PDF."
          action={
            <Bouton icone={Download} onClick={() => telecharger(nom, blobDepuisDataUrl(contenu))}>
              Télécharger
            </Bouton>
          }
        />
      ) : (
        <img className="apercu-piece" src={contenu} alt={nom} />
      )}
    </Dialogue>
  );
}

// 42. Importer des élèves depuis Excel
export function ImportElevesPage() {
  const [fichier, setFichier] = useState<string | null>(null);
  const [contenu, setContenu] = useState<File | null>(null);
  const [etape, setEtape] = useState(0);
  // Mode http : rapport du serveur ; démo : rapport fictif.
  const [rapport, setRapport] = useState<{ crees: number; erreurs: Array<{ ligne: number; message: string }> } | null>(null);
  const crees = MODE_DEMO ? 184 : (rapport?.crees ?? 0);
  const erreurs = MODE_DEMO ? ERREURS_IMPORT : (rapport?.erreurs ?? []);
  return (
    <>
      <PageHeader titre="Importer des élèves depuis Excel" retour="/eleves" />
      <Card>
        <Etapes etapes={['Fichier', 'Rapport']} courante={etape} />
        {etape === 0 ? (
          <>
            <Depot fichier={fichier} onChange={setFichier} onFichier={setContenu} accepte={MODE_DEMO ? '.xlsx,.xls,.csv' : '.xlsx'} texte="Déposez le fichier Excel des élèves" />
            {!MODE_DEMO && <p className="small muted mt">Colonnes : Nom, Prenoms, Sexe (M ou F), DateNaissance (JJ/MM/AAAA), LieuNaissance, TelephoneTuteur. Enregistrez le modèle au format Excel (.xlsx) avant l’import.</p>}
            <div className="wizard-actions">
              <Bouton
                icone={Download}
                onClick={() =>
                  telechargerCsv(
                    'modele-import-eleves.csv',
                    MODE_DEMO
                      ? [
                    ['Nom', 'Prénoms', 'Date de naissance (JJ/MM/AAAA)', 'Lieu de naissance', 'Sexe (M ou F)', 'Classe', 'Nom du tuteur', 'Lien (père, mère, tuteur)', 'Téléphone du tuteur'],
                    ['HOUÉNOU', 'Koffi', '12/03/2014', 'Cotonou', 'M', '6e A', 'Afiavi Houénou', 'mère', '+229 01 97 12 34 56'],
                        ]
                      : [
                          ['Nom', 'Prenoms', 'Sexe', 'DateNaissance', 'LieuNaissance', 'TelephoneTuteur'],
                          ['HOUÉNOU', 'Koffi', 'M', '12/03/2014', 'Cotonou', '+229 01 97 12 34 56'],
                        ],
                  )
                }
              >
                Télécharger le modèle
              </Bouton>
              <Bouton
                variante="primaire"
                icone={FileSpreadsheet}
                desactive={!fichier}
                onClick={() => {
                  if (!MODE_DEMO) {
                    if (!contenu) return;
                    return void executer(async () => {
                      const r = await scolariteHttp.importerEleves(contenu);
                      setRapport({ crees: r.crees, erreurs: r.erreurs.map((e) => ({ ligne: e.ligne, message: e.erreur })) });
                      setEtape(1);
                    });
                  }
                  actionsScolarite.importer(184);
                  setEtape(1);
                }}
              >
                Importer
              </Bouton>
            </div>
          </>
        ) : (
          <>
            <div className="report">
              <Badge ton="bon">{crees} élève(s) créé(s)</Badge>
              {erreurs.length > 0 && <Badge ton="critique">{erreurs.length} ligne(s) en erreur</Badge>}
            </div>
            <Tableau
              lignes={erreurs}
              colonnes={[
                { cle: 'l', libelle: 'Ligne', rendu: (e) => e.ligne },
                { cle: 'm', libelle: 'Message', rendu: (e) => e.message },
              ]}
            />
            <div className="wizard-actions">
              <Bouton
                icone={Download}
                onClick={() => telechargerCsv('import-eleves-lignes-en-erreur.csv', [['Ligne', 'Message'], ...erreurs.map((e) => [e.ligne, e.message])])}
              >
                Télécharger les lignes en erreur
              </Bouton>
              <Link className="btn btn-primaire" to="/eleves">
                Voir les élèves
              </Link>
            </div>
          </>
        )}
      </Card>
    </>
  );
}

// 43. Rattacher un tuteur
function RattacherTuteur({ eleve, fermer }: { eleve: Eleve; fermer: () => void }) {
  const [tel, setTel] = useState('');
  const [nom, setNom] = useState('');
  const [lien, setLien] = useState<Tuteur['lien']>('Mère');
  const trouve = tuteurParTelephone(tel);
  const etat = scolarite.lire();
  return (
    <Dialogue
      titre="Rattacher un tuteur"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!trouve && nom.trim().length < 3}
            onClick={() => {
              const tuteur = trouve ? { ...trouve.tuteur, lien } : { nom: nom.trim(), lien, telephone: tel, urgence: false };
              if (!MODE_DEMO) {
                void reussir(() => scolariteHttp.ajouterTuteur(eleve.id, tuteur), 'Tuteur rattaché.').then((ok) => ok && fermer());
                return;
              }
              actionsScolarite.ajouterTuteur(eleve.id, tuteur);
              notifier('Tuteur rattaché.');
              fermer();
            }}
          >
            Rattacher
          </Bouton>
        </>
      }
    >
      <Champ libelle="Téléphone du tuteur" aide="Essayez le numéro d’un parent existant pour voir la fratrie">
        <div className="input-icon">
          <Phone size={16} aria-hidden />
          <Texte type="tel" valeur={tel} onChange={setTel} placeholder="+229 01 97 12 34 56" />
        </div>
      </Champ>
      {trouve ? (
        <div className="callout callout-info">
          <Users size={16} aria-hidden /> <strong>{trouve.tuteur.nom}</strong> est déjà tuteur de{' '}
          {trouve.enfants.map((e) => `${nomComplet(e)} (${classeDe(etat, e.classeId)?.nom ?? '—'})`).join(', ')} — fratrie.
        </div>
      ) : (
        tel.replace(/\D/g, '').length >= 8 && (
          <Champ libelle="Nom du nouveau tuteur">
            <Texte valeur={nom} onChange={setNom} />
          </Champ>
        )
      )}
      <Champ libelle="Lien avec l’élève">
        <Choix valeur={lien} onChange={setLien} options={(['Père', 'Mère', 'Tuteur légal'] as const).map((l) => ({ valeur: l, libelle: l }))} />
      </Champ>
    </Dialogue>
  );
}

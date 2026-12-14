import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Download, FilePlus2, Trash2, Upload } from 'lucide-react';
import { MODE_DEMO } from '../../api/client';
import { executer, reussir } from '../../api/http/executer';
import { bulletinsExternesHttp, chargerBulletinsExternes } from '../../api/http/synchro/bulletinsExternes';
import { Confirmation, Dialogue, useOuverture } from '../../components/dialogue';
import { blobDepuisDataUrl, lireFichier, telecharger } from '../../components/export';
import { BoutonFichier, Champ, Choix, Formulaire, Nombre, Texte, Zone } from '../../components/formulaire';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Infos, Tableau } from '../../components/ui';
import { dateCourte } from '../../domain/format';
import {
  actionsEvaluation,
  ANNEES_ANTERIEURES,
  erreurBulletinExterne,
  evaluation,
  PERIODES_BULLETIN,
  SCANS_BULLETINS,
  type BulletinExterne,
  type PeriodeBulletin,
} from '../../demo/evaluation';
import { classeDe, scolarite, type Eleve } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { useSession } from '../../session/SessionContext';
import { autorise } from '../acces';
import { SECONDAIRE, STATUT_BULLETINS } from './index';

const fmt = (n: number) => n.toLocaleString('fr-FR', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
const ordre = (b: BulletinExterne) => `${b.annee}-${PERIODES_BULLETIN.indexOf(b.periode)}`;

export function triBulletins(liste: BulletinExterne[]) {
  return [...liste].sort((a, b) => ordre(b).localeCompare(ordre(a)));
}

/** Bulletins d'écoles précédentes : reçus par transfert ou saisis d'après le papier. */
export function TableauBulletinsExternes({ lignes, ouvrir, retirer }: { lignes: BulletinExterne[]; ouvrir: (b: BulletinExterne) => void; retirer?: (b: BulletinExterne) => void }) {
  return (
    <Tableau
      lignes={triBulletins(lignes)}
      vide="Aucun bulletin d’une école précédente."
      colonnes={[
        { cle: 'a', libelle: 'Année', rendu: (b) => b.annee },
        { cle: 'p', libelle: 'Période', rendu: (b) => b.periode },
        { cle: 'e', libelle: 'École', rendu: (b) => b.ecole },
        { cle: 'c', libelle: 'Classe', rendu: (b) => b.classe },
        { cle: 'm', libelle: 'Moyenne', align: 'droite', rendu: (b) => <strong>{fmt(b.moyenne)}</strong> },
        { cle: 'r', libelle: 'Rang', align: 'droite', rendu: (b) => (b.rang ? `${b.rang} / ${b.effectif}` : '—') },
        { cle: 's', libelle: 'Origine', rendu: (b) => (b.source === 'transfert' ? <Badge ton="info">Transfert</Badge> : <Badge ton="neutre">Saisi</Badge>) },
        {
          cle: 'o',
          libelle: '',
          align: 'droite',
          rendu: (b) => (
            <span className="row-actions">
              <Bouton variante="fantome" onClick={() => ouvrir(b)}>
                Ouvrir
              </Bouton>
              {retirer && b.source === 'saisie' && (
                <Bouton variante="fantome" icone={Trash2} titre={`Retirer le bulletin du ${b.periode} ${b.annee}`} onClick={() => retirer(b)}>
                  {''}
                </Bouton>
              )}
            </span>
          ),
        },
      ]}
    />
  );
}

export function DetailBulletinExterne({ b, fermer }: { b: BulletinExterne; fermer: () => void }) {
  const scan = SCANS_BULLETINS.get(b.id);
  return (
    <Dialogue
      titre={`Bulletin du ${b.periode} ${b.annee}`}
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Fermer</Bouton>
          {!MODE_DEMO && b.fichier && (
            <Bouton
              variante="primaire"
              icone={Download}
              onClick={() => void executer(async () => {
                const { nom, blob } = await bulletinsExternesHttp.scan(b);
                telecharger(nom, blob);
              })}
            >
              Télécharger le scan
            </Bouton>
          )}
          {MODE_DEMO && scan && b.fichier && (
            <Bouton variante="primaire" icone={Download} onClick={() => telecharger(b.fichier!, blobDepuisDataUrl(scan))}>
              Télécharger le scan
            </Bouton>
          )}
        </>
      }
    >
      <Infos
        lignes={[
          ['École', b.ecole],
          ['Classe', b.classe],
          ['Moyenne générale', `${fmt(b.moyenne)} / 20`],
          ['Rang', b.rang ? `${b.rang} sur ${b.effectif}` : 'Non indiqué'],
          ['Appréciation', b.appreciation ?? '—'],
          ['Origine', b.source === 'transfert' ? `Reçu avec le dossier de transfert le ${dateCourte(b.saisiLe)}` : `Saisi le ${dateCourte(b.saisiLe)} d’après le bulletin papier`],
          ...(b.fichier ? ([['Scan', b.fichier]] as Array<[string, string]>) : []),
        ]}
      />
      {b.source === 'saisie' && <p className="small muted">Bulletin d’une école qui n’utilise pas la plateforme : il fait foi par son scan, pas par cette saisie.</p>}
    </Dialogue>
  );
}

// 174. Enregistrer un bulletin reçu hors plateforme
function EnregistrerBulletinExterne({ eleve, fermer }: { eleve: Eleve; fermer: () => void }) {
  const ev = useStore(evaluation);
  const precedente = eleve.parcours.find((p) => p.annee !== '2026-2027');
  const [f, setF] = useState({
    ecole: precedente?.ecole ?? '',
    annee: precedente?.annee ?? ANNEES_ANTERIEURES[0],
    periode: '1er trimestre' as PeriodeBulletin,
    classe: precedente?.classe ?? '',
    moyenne: '' as number | '',
    rang: '' as number | '',
    effectif: '' as number | '',
    appreciation: '',
  });
  const [scan, setScan] = useState<{ nom: string; contenu: string; fichier: File } | null>(null);
  const [tente, setTente] = useState(false);
  const saisie = {
    eleveId: eleve.id,
    ecole: f.ecole,
    annee: f.annee,
    periode: f.periode,
    classe: f.classe,
    moyenne: typeof f.moyenne === 'number' ? f.moyenne : NaN,
    rang: typeof f.rang === 'number' ? f.rang : undefined,
    effectif: typeof f.effectif === 'number' ? f.effectif : undefined,
    appreciation: f.appreciation,
    fichier: scan?.nom,
  };
  const erreur = erreurBulletinExterne(saisie, ev.bulletinsExternes);
  return (
    <Dialogue
      titre="Enregistrer un bulletin reçu"
      fermer={fermer}
      large
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            onClick={() => {
              setTente(true);
              if (!MODE_DEMO) {
                if (erreur || !scan) return;
                void reussir(() => bulletinsExternesHttp.enregistrer(saisie, scan.fichier), `Bulletin du ${f.periode} ${f.annee} enregistré.`).then((ok) => ok && fermer());
                return;
              }
              if (!actionsEvaluation.enregistrerBulletinExterne(saisie, scan?.contenu)) return;
              notifier(`Bulletin du ${f.periode} ${f.annee} enregistré.`);
              fermer();
            }}
          >
            Enregistrer
          </Bouton>
        </>
      }
    >
      <p className="small muted">Pour un élève venu d’une école qui n’utilise pas la plateforme. Recopiez le bulletin papier et joignez son scan.</p>
      <Formulaire>
        <Champ libelle="École d’origine" large>
          <Texte valeur={f.ecole} onChange={(ecole) => setF({ ...f, ecole })} placeholder="Collège privé Les Cocotiers" />
        </Champ>
        <Champ libelle="Année scolaire">
          <Choix valeur={f.annee} onChange={(annee) => setF({ ...f, annee })} options={ANNEES_ANTERIEURES.map((a) => ({ valeur: a, libelle: a }))} />
        </Champ>
        <Champ libelle="Période">
          <Choix valeur={f.periode} onChange={(periode) => setF({ ...f, periode })} options={PERIODES_BULLETIN.map((p) => ({ valeur: p, libelle: p }))} />
        </Champ>
        <Champ libelle="Classe">
          <Texte valeur={f.classe} onChange={(classe) => setF({ ...f, classe })} placeholder="4e B" />
        </Champ>
        <Champ libelle="Moyenne générale (sur 20)">
          <Nombre valeur={f.moyenne} onChange={(moyenne) => setF({ ...f, moyenne })} min={0} max={20} etape={0.01} />
        </Champ>
        <Champ libelle="Rang (facultatif)">
          <Nombre valeur={f.rang} onChange={(rang) => setF({ ...f, rang })} min={1} />
        </Champ>
        <Champ libelle="Effectif de la classe">
          <Nombre valeur={f.effectif} onChange={(effectif) => setF({ ...f, effectif })} min={1} />
        </Champ>
        <Champ libelle="Appréciation (facultatif)" large>
          <Zone valeur={f.appreciation} onChange={(appreciation) => setF({ ...f, appreciation })} lignes={2} />
        </Champ>
      </Formulaire>
      <div className="toolbar">
        <BoutonFichier
          icone={Upload}
          accepte=".pdf,.jpg,.jpeg,.png"
          onFichier={async (fichier) => {
            if (fichier.size > 5 * 1024 * 1024) return notifier('Fichier trop lourd : 5 Mo au plus.', 'critique');
            if (!/\.(pdf|jpe?g|png)$/i.test(fichier.name)) return notifier('Format accepté : PDF, JPG ou PNG.', 'critique');
            setScan({ nom: fichier.name, contenu: MODE_DEMO ? await lireFichier(fichier) : '', fichier });
          }}
        >
          Joindre le scan
        </BoutonFichier>
        <span className="small">{scan ? scan.nom : <span className="muted">Aucun scan joint</span>}</span>
      </div>
      {tente && erreur && <p className="callout callout-critique">{erreur}</p>}
    </Dialogue>
  );
}

// Onglet « Bulletins » de la fiche élève
export function BulletinsEleve({ eleve }: { eleve: Eleve }) {
  const ev = useStore(evaluation);
  const sco = useStore(scolarite);
  const { role } = useSession();
  const [ajout, ouvrirAjout, fermerAjout] = useOuverture();
  const [detail, ouvrirDetail, fermerDetail] = useOuverture<BulletinExterne>();
  const [retrait, ouvrirRetrait, fermerRetrait] = useOuverture<BulletinExterne>();
  const classe = classeDe(sco, eleve.classeId);
  const statut = classe ? ev.bulletins[classe.id] : undefined;
  const externes = ev.bulletinsExternes.filter((b) => b.eleveId === eleve.id);
  useEffect(() => {
    if (!MODE_DEMO) void executer(() => chargerBulletinsExternes(eleve.id));
  }, [eleve.id]);
  return (
    <div className="stack">
      <div className="section-head">
        <h3>Cette année</h3>
      </div>
      {classe && SECONDAIRE.includes(classe.niveau) && statut ? (
        <p>
          1er trimestre, {classe.nom} : <Badge ton={STATUT_BULLETINS[statut].ton}>{STATUT_BULLETINS[statut].libelle}</Badge>{' '}
          {statut !== 'non-genere' && role && autorise(role, '/notes') && <Link to={`/notes/bulletins/${classe.id}/${eleve.id}`}>Aperçu</Link>}
        </p>
      ) : (
        <p className="muted">Bulletins calculés pour le collège et le lycée dans cette démo.</p>
      )}
      <div className="section-head">
        <h3>Écoles précédentes</h3>
        <Bouton variante="fantome" icone={FilePlus2} onClick={() => ouvrirAjout(true)}>
          Enregistrer un bulletin reçu
        </Bouton>
      </div>
      <TableauBulletinsExternes lignes={externes} ouvrir={ouvrirDetail} retirer={ouvrirRetrait} />
      {ajout && <EnregistrerBulletinExterne eleve={eleve} fermer={fermerAjout} />}
      {detail && <DetailBulletinExterne b={detail} fermer={fermerDetail} />}
      {retrait && (
        <Confirmation
          titre="Retirer ce bulletin ?"
          message={`Le bulletin du ${retrait.periode} ${retrait.annee} (${retrait.ecole}) sera retiré du dossier.`}
          libelleAction="Retirer"
          danger
          fermer={fermerRetrait}
          confirmer={() => {
            if (!MODE_DEMO) return void executer(() => bulletinsExternesHttp.retirer(retrait), 'Bulletin retiré du dossier.');
            actionsEvaluation.retirerBulletinExterne(retrait.id);
            notifier('Bulletin retiré du dossier.');
          }}
        />
      )}
    </div>
  );
}

import { useMemo, useState } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { Download, PencilLine, Plus, Trash2, Undo2 } from 'lucide-react';
import { Dialogue, useOuverture } from '../../components/dialogue';
import { telechargerCsv } from '../../components/export';
import { Champ, Choix, Formulaire, Nombre, Texte } from '../../components/formulaire';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Grille, Infos, PageHeader, StatTile, Tableau } from '../../components/ui';
import { AUJOURDHUI, dateCourte, entier, fcfa } from '../../domain/format';
import {
  actionsFinance,
  budgetsParCategorie,
  CATEGORIES_DEPENSES,
  contrePasseePar,
  DEBUT_ANNEE,
  erreurEcriture,
  erreurFournisseur,
  finance,
  LIBELLE_JOURNAL,
  libelleCompte,
  peutContrePasser,
  PLAN_COMPTABLE,
  toutesEcritures,
  totauxEcriture,
  type Ecriture,
  type LigneEcriture,
} from '../../demo/finance';
import { useStore } from '../../demo/store';

const CATEGORIES_ACHATS = CATEGORIES_DEPENSES.filter((c) => c !== 'Salaires (paie)');

// 167. Fournisseurs
export function FournisseursPage() {
  const etat = useStore(finance);
  const [params] = useSearchParams();
  const [creation, ouvrirCreation, fermerCreation] = useOuverture(params.get('action') === 'nouvelle' ? true : null);
  const lignes = etat.fournisseurs.map((f) => {
    const depenses = etat.depenses.filter((d) => d.fournisseurId === f.id);
    return { ...f, total: depenses.reduce((t, d) => t + d.montant, 0), nombre: depenses.length, derniere: depenses.map((d) => d.date).sort().at(-1) };
  });
  return (
    <>
      <PageHeader titre="Fournisseurs" sousTitre={`${etat.fournisseurs.length} fournisseurs`} />
      <Card>
        <TableauDonnees
          lignes={lignes}
          cle={(f) => f.id}
          recherche={(f) => `${f.nom} ${f.telephone} ${f.ifu ?? ''}`}
          filtres={[{ libelle: 'Catégorie', options: CATEGORIES_ACHATS.map((c) => ({ valeur: c, libelle: c })), garde: (f, v) => f.categorie === v }]}
          outils={
            <Bouton variante="primaire" icone={Plus} onClick={() => ouvrirCreation(true)}>
              Nouveau fournisseur
            </Bouton>
          }
          vide="Aucun fournisseur."
          colonnes={[
            { cle: 'n', libelle: 'Fournisseur', rendu: (f) => <strong>{f.nom}</strong> },
            { cle: 'c', libelle: 'Catégorie', rendu: (f) => f.categorie },
            { cle: 't', libelle: 'Téléphone', rendu: (f) => <span className="nowrap">{f.telephone}</span> },
            { cle: 'i', libelle: 'IFU', rendu: (f) => f.ifu ?? <span className="muted">—</span> },
            { cle: 'd', libelle: 'Dernier achat', rendu: (f) => (f.derniere ? dateCourte(f.derniere) : '—') },
            { cle: 'm', libelle: 'Achats', align: 'droite', rendu: (f) => (f.nombre ? `${fcfa(f.total)} (${f.nombre})` : '—') },
          ]}
        />
      </Card>
      {creation && <NouveauFournisseur fermer={fermerCreation} />}
    </>
  );
}

export function NouveauFournisseur({ fermer, surCree }: { fermer: () => void; surCree?: (id: string) => void }) {
  const etat = useStore(finance);
  const [f, setF] = useState({ nom: '', telephone: '', categorie: 'Fournitures', ifu: '' });
  const [tente, setTente] = useState(false);
  const erreur = erreurFournisseur(f, etat.fournisseurs);
  return (
    <Dialogue
      titre="Nouveau fournisseur"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            onClick={() => {
              setTente(true);
              const id = actionsFinance.ajouterFournisseur({ nom: f.nom, telephone: f.telephone.trim(), categorie: f.categorie, ifu: f.ifu.trim() || undefined });
              if (!id) return;
              notifier('Fournisseur créé.');
              surCree?.(id);
              fermer();
            }}
          >
            Créer
          </Bouton>
        </>
      }
    >
      <Formulaire>
        <Champ libelle="Nom" large>
          <Texte valeur={f.nom} onChange={(nom) => setF({ ...f, nom })} placeholder="Quincaillerie du Carrefour" />
        </Champ>
        <Champ libelle="Téléphone" aide="Format : +229 01 XX XX XX XX">
          <Texte type="tel" valeur={f.telephone} onChange={(telephone) => setF({ ...f, telephone })} placeholder="+229 01 97 00 00 00" />
        </Champ>
        <Champ libelle="Catégorie">
          <Choix valeur={f.categorie} onChange={(categorie) => setF({ ...f, categorie })} options={CATEGORIES_ACHATS.map((c) => ({ valeur: c, libelle: c }))} />
        </Champ>
        <Champ libelle="IFU (facultatif)" large>
          <Texte valeur={f.ifu} onChange={(ifu) => setF({ ...f, ifu })} placeholder="13 chiffres" />
        </Champ>
      </Formulaire>
      {tente && erreur && <p className="callout callout-critique">{erreur}</p>}
    </Dialogue>
  );
}

// 168. Budgets par catégorie de dépense
function JaugeBudget({ consomme, plafond }: { consomme: number; plafond: number }) {
  const p = plafond > 0 ? Math.min(100, (consomme / plafond) * 100) : 0;
  return (
    <span className="progress-cell">
      <span className={`progress progress-large ${plafond > 0 && consomme > plafond ? 'progress-alert' : ''}`} role="meter" aria-valuenow={Math.round(p)} aria-valuemin={0} aria-valuemax={100}>
        <span style={{ width: `${p}%` }} />
      </span>
      <span className="small">{plafond > 0 ? `${Math.round((consomme / plafond) * 100)} %` : '—'}</span>
    </span>
  );
}

export function BudgetsVue() {
  const etat = useStore(finance);
  const [edition, ouvrirEdition, fermerEdition] = useOuverture<string>();
  const budgets = budgetsParCategorie(etat);
  const depasses = budgets.filter((b) => b.depasse);
  const plafondTotal = budgets.reduce((t, b) => t + b.plafond, 0);
  const consommeTotal = budgets.reduce((t, b) => t + b.consomme, 0);
  return (
    <>
      <Grille colonnes={3}>
        <StatTile libelle="Budget annuel" valeur={entier(plafondTotal)} unite="FCFA" detail="toutes catégories" />
        <StatTile libelle="Consommé depuis septembre" valeur={entier(consommeTotal)} unite="FCFA" detail={`${Math.round((consommeTotal / Math.max(1, plafondTotal)) * 100)} % du budget`} />
        <StatTile
          libelle="Budgets dépassés"
          valeur={String(depasses.length)}
          statut={depasses.length ? { ton: 'critique', texte: depasses.map((b) => b.categorie).join(', ') } : { ton: 'bon', texte: 'Aucun' }}
        />
      </Grille>
      <Card className="mt" titre="Budgets 2026-2027" sousTitre={`Dépenses enregistrées depuis le ${dateCourte(DEBUT_ANNEE)}`}>
        <Tableau
          lignes={budgets}
          colonnes={[
            { cle: 'c', libelle: 'Catégorie', rendu: (b) => <strong>{b.categorie}</strong> },
            { cle: 'p', libelle: 'Plafond', align: 'droite', rendu: (b) => (b.plafond ? fcfa(b.plafond) : <span className="muted">Non fixé</span>) },
            { cle: 'co', libelle: 'Consommé', align: 'droite', rendu: (b) => fcfa(b.consomme) },
            { cle: 'r', libelle: 'Reste', align: 'droite', rendu: (b) => (b.plafond ? fcfa(Math.max(0, b.plafond - b.consomme)) : '—') },
            { cle: 'j', libelle: 'Consommation', rendu: (b) => <JaugeBudget consomme={b.consomme} plafond={b.plafond} /> },
            { cle: 's', libelle: '', rendu: (b) => (b.depasse ? <Badge ton="critique">Budget dépassé</Badge> : null) },
            {
              cle: 'a',
              libelle: '',
              align: 'droite',
              rendu: (b) => (
                <Bouton variante="fantome" icone={PencilLine} onClick={() => ouvrirEdition(b.categorie)}>
                  Plafond
                </Bouton>
              ),
            },
          ]}
        />
      </Card>
      {edition && <ModifierPlafond categorie={edition} fermer={fermerEdition} />}
    </>
  );
}

export function BudgetsPage() {
  return (
    <>
      <PageHeader titre="Budgets" sousTitre="Plafonds par catégorie de dépense" />
      <BudgetsVue />
    </>
  );
}

function ModifierPlafond({ categorie, fermer }: { categorie: string; fermer: () => void }) {
  const etat = finance.lire();
  const [plafond, setPlafond] = useState<number | ''>(etat.budgets[categorie] ?? 0);
  const consomme = budgetsParCategorie(etat).find((b) => b.categorie === categorie)?.consomme ?? 0;
  return (
    <Dialogue
      titre={`Plafond — ${categorie}`}
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={typeof plafond !== 'number' || plafond < 0}
            onClick={() => {
              actionsFinance.fixerBudget(categorie, plafond as number);
              notifier('Plafond enregistré.');
              fermer();
            }}
          >
            Enregistrer
          </Bouton>
        </>
      }
    >
      <Champ libelle="Plafond annuel (FCFA)" aide={`Déjà consommé : ${fcfa(consomme)}`}>
        <Nombre valeur={plafond} onChange={setPlafond} min={0} etape={50_000} />
      </Champ>
      {typeof plafond === 'number' && plafond > 0 && consomme > plafond && <p className="callout callout-attention">Ce plafond est déjà dépassé de {fcfa(consomme - plafond)}.</p>}
    </Dialogue>
  );
}

// 169. Grand livre SYSCOHADA
interface LigneLivre {
  cle: string;
  ecriture: Ecriture;
  compte: string;
  debit: number;
  credit: number;
}

export function GrandLivrePage() {
  const etat = useStore(finance);
  const naviguer = useNavigate();
  const [compte, setCompte] = useState('');
  const [du, setDu] = useState(DEBUT_ANNEE);
  const [au, setAu] = useState(AUJOURDHUI);
  const [detail, ouvrirDetail, fermerDetail] = useOuverture<string>();
  const ecritures = useMemo(() => toutesEcritures(etat), [etat]);
  const lignes = useMemo<LigneLivre[]>(
    () =>
      ecritures
        .filter((e) => (!du || e.date >= du) && (!au || e.date <= au))
        .flatMap((e) => e.lignes.map((l, i) => ({ cle: `${e.id}-${i}`, ecriture: e, ...l })))
        .filter((l) => !compte || l.compte === compte),
    [ecritures, compte, du, au],
  );
  const t = totauxEcriture(lignes);
  const solde = t.debit - t.credit;
  const ouverte = detail ? ecritures.find((e) => e.id === detail) : undefined;
  return (
    <>
      <PageHeader
        titre="Grand livre"
        sousTitre="Plan comptable SYSCOHADA révisé"
        actions={
          <>
            <Bouton
              icone={Download}
              onClick={() =>
                telechargerCsv(`grand-livre-${du}-${au}${compte ? `-${compte}` : ''}.csv`, [
                  ['Date', 'N° écriture', 'Journal', 'Compte', 'Intitulé du compte', 'Libellé', 'Débit', 'Crédit'],
                  ...lignes.map((l) => [l.ecriture.date, l.ecriture.numero, l.ecriture.journal, l.compte, libelleCompte(l.compte), l.ecriture.libelle, l.debit || '', l.credit || '']),
                  ['', '', '', '', '', 'Totaux', t.debit, t.credit],
                ])
              }
            >
              Exporter
            </Bouton>
            <Bouton variante="primaire" icone={Plus} onClick={() => naviguer('/grand-livre/nouvelle')}>
              Saisir une écriture
            </Bouton>
          </>
        }
      />
      <Card>
        <div className="form form-3 filtres-livre">
          <Champ libelle="Compte">
            <Choix valeur={compte} onChange={setCompte} vide="Tous les comptes" options={PLAN_COMPTABLE.map((c) => ({ valeur: c.numero, libelle: `${c.numero} — ${c.libelle}` }))} />
          </Champ>
          <Champ libelle="Du">
            <Texte type="date" valeur={du} onChange={setDu} />
          </Champ>
          <Champ libelle="Au">
            <Texte type="date" valeur={au} onChange={setAu} />
          </Champ>
        </div>
      </Card>
      <Grille colonnes={3}>
        <StatTile libelle="Total débit" valeur={entier(t.debit)} unite="FCFA" detail={`${lignes.length} lignes`} />
        <StatTile libelle="Total crédit" valeur={entier(t.credit)} unite="FCFA" />
        <StatTile libelle={compte ? `Solde ${compte}` : 'Écart débit − crédit'} valeur={entier(Math.abs(solde))} unite="FCFA" detail={solde === 0 ? 'Équilibré' : solde > 0 ? 'Débiteur' : 'Créditeur'} />
      </Grille>
      <Card className="mt">
        <TableauDonnees
          lignes={lignes}
          cle={(l) => l.cle}
          recherche={(l) => `${l.ecriture.numero} ${l.ecriture.libelle} ${l.compte}`}
          filtres={[{ libelle: 'Journal', options: Object.entries(LIBELLE_JOURNAL).map(([valeur, libelle]) => ({ valeur, libelle })), garde: (l, v) => l.ecriture.journal === v }]}
          parPage={15}
          vide="Aucune écriture sur cette période."
          colonnes={[
            { cle: 'd', libelle: 'Date', rendu: (l) => <span className="nowrap">{dateCourte(l.ecriture.date)}</span> },
            {
              cle: 'n',
              libelle: 'N° écriture',
              rendu: (l) => (
                <button className="lien" onClick={() => ouvrirDetail(l.ecriture.id)}>
                  <code>{l.ecriture.numero}</code>
                </button>
              ),
            },
            { cle: 'j', libelle: 'Journal', rendu: (l) => l.ecriture.journal },
            { cle: 'c', libelle: 'Compte', rendu: (l) => <span title={libelleCompte(l.compte)}>{l.compte}</span> },
            {
              cle: 'l',
              libelle: 'Libellé',
              rendu: (l) => (
                <>
                  {l.ecriture.libelle} {contrePasseePar(l.ecriture.id, etat) && <Badge ton="neutre">Contre-passée</Badge>}
                </>
              ),
            },
            { cle: 'db', libelle: 'Débit', align: 'droite', rendu: (l) => (l.debit ? entier(l.debit) : '') },
            { cle: 'cr', libelle: 'Crédit', align: 'droite', rendu: (l) => (l.credit ? entier(l.credit) : '') },
          ]}
        />
      </Card>
      {ouverte && <DetailEcriture ecriture={ouverte} fermer={fermerDetail} />}
    </>
  );
}

function DetailEcriture({ ecriture, fermer }: { ecriture: Ecriture; fermer: () => void }) {
  const etat = useStore(finance);
  const [date, setDate] = useState(AUJOURDHUI < ecriture.date ? ecriture.date : AUJOURDHUI);
  const [confirmer, setConfirmer] = useState(false);
  const inverse = contrePasseePar(ecriture.id, etat);
  const origine = ecriture.contrePasseDe ? toutesEcritures(etat).find((e) => e.id === ecriture.contrePasseDe) : undefined;
  const possible = peutContrePasser(ecriture, etat);
  const t = totauxEcriture(ecriture.lignes);
  return (
    <Dialogue
      titre={`Écriture ${ecriture.numero}`}
      fermer={fermer}
      large
      actions={
        <>
          <Bouton onClick={fermer}>Fermer</Bouton>
          {possible && !confirmer && (
            <Bouton variante="primaire" icone={Undo2} onClick={() => setConfirmer(true)}>
              Contre-passer
            </Bouton>
          )}
          {possible && confirmer && (
            <Bouton
              variante="primaire"
              icone={Undo2}
              desactive={!date || date < ecriture.date}
              onClick={() => {
                const numero = actionsFinance.contrePasser(ecriture.id, date);
                if (numero) notifier(`Écriture ${numero} passée en sens inverse.`);
                fermer();
              }}
            >
              Confirmer la contre-passation
            </Bouton>
          )}
        </>
      }
    >
      <Infos
        lignes={[
          ['Date', dateCourte(ecriture.date)],
          ['Journal', LIBELLE_JOURNAL[ecriture.journal]],
          ['Libellé', ecriture.libelle],
          ['Origine', ecriture.auto ? 'Générée (reçu ou dépense)' : 'Saisie manuelle'],
        ]}
      />
      <Tableau
        lignes={ecriture.lignes}
        colonnes={[
          { cle: 'c', libelle: 'Compte', rendu: (l) => <strong>{l.compte}</strong> },
          { cle: 'i', libelle: 'Intitulé', rendu: (l) => libelleCompte(l.compte) },
          { cle: 'd', libelle: 'Débit', align: 'droite', rendu: (l) => (l.debit ? fcfa(l.debit) : '') },
          { cle: 'cr', libelle: 'Crédit', align: 'droite', rendu: (l) => (l.credit ? fcfa(l.credit) : '') },
        ]}
      />
      <p className="small muted">
        Totaux : débit {fcfa(t.debit)} · crédit {fcfa(t.credit)}
      </p>
      {inverse && <p className="callout callout-info">Contre-passée par {inverse.numero} le {dateCourte(inverse.date)}.</p>}
      {origine && <p className="callout callout-info">Contre-passation de {origine.numero} ({origine.libelle}).</p>}
      {ecriture.auto && !ecriture.contrePasseDe && <p className="small muted">Écriture générée : pour l’annuler, annulez le reçu ou la dépense d’origine.</p>}
      {possible && confirmer && (
        <Champ libelle="Date de la contre-passation" aide="Au plus tôt à la date de l’écriture d’origine.">
          <Texte type="date" valeur={date} onChange={setDate} />
        </Champ>
      )}
    </Dialogue>
  );
}

// 170. Saisir une écriture comptable
const ligneVide = (): LigneEcriture => ({ compte: '', debit: 0, credit: 0 });

export function SaisirEcriturePage() {
  const naviguer = useNavigate();
  const [date, setDate] = useState(AUJOURDHUI);
  const [libelle, setLibelle] = useState('');
  const [lignes, setLignes] = useState<LigneEcriture[]>([ligneVide(), ligneVide()]);
  const [tente, setTente] = useState(false);
  const t = totauxEcriture(lignes);
  const erreur = erreurEcriture({ date, libelle, lignes });
  const maj = (i: number, l: Partial<LigneEcriture>) => setLignes(lignes.map((x, j) => (j === i ? { ...x, ...l } : x)));
  return (
    <>
      <PageHeader titre="Saisir une écriture" sousTitre="Journal des opérations diverses (OD)" retour="/grand-livre" />
      <Card>
        <Formulaire>
          <Champ libelle="Date">
            <Texte type="date" valeur={date} onChange={setDate} />
          </Champ>
          <Champ libelle="Libellé">
            <Texte valeur={libelle} onChange={setLibelle} placeholder="Dotation aux amortissements — décembre" />
          </Champ>
        </Formulaire>
        <table className="saisie-ecriture">
          <thead>
            <tr>
              <th>Compte</th>
              <th className="num">Débit (FCFA)</th>
              <th className="num">Crédit (FCFA)</th>
              <th />
            </tr>
          </thead>
          <tbody>
            {lignes.map((l, i) => (
              <tr key={i}>
                <td>
                  <label>
                    <span className="sr-only">Compte, ligne {i + 1}</span>
                    <Choix valeur={l.compte} onChange={(compte) => maj(i, { compte })} vide="Choisir un compte…" options={PLAN_COMPTABLE.map((c) => ({ valeur: c.numero, libelle: `${c.numero} — ${c.libelle}` }))} />
                  </label>
                </td>
                <td className="num">
                  <label>
                    <span className="sr-only">Débit, ligne {i + 1}</span>
                    <Nombre valeur={l.debit || ''} onChange={(v) => maj(i, { debit: v === '' ? 0 : v, credit: v ? 0 : l.credit })} min={0} etape={1000} />
                  </label>
                </td>
                <td className="num">
                  <label>
                    <span className="sr-only">Crédit, ligne {i + 1}</span>
                    <Nombre valeur={l.credit || ''} onChange={(v) => maj(i, { credit: v === '' ? 0 : v, debit: v ? 0 : l.debit })} min={0} etape={1000} />
                  </label>
                </td>
                <td className="num">
                  <Bouton variante="fantome" icone={Trash2} desactive={lignes.length <= 2} titre={`Retirer la ligne ${i + 1}`} onClick={() => setLignes(lignes.filter((_, j) => j !== i))}>
                    {''}
                  </Bouton>
                </td>
              </tr>
            ))}
          </tbody>
          <tfoot>
            <tr>
              <th>Totaux</th>
              <th className="num">{fcfa(t.debit)}</th>
              <th className="num">{fcfa(t.credit)}</th>
              <th />
            </tr>
          </tfoot>
        </table>
        <div className="toolbar">
          <Bouton icone={Plus} onClick={() => setLignes([...lignes, ligneVide()])}>
            Ajouter une ligne
          </Bouton>
          <span className="spacer" />
          {t.debit + t.credit === 0 ? (
            <Badge ton="neutre">Montants à saisir</Badge>
          ) : t.debit === t.credit ? (
            <Badge ton="bon">Équilibrée</Badge>
          ) : (
            <Badge ton="critique">Écart : {fcfa(Math.abs(t.debit - t.credit))}</Badge>
          )}
        </div>
        {tente && erreur && <p className="callout callout-critique">{erreur}</p>}
        <div className="wizard-actions">
          <Bouton onClick={() => naviguer('/grand-livre')}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            onClick={() => {
              setTente(true);
              const numero = actionsFinance.saisirEcriture({ date, libelle, lignes });
              if (!numero) return;
              notifier(`Écriture ${numero} enregistrée.`);
              naviguer('/grand-livre');
            }}
          >
            Enregistrer l’écriture
          </Bouton>
        </div>
      </Card>
    </>
  );
}

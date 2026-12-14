import { useState } from 'react';
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { BellRing, FileUp, Plus, SearchX } from 'lucide-react';
import { Dialogue, useOuverture } from '../../components/dialogue';
import { Champ, Choix, Depot, Formulaire, Nombre, Texte } from '../../components/formulaire';
import { Onglets } from '../../components/navigation';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Grille, PageHeader, StatTile, Tableau, Vide } from '../../components/ui';
import { AUJOURDHUI, dateCourte, entier, fcfa } from '../../domain/format';
import { MODE_DEMO } from '../../api/client';
import { reussir } from '../../api/http/executer';
import { financeHttp } from '../../api/http/synchro/finance';
import { actionsFinance, budgetsParCategorie, CATEGORIES_DEPENSES, finance, impayesParClasse, soldeEleve } from '../../demo/finance';
import { nomComplet, scolarite } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { BudgetsVue, NouveauFournisseur } from './comptes';
import { EcheancierEleve } from './echeancier';
import { GrillesVue } from './grilles';
import { JournalVue } from './caisse';
import { CelluleEleve } from '../scolarite/commun';

// 68. Impayés par classe
export function ImpayesVue({ base }: { base: string }) {
  const fin = useStore(finance);
  useStore(scolarite);
  const naviguer = useNavigate();
  const lignes = impayesParClasse(fin);
  const total = lignes.reduce((s, l) => s + l.montant, 0);
  return (
    <>
      <Grille colonnes={3}>
        <StatTile libelle="Impayés échus" valeur={entier(total)} unite="FCFA" />
        <StatTile libelle="Élèves en retard" valeur={entier(lignes.reduce((s, l) => s + l.enRetard.length, 0))} />
        <StatTile libelle="Classes concernées" valeur={entier(lignes.length)} />
      </Grille>
      <Card className="mt">
        <TableauDonnees
          lignes={lignes}
          cle={(l) => l.classe.id}
          onLigne={(l) => naviguer(`${base}/${l.classe.id}`)}
          colonnes={[
            { cle: 'c', libelle: 'Classe', rendu: (l) => <strong>{l.classe.nom}</strong> },
            { cle: 'n', libelle: 'Élèves en retard', align: 'droite', rendu: (l) => l.enRetard.length },
            { cle: 'm', libelle: 'Montant dû', align: 'droite', rendu: (l) => fcfa(l.montant) },
          ]}
        />
      </Card>
    </>
  );
}

export function ImpayesPage() {
  return (
    <>
      <PageHeader titre="Impayés" sousTitre={`Échéances dépassées au ${dateCourte(AUJOURDHUI)}`} />
      <ImpayesVue base="/impayes" />
    </>
  );
}

export function ImpayesClassePage({ retour, baseEleve }: { retour: string; baseEleve: string }) {
  const { classeId } = useParams();
  const fin = useStore(finance);
  const sco = useStore(scolarite);
  const [relances, setRelances] = useState<Set<string>>(new Set());
  const classe = sco.classes.find((c) => c.id === classeId);
  if (!classe) return <Vide icone={SearchX} titre="Classe introuvable" />;
  const lignes = sco.eleves
    .filter((e) => e.classeId === classe.id)
    .map((e) => ({ eleve: e, ...soldeEleve(e.id, fin) }))
    .filter((x) => x.retard > 0)
    .sort((a, b) => b.retard - a.retard);
  const relancer = (ids: string[]) => {
    setRelances(new Set([...relances, ...ids]));
    notifier(`${ids.length} relance(s) envoyée(s) par SMS.`);
  };
  return (
    <>
      <PageHeader
        titre={`Impayés — ${classe.nom}`}
        retour={retour}
        actions={
          <Bouton variante="primaire" icone={BellRing} onClick={() => relancer(lignes.map((l) => l.eleve.id))}>
            Relancer tous
          </Bouton>
        }
      />
      <Card>
        <Tableau
          lignes={lignes}
          vide="Aucun élève en retard."
          colonnes={[
            { cle: 'e', libelle: 'Élève', rendu: (l) => (
              <CelluleEleve eleve={l.eleve}>
                <Link to={`${baseEleve}/${l.eleve.id}`}>{nomComplet(l.eleve)}</Link>
              </CelluleEleve>
            ),
            },
            { cle: 't', libelle: 'Tuteur', rendu: (l) => l.eleve.tuteurs[0]?.telephone ?? '—' },
            { cle: 'r', libelle: 'En retard', align: 'droite', rendu: (l) => <strong>{fcfa(l.retard)}</strong> },
            { cle: 'reste', libelle: 'Reste de l’année', align: 'droite', rendu: (l) => fcfa(l.reste) },
            {
              cle: 'a',
              libelle: '',
              align: 'droite',
              rendu: (l) =>
                relances.has(l.eleve.id) ? (
                  <Badge ton="info">Relancé</Badge>
                ) : (
                  <Bouton variante="fantome" icone={BellRing} onClick={() => relancer([l.eleve.id])}>
                    Relancer
                  </Bouton>
                ),
            },
          ]}
        />
      </Card>
    </>
  );
}

export function EcheancierPage({ retour }: { retour: string }) {
  const { id } = useParams();
  const sco = useStore(scolarite);
  const eleve = sco.eleves.find((e) => e.id === id);
  if (!eleve) return <Vide icone={SearchX} titre="Élève introuvable" />;
  return (
    <>
      <PageHeader titre={`Échéancier de ${nomComplet(eleve)}`} sousTitre={`${sco.classes.find((c) => c.id === eleve.classeId)?.nom} · ${eleve.matricule}`} retour={retour} />
      <Card>
        <EcheancierEleve eleve={eleve} />
      </Card>
    </>
  );
}

// 69-70. Dépenses
export function DepensesVue() {
  const fin = useStore(finance);
  const [params] = useSearchParams();
  const [saisie, ouvrirSaisie, fermerSaisie] = useOuverture(params.get('action') === 'nouvelle' ? true : null);
  const mois = fin.depenses.filter((d) => d.date.startsWith('2026-12'));
  return (
    <>
      <Grille colonnes={3}>
        <StatTile libelle="Dépenses de décembre" valeur={entier(mois.reduce((s, d) => s + d.montant, 0))} unite="FCFA" detail="hors paie du mois, non encore payée" />
        <StatTile libelle="Dernière paie versée" valeur={entier(fin.depenses.find((d) => d.origine === 'Paie')?.montant ?? 0)} unite="FCFA" />
        <StatTile libelle="Sans justificatif" valeur={entier(fin.depenses.filter((d) => !d.justificatif && !d.origine).length)} statut={{ ton: 'attention', texte: 'À compléter' }} />
      </Grille>
      <Card className="mt">
        <TableauDonnees
          lignes={fin.depenses}
          cle={(d) => d.id}
          recherche={(d) => `${d.libelle} ${d.categorie}`}
          filtres={[{ libelle: 'Catégorie', options: CATEGORIES_DEPENSES.map((c) => ({ valeur: c, libelle: c })), garde: (d, v) => d.categorie === v }]}
          outils={
            <Bouton variante="primaire" icone={Plus} onClick={() => ouvrirSaisie(true)}>
              Enregistrer une dépense
            </Bouton>
          }
          colonnes={[
            { cle: 'd', libelle: 'Date', rendu: (d) => dateCourte(d.date) },
            { cle: 'c', libelle: 'Catégorie', rendu: (d) => d.categorie },
            { cle: 'l', libelle: 'Libellé', rendu: (d) => <strong>{d.libelle}</strong> },
            { cle: 'f', libelle: 'Fournisseur', rendu: (d) => fin.fournisseurs.find((f) => f.id === d.fournisseurId)?.nom ?? <span className="muted">—</span> },
            { cle: 'a', libelle: 'Auteur', rendu: (d) => d.auteur },
            { cle: 'o', libelle: 'Origine', rendu: (d) => (d.origine ? <Badge ton="info">Paie</Badge> : d.justificatif ? <span className="small muted">{d.justificatif}</span> : <Badge ton="attention">Sans justificatif</Badge>) },
            { cle: 'm', libelle: 'Montant', align: 'droite', rendu: (d) => fcfa(d.montant) },
          ]}
        />
      </Card>
      {saisie && <SaisirDepense fermer={fermerSaisie} />}
    </>
  );
}

export function DepensesPage() {
  return (
    <>
      <PageHeader titre="Dépenses" />
      <DepensesVue />
    </>
  );
}

function SaisirDepense({ fermer }: { fermer: () => void }) {
  const fin = useStore(finance);
  const [f, setF] = useState({ categorie: 'Fournitures', libelle: '', montant: '' as number | '', date: AUJOURDHUI, justificatif: null as string | null, fournisseurId: '' });
  const [creation, ouvrirCreation, fermerCreation] = useOuverture();
  const valide = f.libelle.trim() && typeof f.montant === 'number' && f.montant > 0;
  const budget = budgetsParCategorie(fin).find((b) => b.categorie === f.categorie);
  const apres = (budget?.consomme ?? 0) + (typeof f.montant === 'number' ? f.montant : 0);
  const fournisseurs = [...fin.fournisseurs].sort((a, b) => Number(b.categorie === f.categorie) - Number(a.categorie === f.categorie) || a.nom.localeCompare(b.nom));
  return (
    <Dialogue
      titre="Enregistrer une dépense"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!valide}
            onClick={() => {
              if (!MODE_DEMO) {
                const depense = { date: f.date, categorie: f.categorie, libelle: f.libelle, montant: f.montant as number, auteur: 'Comptable', justificatif: f.justificatif ?? undefined };
                void reussir(() => financeHttp.enregistrerDepense(depense), 'Dépense enregistrée.').then((ok) => ok && fermer());
                return;
              }
              actionsFinance.enregistrerDepense({
                date: f.date,
                categorie: f.categorie,
                libelle: f.libelle,
                montant: f.montant as number,
                auteur: 'Comptable',
                justificatif: f.justificatif ?? undefined,
                fournisseurId: f.fournisseurId || undefined,
              });
              notifier('Dépense enregistrée.');
              fermer();
            }}
          >
            Enregistrer
          </Bouton>
        </>
      }
    >
      <Formulaire>
        <Champ libelle="Catégorie">
          <Choix valeur={f.categorie} onChange={(categorie) => setF({ ...f, categorie })} options={CATEGORIES_DEPENSES.filter((c) => c !== 'Salaires (paie)').map((c) => ({ valeur: c, libelle: c }))} />
        </Champ>
        <Champ libelle="Date">
          <Texte type="date" valeur={f.date} onChange={(date) => setF({ ...f, date })} />
        </Champ>
        <Champ libelle="Libellé" large>
          <Texte valeur={f.libelle} onChange={(libelle) => setF({ ...f, libelle })} placeholder="Achat de craies" />
        </Champ>
        <Champ libelle="Fournisseur">
          <Choix valeur={f.fournisseurId} onChange={(fournisseurId) => setF({ ...f, fournisseurId })} vide="Aucun" options={fournisseurs.map((x) => ({ valeur: x.id, libelle: `${x.nom} (${x.categorie})` }))} />
        </Champ>
        <Champ libelle="Montant (FCFA)">
          <Nombre valeur={f.montant} onChange={(montant) => setF({ ...f, montant })} min={0} etape={500} />
        </Champ>
      </Formulaire>
      <Bouton variante="fantome" icone={Plus} onClick={() => ouvrirCreation(true)}>
        Nouveau fournisseur
      </Bouton>
      {budget && budget.plafond > 0 && apres > budget.plafond && (
        <p className="callout callout-attention">
          Budget « {f.categorie} » dépassé : {fcfa(apres)} pour un plafond de {fcfa(budget.plafond)}.
        </p>
      )}
      <Depot fichier={f.justificatif} onChange={(justificatif) => setF({ ...f, justificatif })} accepte="image/*,.pdf" texte="Justificatif (facture, reçu)" />
      {creation && <NouveauFournisseur fermer={fermerCreation} surCree={(fournisseurId) => setF((x) => ({ ...x, fournisseurId }))} />}
    </Dialogue>
  );
}

// 71. Rapprochement Mobile Money
const CONFIRMES = [
  ['MP261208.1043.A77213', 'REC-MM-2026-001371', 'Grâce Akakpo', 60_000],
  ['MP261208.0912.B11902', 'REC-MM-2026-001370', 'Fifamè Dansou', 35_000],
  ['MP261207.1730.C55120', 'REC-MM-2026-001368', 'Aïcha Soumanou', 40_000],
  ['MP261207.1102.D90314', 'REC-MM-2026-001366', 'Koffi Adjovi', 50_000],
] as const;
const INCONNUES = [
  ['MP261208.1520.X00412', '+229 01 96 44 12 08', 25_000, 'Référence élève absente'],
  ['MP261207.0844.X00398', '+229 01 61 30 77 21', 45_000, 'Numéro inconnu'],
  ['MP261206.1915.X00377', '+229 01 97 88 02 15', 10_000, 'Montant sans échéance'],
] as const;

export function RapprochementPage() {
  const [fichier, setFichier] = useState<string | null>(null);
  const [operateur, setOperateur] = useState('MTN MoMo');
  const [fait, setFait] = useState(false);
  return (
    <>
      <PageHeader titre="Rapprochement Mobile Money" sousTitre="Comparer le relevé de l’opérateur avec les reçus émis" />
      <Card titre="Relevé de l’opérateur">
        <Formulaire>
          <Champ libelle="Opérateur">
            <Choix valeur={operateur} onChange={setOperateur} options={['MTN MoMo', 'Moov Money', 'Celtiis Cash'].map((o) => ({ valeur: o, libelle: o }))} />
          </Champ>
        </Formulaire>
        <div className="mt">
          <Depot fichier={fichier} onChange={setFichier} accepte=".csv,.xlsx" texte="Déposez le relevé (CSV ou Excel)" />
        </div>
        <div className="wizard-actions">
          <Bouton variante="primaire" icone={FileUp} desactive={!fichier} onClick={() => setFait(true)}>
            Rapprocher
          </Bouton>
        </div>
      </Card>
      {fait && (
        <div className="grid grid-2 mt">
          <Card titre={`Paiements confirmés (${CONFIRMES.length})`}>
            <Tableau
              lignes={[...CONFIRMES]}
              colonnes={[
                { cle: 't', libelle: 'Transaction', rendu: (l) => <code>{l[0]}</code> },
                { cle: 'r', libelle: 'Reçu', rendu: (l) => <code>{l[1]}</code> },
                { cle: 'e', libelle: 'Élève', rendu: (l) => l[2] },
                { cle: 'm', libelle: 'Montant', align: 'droite', rendu: (l) => fcfa(l[3]) },
              ]}
            />
          </Card>
          <Card titre={`Transactions inconnues (${INCONNUES.length})`} sousTitre="Reçues par l’opérateur sans reçu correspondant">
            <Tableau
              lignes={[...INCONNUES]}
              colonnes={[
                { cle: 't', libelle: 'Transaction', rendu: (l) => <code>{l[0]}</code> },
                { cle: 'n', libelle: 'Payeur', rendu: (l) => l[1] },
                { cle: 'm', libelle: 'Montant', align: 'droite', rendu: (l) => fcfa(l[2]) },
                { cle: 'p', libelle: 'Problème', rendu: (l) => <Badge ton="serieux">{l[3]}</Badge> },
              ]}
            />
          </Card>
        </div>
      )}
    </>
  );
}

// Finance (fondateur, directeur) : vue d'ensemble en onglets
export function FinancePage() {
  const [onglet, setOnglet] = useState<'impayes' | 'depenses' | 'budgets' | 'grilles' | 'journal'>('impayes');
  return (
    <>
      <PageHeader titre="Finance" sousTitre="Année 2026-2027" />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'impayes', libelle: 'Impayés' },
          { valeur: 'depenses', libelle: 'Dépenses' },
          { valeur: 'budgets', libelle: 'Budgets' },
          { valeur: 'grilles', libelle: 'Grilles tarifaires' },
          { valeur: 'journal', libelle: 'Journal de caisse' },
        ]}
      />
      {onglet === 'impayes' && <ImpayesVue base="/finance/impayes" />}
      {onglet === 'depenses' && <DepensesVue />}
      {onglet === 'budgets' && <BudgetsVue />}
      {onglet === 'grilles' && <GrillesVue base="/finance/grilles" />}
      {onglet === 'journal' && <JournalVue base="/finance/recu" />}
    </>
  );
}

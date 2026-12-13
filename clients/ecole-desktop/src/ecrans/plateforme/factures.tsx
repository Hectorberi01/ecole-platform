import { useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { FileMinus, Plus, Printer, Receipt, SearchX, Send, Trash2, Wallet } from 'lucide-react';
import { Confirmation, Dialogue, useOuverture } from '../../components/dialogue';
import { Feuille } from '../../components/document';
import { Champ, Choix, Formulaire, Nombre, Texte, Zone } from '../../components/formulaire';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Grille, Infos, PageHeader, StatTile, Tableau, Vide, type Ton } from '../../components/ui';
import { AUJOURDHUI, dateCourte, entier, enLettres, fcfa } from '../../domain/format';
import {
  actionsPlateforme,
  LIBELLE_REGLEMENT,
  montantFacture,
  plateforme,
  resteDu,
  statutFacture,
  totalAvoirs,
  totalPaye,
  type EcoleCliente,
  type FactureSaas,
  type LigneFacture,
  type ModeReglement,
  type StatutFactureSaas,
} from '../../demo/plateforme';
import { useStore } from '../../demo/store';

export const STATUT_FACTURE: Record<StatutFactureSaas, { ton: Ton; libelle: string }> = {
  brouillon: { ton: 'neutre', libelle: 'Brouillon' },
  emise: { ton: 'info', libelle: 'Émise' },
  partielle: { ton: 'attention', libelle: 'Partiellement payée' },
  'en-retard': { ton: 'critique', libelle: 'En retard' },
  soldee: { ton: 'bon', libelle: 'Soldée' },
};

export function StatutFacture({ f }: { f: FactureSaas }) {
  const s = STATUT_FACTURE[statutFacture(f)];
  return <Badge ton={s.ton}>{s.libelle}</Badge>;
}

const numeroAffiche = (f: FactureSaas) => (f.etat === 'brouillon' ? 'Brouillon' : f.numero);

// 160. Factures SaaS
export function FacturesSaasPage() {
  const pf = useStore(plateforme);
  const naviguer = useNavigate();
  const [emission, ouvrirEmission, fermerEmission] = useOuverture();
  const nom = (id: string) => pf.ecoles.find((e) => e.id === id)?.nom ?? id;
  const emises = pf.factures.filter((f) => f.etat === 'emise');
  const brouillons = pf.factures.filter((f) => f.etat === 'brouillon');
  const aPreparer = pf.ecoles.filter((e) => e.statut === 'active' && !pf.factures.some((f) => f.ecoleId === e.id && f.periode === 'Janvier 2027')).length;
  const enRetard = emises.filter((f) => statutFacture(f) === 'en-retard');
  return (
    <>
      <PageHeader
        titre="Factures SaaS"
        actions={
          <>
            <Bouton
              icone={Plus}
              desactive={aPreparer === 0}
              titre={aPreparer === 0 ? 'Toutes les écoles actives ont leur facture de janvier' : undefined}
              onClick={() => {
                const n = actionsPlateforme.preparerFactures();
                notifier(`${n} brouillon${n > 1 ? 's' : ''} de janvier 2027 préparé${n > 1 ? 's' : ''} : vérifiez-les puis émettez.`);
              }}
            >
              Préparer les factures de janvier
            </Bouton>
            <Bouton variante="primaire" icone={Receipt} desactive={brouillons.length === 0} onClick={() => ouvrirEmission(true)}>
              Émettre les factures{brouillons.length ? ` (${brouillons.length})` : ''}
            </Bouton>
          </>
        }
      />
      <Grille colonnes={3}>
        <StatTile libelle="Facturé (décembre)" valeur={entier(emises.filter((f) => f.periode === 'Décembre 2026').reduce((s, f) => s + montantFacture(f), 0))} unite="FCFA" />
        <StatTile libelle="Restant à encaisser" valeur={entier(emises.reduce((s, f) => s + resteDu(f), 0))} unite="FCFA" detail="factures émises, avoirs déduits" />
        <StatTile
          libelle="En retard"
          valeur={entier(enRetard.length)}
          detail={enRetard.length ? `${fcfa(enRetard.reduce((s, f) => s + resteDu(f), 0))} dus` : undefined}
          statut={enRetard.length ? { ton: 'critique', texte: 'Relancer' } : { ton: 'bon', texte: 'Aucune' }}
        />
      </Grille>
      <Card className="mt">
        <TableauDonnees
          lignes={pf.factures}
          cle={(f) => f.numero}
          recherche={(f) => `${f.numero} ${nom(f.ecoleId)}`}
          placeholder="Numéro ou école"
          filtres={[{ libelle: 'Statut', options: (Object.keys(STATUT_FACTURE) as StatutFactureSaas[]).map((v) => ({ valeur: v, libelle: STATUT_FACTURE[v].libelle })), garde: (f, v) => statutFacture(f) === v }]}
          parPage={12}
          onLigne={(f) => naviguer(`/factures-saas/${f.numero}`)}
          colonnes={[
            { cle: 'n', libelle: 'Numéro', rendu: (f) => (f.etat === 'brouillon' ? <span className="muted">Brouillon</span> : <code>{f.numero}</code>) },
            { cle: 'e', libelle: 'École', rendu: (f) => <strong>{nom(f.ecoleId)}</strong> },
            { cle: 'p', libelle: 'Période', rendu: (f) => f.periode },
            { cle: 'm', libelle: 'Montant', align: 'droite', rendu: (f) => fcfa(montantFacture(f)) },
            { cle: 'r', libelle: 'Reste dû', align: 'droite', rendu: (f) => (f.etat === 'brouillon' ? '—' : fcfa(resteDu(f))) },
            { cle: 'd', libelle: 'Échéance', rendu: (f) => dateCourte(f.echeance) },
            { cle: 's', libelle: 'Statut', rendu: (f) => <StatutFacture f={f} /> },
          ]}
        />
      </Card>
      {emission && (
        <Confirmation
          titre={`Émettre ${brouillons.length} facture${brouillons.length > 1 ? 's' : ''} ?`}
          message={`Total : ${fcfa(brouillons.reduce((s, f) => s + montantFacture(f), 0))}.`}
          consequences={['Chaque facture reçoit son numéro définitif et devient visible de l’école.', 'Une facture émise ne se modifie plus : une erreur se corrige par un avoir.']}
          libelleAction="Émettre"
          fermer={fermerEmission}
          confirmer={() => {
            const n = actionsPlateforme.emettreBrouillons();
            notifier(`${n} facture${n > 1 ? 's' : ''} émise${n > 1 ? 's' : ''}.`);
          }}
        />
      )}
    </>
  );
}

// 183. Détail d'une facture SaaS
export function FactureSaasPage() {
  const { numero } = useParams();
  const pf = useStore(plateforme);
  const naviguer = useNavigate();
  const [paiement, ouvrirPaiement, fermerPaiement] = useOuverture();
  const [avoir, ouvrirAvoir, fermerAvoir] = useOuverture();
  const [emission, ouvrirEmission, fermerEmission] = useOuverture();
  const [suppression, ouvrirSuppression, fermerSuppression] = useOuverture();
  const f = pf.factures.find((x) => x.numero === numero);
  const ecole = pf.ecoles.find((e) => e.id === f?.ecoleId);
  if (!f || !ecole) return <Vide icone={SearchX} titre="Facture introuvable" action={<Bouton onClick={() => naviguer('/factures-saas')}>Retour aux factures</Bouton>} />;
  const reste = resteDu(f);
  const brouillon = f.etat === 'brouillon';
  return (
    <>
      <PageHeader
        titre={brouillon ? `Brouillon — ${ecole.nom}` : `Facture ${f.numero}`}
        sousTitre={`${ecole.nom} · ${f.periode}`}
        retour="/factures-saas"
        actions={
          brouillon ? (
            <>
              <Bouton variante="fantome" icone={Trash2} onClick={() => ouvrirSuppression(true)}>
                Supprimer le brouillon
              </Bouton>
              <Bouton variante="primaire" icone={Send} desactive={montantFacture(f) <= 0} onClick={() => ouvrirEmission(true)}>
                Émettre
              </Bouton>
            </>
          ) : (
            <>
              <Bouton icone={Printer} onClick={() => window.print()}>
                Imprimer
              </Bouton>
              {reste > 0 && (
                <>
                  <Bouton icone={FileMinus} onClick={() => ouvrirAvoir(true)}>
                    Émettre un avoir
                  </Bouton>
                  <Bouton variante="primaire" icone={Wallet} onClick={() => ouvrirPaiement(true)}>
                    Enregistrer un paiement
                  </Bouton>
                </>
              )}
            </>
          )
        }
      />
      <div className="grid grid-main">
        <Card titre="Lignes" sousTitre={brouillon ? 'Modifiables tant que la facture n’est pas émise' : 'Figées depuis l’émission'}>
          {brouillon ? <EditionLignes f={f} /> : <TableauLignes lignes={f.lignes} />}
        </Card>
        <Card titre="Situation" action={<StatutFacture f={f} />}>
          <Infos
            lignes={[
              ['Montant', fcfa(montantFacture(f))],
              ['Paiements reçus', fcfa(totalPaye(f))],
              ['Avoirs', fcfa(totalAvoirs(f))],
              ['Reste dû', <strong key="r">{fcfa(brouillon ? montantFacture(f) : reste)}</strong>],
              ['Échéance', dateCourte(f.echeance)],
              ['Émise le', f.emiseLe ? dateCourte(f.emiseLe) : 'Pas encore émise'],
            ]}
          />
        </Card>
      </div>
      {!brouillon && (
        <div className="grid grid-2 mt">
          <Card titre="Paiements">
            <Tableau
              lignes={f.paiements}
              vide="Aucun paiement reçu."
              colonnes={[
                { cle: 'd', libelle: 'Date', rendu: (p) => dateCourte(p.date) },
                { cle: 'm', libelle: 'Mode', rendu: (p) => LIBELLE_REGLEMENT[p.mode] },
                { cle: 'r', libelle: 'Référence', rendu: (p) => <code>{p.reference}</code> },
                { cle: 'v', libelle: 'Montant', align: 'droite', rendu: (p) => fcfa(p.montant) },
              ]}
            />
          </Card>
          <Card titre="Avoirs">
            <Tableau
              lignes={f.avoirs}
              vide="Aucun avoir."
              colonnes={[
                { cle: 'n', libelle: 'Numéro', rendu: (a) => <code>{a.numero}</code> },
                { cle: 'd', libelle: 'Date', rendu: (a) => dateCourte(a.date) },
                { cle: 'o', libelle: 'Motif', rendu: (a) => <span className="small">{a.motif}</span> },
                { cle: 'v', libelle: 'Montant', align: 'droite', rendu: (a) => fcfa(a.montant) },
              ]}
            />
          </Card>
        </div>
      )}
      <Card titre="Aperçu" className="mt">
        <DocumentFacture f={f} ecole={ecole} />
      </Card>
      {paiement && <EnregistrerPaiement f={f} fermer={fermerPaiement} />}
      {avoir && <EmettreAvoir f={f} fermer={fermerAvoir} />}
      {emission && (
        <Confirmation
          titre="Émettre la facture ?"
          message={`${ecole.nom} · ${f.periode} : ${fcfa(montantFacture(f))}.`}
          consequences={['Elle reçoit son numéro définitif et devient visible de l’école.', 'Elle ne se modifie plus : une erreur se corrige par un avoir.']}
          libelleAction="Émettre"
          fermer={fermerEmission}
          confirmer={() => {
            const n = actionsPlateforme.emettre(f.numero);
            notifier(`Facture ${n} émise.`);
            naviguer(`/factures-saas/${n}`, { replace: true });
          }}
        />
      )}
      {suppression && (
        <Confirmation
          titre="Supprimer ce brouillon ?"
          message="Il n’a jamais été émis : il disparaît sans laisser de trace comptable."
          libelleAction="Supprimer"
          danger
          fermer={fermerSuppression}
          confirmer={() => {
            actionsPlateforme.supprimerBrouillon(f.numero);
            notifier('Brouillon supprimé.', 'info');
            naviguer('/factures-saas');
          }}
        />
      )}
    </>
  );
}

function TableauLignes({ lignes }: { lignes: LigneFacture[] }) {
  return (
    <Tableau
      lignes={lignes}
      colonnes={[
        { cle: 'l', libelle: 'Désignation', rendu: (l) => l.libelle },
        { cle: 'q', libelle: 'Quantité', align: 'droite', rendu: (l) => entier(l.quantite) },
        { cle: 'p', libelle: 'Prix unitaire', align: 'droite', rendu: (l) => fcfa(l.prixUnitaire) },
        { cle: 'm', libelle: 'Montant', align: 'droite', rendu: (l) => fcfa(l.quantite * l.prixUnitaire) },
      ]}
    />
  );
}

function EditionLignes({ f }: { f: FactureSaas }) {
  const [lignes, setLignes] = useState<Array<{ libelle: string; quantite: number | ''; prixUnitaire: number | '' }>>(f.lignes);
  const maj = (i: number, l: Partial<(typeof lignes)[number]>) => setLignes(lignes.map((x, j) => (j === i ? { ...x, ...l } : x)));
  const valides = lignes.every((l) => l.libelle.trim().length >= 3 && typeof l.quantite === 'number' && l.quantite > 0 && typeof l.prixUnitaire === 'number' && l.prixUnitaire >= 0);
  const modifie = JSON.stringify(lignes) !== JSON.stringify(f.lignes);
  const total = lignes.reduce((s, l) => s + (Number(l.quantite) || 0) * (Number(l.prixUnitaire) || 0), 0);
  return (
    <>
      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Désignation</th>
              <th className="num">Quantité</th>
              <th className="num">Prix unitaire</th>
              <th className="num">Montant</th>
              <th aria-label="Actions" />
            </tr>
          </thead>
          <tbody>
            {lignes.map((l, i) => (
              <tr key={i}>
                <td>
                  <input className="input" aria-label={`Désignation ligne ${i + 1}`} value={l.libelle} onChange={(e) => maj(i, { libelle: e.target.value })} />
                </td>
                <td className="num">
                  <Nombre valeur={l.quantite} onChange={(v) => maj(i, { quantite: v })} min={1} />
                </td>
                <td className="num">
                  <Nombre valeur={l.prixUnitaire} onChange={(v) => maj(i, { prixUnitaire: v })} min={0} />
                </td>
                <td className="num">{fcfa((Number(l.quantite) || 0) * (Number(l.prixUnitaire) || 0))}</td>
                <td>
                  <Bouton variante="fantome" icone={Trash2} desactive={lignes.length === 1} titre="Supprimer la ligne" onClick={() => setLignes(lignes.filter((_, j) => j !== i))}>
                    {''}
                  </Bouton>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <div className="row-actions mt">
        <Bouton icone={Plus} onClick={() => setLignes([...lignes, { libelle: '', quantite: 1, prixUnitaire: '' }])}>
          Ajouter une ligne
        </Bouton>
        <span className="muted small">Total : {fcfa(total)}</span>
        <Bouton
          variante="primaire"
          desactive={!modifie || !valides}
          titre={!valides ? 'Chaque ligne demande une désignation, une quantité et un prix' : undefined}
          onClick={() => {
            actionsPlateforme.majLignes(
              f.numero,
              lignes.map((l) => ({ libelle: l.libelle.trim(), quantite: Number(l.quantite), prixUnitaire: Number(l.prixUnitaire) })),
            );
            notifier('Lignes enregistrées.');
          }}
        >
          Enregistrer les lignes
        </Bouton>
      </div>
    </>
  );
}

function EnregistrerPaiement({ f, fermer }: { f: FactureSaas; fermer: () => void }) {
  const reste = resteDu(f);
  const [montant, setMontant] = useState<number | ''>(reste);
  const [date, setDate] = useState(AUJOURDHUI);
  const [mode, setMode] = useState<ModeReglement>('virement');
  const [reference, setReference] = useState('');
  const erreurMontant = montant === '' || montant <= 0 ? 'Montant requis.' : montant > reste ? `Au plus ${fcfa(reste)} (reste dû).` : undefined;
  const erreurDate = date > AUJOURDHUI ? 'Date future impossible.' : undefined;
  const valide = !erreurMontant && !erreurDate && !!date && reference.trim().length >= 3;
  return (
    <Dialogue
      titre="Enregistrer un paiement"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!valide}
            onClick={() => {
              actionsPlateforme.enregistrerPaiement(f.numero, { montant: Number(montant), date, mode, reference: reference.trim() });
              notifier(Number(montant) === reste ? 'Paiement enregistré : facture soldée.' : `Paiement enregistré. Reste dû : ${fcfa(reste - Number(montant))}.`);
              fermer();
            }}
          >
            Enregistrer
          </Bouton>
        </>
      }
    >
      <p className="muted small">
        {f.numero} · reste dû {fcfa(reste)}. Un paiement partiel est accepté.
      </p>
      <Formulaire>
        <Champ libelle="Montant (FCFA)" erreur={erreurMontant}>
          <Nombre valeur={montant} onChange={setMontant} min={1} max={reste} />
        </Champ>
        <Champ libelle="Date de réception" erreur={erreurDate}>
          <Texte type="date" valeur={date} onChange={setDate} />
        </Champ>
        <Champ libelle="Mode">
          <Choix valeur={mode} onChange={setMode} options={(Object.keys(LIBELLE_REGLEMENT) as ModeReglement[]).map((m) => ({ valeur: m, libelle: LIBELLE_REGLEMENT[m] }))} />
        </Champ>
        <Champ libelle="Référence" aide="Numéro de virement, de transaction ou de chèque">
          <Texte valeur={reference} onChange={setReference} />
        </Champ>
      </Formulaire>
    </Dialogue>
  );
}

function EmettreAvoir({ f, fermer }: { f: FactureSaas; fermer: () => void }) {
  const reste = resteDu(f);
  const [montant, setMontant] = useState<number | ''>('');
  const [motif, setMotif] = useState('');
  const erreurMontant = montant !== '' && (montant <= 0 || montant > reste) ? `Entre 1 et ${fcfa(reste)} (reste dû).` : undefined;
  const valide = montant !== '' && !erreurMontant && motif.trim().length >= 10;
  return (
    <Dialogue
      titre="Émettre un avoir"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!valide}
            onClick={() => {
              const n = actionsPlateforme.emettreAvoir(f.numero, Number(montant), motif.trim());
              notifier(`Avoir ${n} émis : ${fcfa(Number(montant))} déduits.`);
              fermer();
            }}
          >
            Émettre l’avoir
          </Bouton>
        </>
      }
    >
      <p className="muted small">L’avoir réduit le reste dû de {f.numero} ({fcfa(reste)}). Il est numéroté et ne s’annule pas.</p>
      <Champ libelle="Montant (FCFA)" erreur={erreurMontant}>
        <Nombre valeur={montant} onChange={setMontant} min={1} max={reste} />
      </Champ>
      <Champ libelle="Motif (obligatoire)" aide="10 caractères au moins ; il figure sur l’avoir.">
        <Zone valeur={motif} onChange={setMotif} />
      </Champ>
    </Dialogue>
  );
}

/** Facture imprimable : émise par la plateforme, adressée à l'école. */
export function DocumentFacture({ f, ecole }: { f: FactureSaas; ecole: EcoleCliente }) {
  const montant = montantFacture(f);
  return (
    <Feuille>
      <div className="paper-head">
        <span className="paper-logo">
          <Receipt size={22} aria-hidden />
        </span>
        <div>
          <strong>HBA Tech et Trade</strong>
          <div className="small">Plateforme École · Bénin</div>
        </div>
        <div className="facture-numero">
          <strong>{f.etat === 'brouillon' ? 'BROUILLON' : 'FACTURE'}</strong>
          <div className="small">{numeroAffiche(f)}</div>
        </div>
      </div>
      <div className="facture-parties">
        <div>
          <div className="small">Facturé à</div>
          <strong>{ecole.nom}</strong>
          <div>{ecole.ville}</div>
          <div>{ecole.contact}</div>
        </div>
        <div>
          <div>Période : {f.periode}</div>
          <div>Émise le : {f.emiseLe ? dateCourte(f.emiseLe) : '—'}</div>
          <div>Échéance : {dateCourte(f.echeance)}</div>
        </div>
      </div>
      <table>
        <thead>
          <tr>
            <th>Désignation</th>
            <th className="num">Qté</th>
            <th className="num">Prix unitaire</th>
            <th className="num">Montant</th>
          </tr>
        </thead>
        <tbody>
          {f.lignes.map((l, i) => (
            <tr key={i}>
              <td>{l.libelle}</td>
              <td className="num">{entier(l.quantite)}</td>
              <td className="num">{fcfa(l.prixUnitaire)}</td>
              <td className="num">{fcfa(l.quantite * l.prixUnitaire)}</td>
            </tr>
          ))}
        </tbody>
        <tfoot>
          <tr>
            <th colSpan={3}>Total</th>
            <th className="num">{fcfa(montant)}</th>
          </tr>
          {f.avoirs.map((a) => (
            <tr key={a.numero}>
              <td colSpan={3}>
                Avoir {a.numero} du {dateCourte(a.date)}
              </td>
              <td className="num">− {fcfa(a.montant)}</td>
            </tr>
          ))}
          {totalPaye(f) > 0 && (
            <tr>
              <td colSpan={3}>Paiements reçus</td>
              <td className="num">− {fcfa(totalPaye(f))}</td>
            </tr>
          )}
          <tr>
            <th colSpan={3}>Reste dû</th>
            <th className="num">{fcfa(resteDu(f))}</th>
          </tr>
        </tfoot>
      </table>
      <p className="small mt">Arrêtée à la somme de {enLettres(montant)} francs CFA.</p>
    </Feuille>
  );
}

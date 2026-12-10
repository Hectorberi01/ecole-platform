import { useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { Plus, Save, Send, SearchX, Trash2 } from 'lucide-react';
import { Confirmation, useOuverture } from '../../components/dialogue';
import { Case, Champ, Nombre, Texte } from '../../components/formulaire';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, PageHeader, Vide } from '../../components/ui';
import { fcfa } from '../../domain/format';
import { actionsFinance, finance, type Grille } from '../../demo/finance';
import { useStore } from '../../demo/store';

const total = (g: Grille) => g.lignes.filter((l) => l.obligatoire).reduce((s, l) => s + l.montant, 0);

// 57. Grilles tarifaires
export function GrillesVue({ base }: { base: string }) {
  const { grilles } = useStore(finance);
  const naviguer = useNavigate();
  return (
    <Card>
      <TableauDonnees
        lignes={grilles}
        cle={(g) => g.id}
        onLigne={(g) => naviguer(`${base}/${g.id}`)}
        colonnes={[
          { cle: 'lib', libelle: 'Grille', rendu: (g) => <strong>{g.libelle}</strong> },
          { cle: 'niv', libelle: 'Niveaux', rendu: (g) => g.niveaux.join(', ') },
          { cle: 'tot', libelle: 'Total annuel obligatoire', align: 'droite', rendu: (g) => fcfa(total(g)) },
          { cle: 'statut', libelle: 'Statut', rendu: (g) => (g.statut === 'publiee' ? <Badge ton="bon">Publiée</Badge> : <Badge ton="attention">Brouillon</Badge>) },
        ]}
      />
    </Card>
  );
}

export function GrillesPage() {
  return (
    <>
      <PageHeader titre="Grilles tarifaires" sousTitre="Année 2026-2027" actions={<Bouton variante="primaire" icone={Plus}>Nouvelle grille</Bouton>} />
      <GrillesVue base="/grilles" />
    </>
  );
}

// 58. Éditer une grille
export function GrillePage({ retour }: { retour: string }) {
  const { id } = useParams();
  const { grilles } = useStore(finance);
  const source = grilles.find((g) => g.id === id);
  const [g, setG] = useState<Grille | undefined>(source);
  const [publication, ouvrirPublication, fermerPublication] = useOuverture();
  if (!g || !source) return <Vide icone={SearchX} titre="Grille introuvable" />;
  const lecture = source.statut === 'publiee';
  const majLigne = (i: number, champ: 'libelle' | 'montant' | 'echeance' | 'obligatoire', v: string | number | boolean) =>
    setG({ ...g, lignes: g.lignes.map((l, j) => (j === i ? { ...l, [champ]: v } : l)) });
  return (
    <>
      <PageHeader
        titre={g.libelle}
        sousTitre={`Niveaux : ${g.niveaux.join(', ')}`}
        retour={retour}
        actions={
          lecture ? (
            <Badge ton="bon">Publiée — lecture seule</Badge>
          ) : (
            <>
              <Bouton
                icone={Save}
                onClick={() => {
                  actionsFinance.enregistrerGrille(g);
                  notifier('Brouillon enregistré.');
                }}
              >
                Enregistrer
              </Bouton>
              <Bouton variante="primaire" icone={Send} onClick={() => ouvrirPublication(true)}>
                Publier
              </Bouton>
            </>
          )
        }
      />
      <Card titre="Lignes de frais">
        <table>
          <thead>
            <tr>
              <th>Libellé</th>
              <th>Échéance</th>
              <th className="num">Montant (FCFA)</th>
              <th>Obligatoire</th>
              <th />
            </tr>
          </thead>
          <tbody>
            {g.lignes.map((l, i) => (
              <tr key={i}>
                <td>{lecture ? l.libelle : <Texte valeur={l.libelle} onChange={(v) => majLigne(i, 'libelle', v)} />}</td>
                <td>{lecture ? l.echeance.split('-').reverse().join('/') : <Texte type="date" valeur={l.echeance} onChange={(v) => majLigne(i, 'echeance', v)} />}</td>
                <td className="num">{lecture ? fcfa(l.montant) : <Nombre valeur={l.montant} onChange={(v) => majLigne(i, 'montant', Number(v) || 0)} etape={1000} />}</td>
                <td>{lecture ? (l.obligatoire ? 'Oui' : 'Facultatif') : <Case coche={l.obligatoire} onChange={(v) => majLigne(i, 'obligatoire', v)}>Oui</Case>}</td>
                <td>
                  {!lecture && (
                    <button className="icon-btn" aria-label="Supprimer la ligne" onClick={() => setG({ ...g, lignes: g.lignes.filter((_, j) => j !== i) })}>
                      <Trash2 size={16} />
                    </button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        {!lecture && (
          <div className="mt">
            <Bouton icone={Plus} onClick={() => setG({ ...g, lignes: [...g.lignes, { libelle: 'Nouveau frais', montant: 0, echeance: '2027-09-14', obligatoire: false }] })}>
              Ajouter une ligne
            </Bouton>
          </div>
        )}
        <p className="mt">
          <strong>Total annuel obligatoire : {fcfa(total(g))}</strong>
        </p>
      </Card>
      <Card titre="Réductions automatiques">
        <div className="form form-3">
          {(
            [
              ['fratrie', 'Fratrie (à partir du 2e enfant)'],
              ['personnel', 'Enfant du personnel'],
              ['bourse', 'Bourse'],
            ] as const
          ).map(([k, lib]) => (
            <Champ key={k} libelle={`${lib} (%)`}>
              {lecture ? <div className="readonly-field">{g.reductions[k]} %</div> : <Nombre valeur={g.reductions[k]} min={0} max={100} onChange={(v) => setG({ ...g, reductions: { ...g.reductions, [k]: Number(v) || 0 } })} />}
            </Champ>
          ))}
        </div>
      </Card>
      {publication && (
        <Confirmation
          titre="Publier la grille"
          message="Une fois publiée, la grille génère les échéanciers des élèves et n’est plus modifiable."
          libelleAction="Publier"
          fermer={fermerPublication}
          confirmer={() => {
            actionsFinance.publierGrille(g);
            notifier('Grille publiée.');
          }}
        />
      )}
    </>
  );
}

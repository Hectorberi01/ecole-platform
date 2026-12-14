import { useState } from 'react';
import { MODE_DEMO } from '../../api/client';
import { reussir } from '../../api/http/executer';
import { facultatifsFactures, financeHttp } from '../../api/http/synchro/finance';
import { Dialogue } from '../../components/dialogue';
import { Case } from '../../components/formulaire';
import { notifier } from '../../components/toast';
import { Badge, Bouton } from '../../components/ui';
import { dateCourte, fcfa } from '../../domain/format';
import {
  actionsFinance,
  echeancier,
  finance,
  fraisFacultatifs,
  grilleDe,
  LIBELLE_REDUCTION,
  reductionRetenue,
  type Grille,
  type MotifReduction,
  type Reduction,
} from '../../demo/finance';
import { scolarite, type Eleve } from '../../demo/scolarite';

// 166. Frais de l'année à l'inscription : frais facultatifs et réduction la plus forte
export function FraisInscription({
  grille,
  choisis,
  onChoisis,
  motifs,
  onMotifs,
  existantes,
}: {
  grille: Grille;
  choisis: string[];
  onChoisis: (v: string[]) => void;
  motifs: MotifReduction[];
  onMotifs: (v: MotifReduction[]) => void;
  existantes: Reduction[];
}) {
  const obligatoires = grille.lignes.filter((l) => l.obligatoire);
  const facultatifs = fraisFacultatifs(grille);
  const retenue = existantes.length ? null : reductionRetenue(grille, motifs);
  const brut = obligatoires.reduce((t, l) => t + l.montant, 0) + facultatifs.filter((l) => choisis.includes(l.libelle)).reduce((t, l) => t + l.montant, 0);
  const dejaAccorde = existantes.reduce((t, r) => t + r.montant, 0);
  const net = brut - (retenue?.montant ?? 0) - dejaAccorde;
  return (
    <div className="stack frais-inscription">
      <p className="small muted">Grille « {grille.libelle} »</p>
      <ul className="list compact">
        {obligatoires.map((l) => (
          <li key={l.libelle}>
            <span>
              {l.libelle} <span className="muted small">· {dateCourte(l.echeance)}</span>
            </span>
            <strong className="nowrap">{fcfa(l.montant)}</strong>
          </li>
        ))}
      </ul>
      {facultatifs.length > 0 && (
        <>
          <h3 className="small-title">Frais facultatifs</h3>
          {facultatifs.map((l) => (
            <Case key={l.libelle} coche={choisis.includes(l.libelle)} onChange={(v) => onChoisis(v ? [...choisis, l.libelle] : choisis.filter((x) => x !== l.libelle))}>
              {l.libelle} — {fcfa(l.montant)}
            </Case>
          ))}
        </>
      )}
      <h3 className="small-title">Réductions</h3>
      {existantes.length > 0 ? (
        <p className="small">
          Déjà accordée : {existantes.map((r) => `${r.motif} (${fcfa(r.montant)})`).join(', ')}. Les réductions ne se cumulent pas.
        </p>
      ) : (
        <>
          {(Object.keys(LIBELLE_REDUCTION) as MotifReduction[]).map((m) => (
            <Case key={m} coche={motifs.includes(m)} onChange={(v) => onMotifs(v ? [...motifs, m] : motifs.filter((x) => x !== m))}>
              {LIBELLE_REDUCTION[m]} — {grille.reductions[m]} % de la scolarité
            </Case>
          ))}
          <p className="small muted">Non cumulables : seule la plus forte s’applique.</p>
        </>
      )}
      <div className="total-frais">
        <span>Total de l’année</span>
        <span>
          {retenue && (
            <>
              <s className="muted">{fcfa(brut)}</s>{' '}
            </>
          )}
          <strong>{fcfa(net)}</strong>
        </span>
      </div>
      {retenue && (
        <p className="small">
          <Badge ton="info">{LIBELLE_REDUCTION[retenue.motif]}</Badge> − {fcfa(retenue.montant)} retenue{motifs.length > 1 ? ', les autres ne s’appliquent pas' : ''}.
        </p>
      )}
    </div>
  );
}

export function grilleEleve(eleve: Eleve) {
  const niveau = scolarite.lire().classes.find((c) => c.id === eleve.classeId)?.niveau;
  return grilleDe(niveau);
}

// 166. Modifier les frais facultatifs d'un élève inscrit
export function ModifierFraisFacultatifs({ eleve, fermer }: { eleve: Eleve; fermer: () => void }) {
  const etat = finance.lire();
  const grille = grilleEleve(eleve);
  const [choisis, setChoisis] = useState<string[]>(() =>
    MODE_DEMO || !grille ? (etat.fraisChoisis[eleve.id] ?? []) : facultatifsFactures(eleve.id, fraisFacultatifs(grille).map((l) => l.libelle)),
  );
  if (!grille) return null;
  const avant = echeancier(eleve.id, etat).reduce((t, x) => t + x.montant, 0);
  const apres = echeancier(eleve.id, { ...etat, fraisChoisis: { ...etat.fraisChoisis, [eleve.id]: choisis } }).reduce((t, x) => t + x.montant, 0);
  return (
    <Dialogue
      titre={`Frais facultatifs — ${eleve.prenoms} ${eleve.nom}`}
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => financeHttp.choisirFrais(eleve.id, choisis), 'Frais facultatifs mis à jour, échéancier recalculé.').then((ok) => ok && fermer());
              actionsFinance.choisirFrais(eleve.id, choisis);
              notifier('Frais facultatifs mis à jour, échéancier recalculé.');
              fermer();
            }}
          >
            Enregistrer
          </Bouton>
        </>
      }
    >
      {fraisFacultatifs(grille).map((l) => (
        <Case key={l.libelle} coche={choisis.includes(l.libelle)} onChange={(v) => setChoisis(v ? [...choisis, l.libelle] : choisis.filter((x) => x !== l.libelle))}>
          {l.libelle} — {fcfa(l.montant)} <span className="muted small">(échéance {dateCourte(l.echeance)})</span>
        </Case>
      ))}
      {MODE_DEMO ? (
        <p className="small">
          Total de l’année : {fcfa(avant)} → <strong>{fcfa(apres)}</strong>
        </p>
      ) : (
        <p className="small muted">Un frais retiré garde ce qui est déjà payé ; un frais ajouté est facturé à partir d’aujourd’hui, réductions comprises.</p>
      )}
    </Dialogue>
  );
}

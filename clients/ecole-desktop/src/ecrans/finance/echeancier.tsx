import { useState } from 'react';
import { BadgePercent, ListChecks } from 'lucide-react';
import { Dialogue, useOuverture } from '../../components/dialogue';
import { Champ, Choix, Nombre } from '../../components/formulaire';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Grille, StatTile, Tableau, type Ton } from '../../components/ui';
import { dateCourte, entier, fcfa } from '../../domain/format';
import { MODE_DEMO } from '../../api/client';
import { reussir } from '../../api/http/executer';
import { facultatifsFactures, financeHttp, fraisDeLaLigne } from '../../api/http/synchro/finance';
import { actionsFinance, echeancier, finance, LIBELLE_MODE, soldeEleve, type Tranche } from '../../demo/finance';
import type { Eleve } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { grilleEleve, ModifierFraisFacultatifs } from './frais';

export const STATUT_TRANCHE: Record<Tranche['statut'], { ton: Ton; libelle: string }> = {
  'a-venir': { ton: 'neutre', libelle: 'À venir' },
  payee: { ton: 'bon', libelle: 'Payée' },
  'en-retard': { ton: 'critique', libelle: 'En retard' },
  annulee: { ton: 'neutre', libelle: 'Annulée' },
};

export function TableauTranches({ tranches }: { tranches: Tranche[] }) {
  return (
    <Tableau
      lignes={tranches}
      vide="Aucune grille tarifaire publiée pour ce niveau."
      colonnes={[
        { cle: 'lib', libelle: 'Tranche', rendu: (t) => <strong>{t.libelle}</strong> },
        { cle: 'ech', libelle: 'Échéance', rendu: (t) => dateCourte(t.echeance) },
        { cle: 'mont', libelle: 'Montant', align: 'droite', rendu: (t) => fcfa(t.montant) },
        { cle: 'paye', libelle: 'Payé', align: 'droite', rendu: (t) => fcfa(t.paye) },
        { cle: 'statut', libelle: 'Statut', rendu: (t) => <Badge ton={STATUT_TRANCHE[t.statut].ton}>{STATUT_TRANCHE[t.statut].libelle}</Badge> },
      ]}
    />
  );
}

// 59. Échéancier d'un élève (+ 60 réduction)
export function EcheancierEleve({ eleve }: { eleve: Eleve }) {
  const etat = useStore(finance);
  const [reduction, ouvrirReduction, fermerReduction] = useOuverture();
  const [frais, ouvrirFrais, fermerFrais] = useOuverture();
  const facultatifs = grilleEleve(eleve)?.lignes.filter((l) => !l.obligatoire) ?? [];
  const choisis = MODE_DEMO ? (etat.fraisChoisis[eleve.id] ?? []) : [...new Set(facultatifsFactures(eleve.id, facultatifs.map((l) => l.libelle)).map(fraisDeLaLigne))];
  const tranches = echeancier(eleve.id, etat);
  const solde = soldeEleve(eleve.id, etat);
  const recus = etat.recus.filter((r) => r.eleveId === eleve.id);
  const reductions = etat.reductions.filter((r) => r.eleveId === eleve.id);
  return (
    <div className="stack">
      <Grille colonnes={4}>
        <StatTile libelle="Total de l’année" valeur={entier(solde.total)} unite="FCFA" />
        <StatTile libelle="Total payé" valeur={entier(solde.paye)} unite="FCFA" />
        <StatTile libelle="Reste à payer" valeur={entier(solde.reste)} unite="FCFA" />
        <StatTile
          libelle="En retard"
          valeur={entier(solde.retard)}
          unite="FCFA"
          statut={solde.retard > 0 ? { ton: 'critique', texte: 'Échéance dépassée' } : { ton: 'bon', texte: 'À jour' }}
        />
      </Grille>
      <div className="section-head">
        <h3>Échéancier</h3>
        <div className="toolbar">
          {facultatifs.length > 0 && (
            <Bouton variante="fantome" icone={ListChecks} onClick={() => ouvrirFrais(true)}>
              Frais facultatifs
            </Bouton>
          )}
          <Bouton variante="fantome" icone={BadgePercent} onClick={() => ouvrirReduction(true)}>
            Accorder une réduction
          </Bouton>
        </div>
      </div>
      <TableauTranches tranches={tranches} />
      {facultatifs.length > 0 && (
        <p className="small muted">Frais facultatifs : {choisis.length ? choisis.join(' · ') : 'aucun'}</p>
      )}
      {reductions.length > 0 && (
        <p className="small muted">Réductions : {reductions.map((r) => `${fcfa(r.montant)} (${r.motif})`).join(' · ')}</p>
      )}
      <h3 className="small-title">Reçus</h3>
      <Tableau
        lignes={recus}
        vide="Aucun reçu cette année dans l’application (paiements antérieurs repris à l’ouverture)."
        colonnes={[
          { cle: 'n', libelle: 'Reçu', rendu: (r) => <code>{r.numero}</code> },
          { cle: 'd', libelle: 'Date', rendu: (r) => `${dateCourte(r.date)} ${r.heure}` },
          { cle: 'm', libelle: 'Mode', rendu: (r) => LIBELLE_MODE[r.mode] },
          { cle: 'mt', libelle: 'Montant', align: 'droite', rendu: (r) => (r.annule ? <s>{fcfa(r.montant)}</s> : fcfa(r.montant)) },
          { cle: 's', libelle: '', rendu: (r) => (r.annule ? <Badge ton="critique">Annulé</Badge> : null) },
        ]}
      />
      {reduction && <AccorderReduction eleve={eleve} fermer={fermerReduction} />}
      {frais && <ModifierFraisFacultatifs eleve={eleve} fermer={fermerFrais} />}
    </div>
  );
}

function AccorderReduction({ eleve, fermer }: { eleve: Eleve; fermer: () => void }) {
  const [montant, setMontant] = useState<number | ''>(15_000);
  const [motif, setMotif] = useState('Fratrie');
  const etat = finance.lire();
  const apres = typeof montant === 'number' && montant > 0 ? echeancier(eleve.id, { ...etat, reductions: [...etat.reductions, { eleveId: eleve.id, montant, motif }] }) : null;
  const totalAvant = soldeEleve(eleve.id).total;
  return (
    <Dialogue
      titre={`Réduction pour ${eleve.prenoms} ${eleve.nom}`}
      fermer={fermer}
      large
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!apres}
            onClick={() => {
              if (!MODE_DEMO) {
                void reussir(() => financeHttp.accorderReduction(eleve.id, montant as number, motif), 'Réduction accordée, échéancier recalculé.').then((ok) => ok && fermer());
                return;
              }
              actionsFinance.accorderReduction(eleve.id, montant as number, motif);
              notifier('Réduction accordée, échéancier recalculé.');
              fermer();
            }}
          >
            Accorder
          </Bouton>
        </>
      }
    >
      <div className="form form-2">
        <Champ libelle="Montant (FCFA)">
          <Nombre valeur={montant} onChange={setMontant} min={0} etape={1000} />
        </Champ>
        <Champ libelle="Motif">
          <Choix
            valeur={motif}
            onChange={setMotif}
            options={['Fratrie', 'Enfant du personnel', 'Bourse', 'Difficulté familiale', 'Geste commercial'].map((m) => ({ valeur: m, libelle: m }))}
          />
        </Champ>
      </div>
      {apres && (
        <>
          <h3 className="small-title">
            Aperçu : total {fcfa(totalAvant)} → {fcfa(apres.reduce((s, t) => s + t.montant, 0))}
          </h3>
          <TableauTranches tranches={apres} />
        </>
      )}
    </Dialogue>
  );
}

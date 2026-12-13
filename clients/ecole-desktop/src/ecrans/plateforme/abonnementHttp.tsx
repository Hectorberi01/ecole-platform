import { useEffect, useState } from 'react';
import { Loader2 } from 'lucide-react';
import { ErreurApi } from '../../api/http/erreurs';
import { passerelle } from '../../api/http/passerelle';
import { Card, Grille, PageHeader, StatTile, Vide, type Ton } from '../../components/ui';
import { dateCourte, entier, fcfa } from '../../domain/format';
import { useSession } from '../../session/SessionContext';

interface Consommation {
  statut: 'Prospect' | 'EnEssai' | 'Active' | 'Suspendue' | 'Resiliee';
  offre: string | null;
  prixParEleve: number | null;
  debutAbonnement: string | null;
  finAbonnement: string | null;
  elevesFactures: number;
  soldeSms: number;
  smsDuMois: number;
  resteDu: number;
}

const STATUTS: Record<Consommation['statut'], { texte: string; ton: Ton }> = {
  Prospect: { texte: 'Prospect', ton: 'neutre' },
  EnEssai: { texte: 'En essai', ton: 'attention' },
  Active: { texte: 'Active', ton: 'bon' },
  Suspendue: { texte: 'Suspendue', ton: 'critique' },
  Resiliee: { texte: 'Résiliée', ton: 'critique' },
};

/** Mode http : abonnement et consommation de l'école (GET /plateforme/v1/consommation). */
export function AbonnementHttp() {
  const { ecole } = useSession();
  const [donnees, setDonnees] = useState<Consommation | null>(null);
  const [erreur, setErreur] = useState<string | null>(null);

  useEffect(() => {
    setDonnees(null);
    setErreur(null);
    passerelle
      .get<Consommation>('/api/plateforme/v1/consommation')
      .then(setDonnees)
      .catch((e: unknown) => setErreur(e instanceof ErreurApi ? e.message : 'Passerelle injoignable.'));
  }, [ecole?.id]);

  return (
    <>
      <PageHeader titre="Abonnement" sousTitre={ecole?.nom} />
      {erreur ? (
        <p className="callout callout-critique">Abonnement indisponible : {erreur}</p>
      ) : !donnees ? (
        <Vide icone={Loader2} titre="Chargement de l’abonnement…" />
      ) : (
        <div className="stack">
          <Grille colonnes={4}>
            <StatTile
              libelle="Offre"
              valeur={donnees.offre ?? 'Aucune'}
              detail={donnees.prixParEleve !== null ? `${fcfa(donnees.prixParEleve)} par élève et par mois` : 'Pas d’abonnement en cours'}
              statut={STATUTS[donnees.statut]}
            />
            <StatTile libelle="Effectif facturé" valeur={entier(donnees.elevesFactures)} detail="élèves du dernier effectif facturé" />
            <StatTile libelle="Crédits SMS" valeur={entier(donnees.soldeSms)} detail={`${entier(donnees.smsDuMois)} SMS envoyés ce mois-ci`} />
            <StatTile libelle="Fin de l’abonnement" valeur={donnees.finAbonnement ? dateCourte(donnees.finAbonnement) : '—'} detail={donnees.debutAbonnement ? `depuis le ${dateCourte(donnees.debutAbonnement)}` : undefined} />
          </Grille>
          <Card titre="Reste à payer à la plateforme">
            <p>
              <strong>{fcfa(donnees.resteDu)}</strong> {donnees.resteDu > 0 ? 'sur les factures émises.' : ': aucune facture en attente.'}
            </p>
            <p className="small muted">Le détail des factures et les tickets de support arrivent avec les prochaines routes du service Plateforme.</p>
          </Card>
        </div>
      )}
    </>
  );
}

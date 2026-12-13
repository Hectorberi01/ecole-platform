import { Building2, LifeBuoy, Receipt, Users } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import type { StatutEcoleCliente, VueAdminPlateforme } from '../api/types';
import { Barres, Colonnes } from '../components/charts';
import { Confirmation, useOuverture } from '../components/dialogue';
import { notifier } from '../components/toast';
import { actionsPlateforme } from '../demo/plateforme';
import { Badge, Bouton, Card, Grille, Liste, PageHeader, StatTile, Tableau, type Ton } from '../components/ui';
import { axeCompact, entier, fcfa, montantCompact } from '../domain/format';
import { useSession } from '../session/SessionContext';
import { Charge } from './Charge';

const STATUTS: Record<StatutEcoleCliente, string> = {
  prospect: 'Prospect',
  essai: 'Essai',
  active: 'Active',
  suspendue: 'Suspendue',
  resiliee: 'Résiliée',
};

const PRIORITE: Record<string, Ton> = { haute: 'critique', normale: 'attention', basse: 'neutre' };

export function AccueilAdminPlateforme() {
  const { api } = useSession();
  const naviguer = useNavigate();
  const [activation, ouvrirActivation, fermerActivation] = useOuverture<{ ecoleId: string; ecole: string }>();
  return (
    <>
      <PageHeader
        titre="Vue d’ensemble"
        sousTitre="Plateforme École · toutes les écoles clientes"
        actions={
          <Bouton variante="primaire" icone={Building2} onClick={() => naviguer('/ecoles-clientes?action=nouvelle')}>
            Nouvelle école
          </Bouton>
        }
      />
      <Charge cle="admin" charger={() => api.vueAdminPlateforme()}>
        {(d: VueAdminPlateforme, recharger) => (
          <>
            <Grille colonnes={4}>
              <StatTile libelle="Écoles actives" icone={Building2} valeur={entier(d.ecolesParStatut.find((s) => s.statut === 'active')?.nombre ?? 0)} detail={`${d.ecolesParStatut.find((s) => s.statut === 'essai')?.nombre ?? 0} en essai`} />
              <StatTile libelle="Élèves facturés" icone={Users} valeur={entier(d.elevesFactures)} detail="effectif × prix par élève" />
              <StatTile libelle="Facturé ce mois" icone={Receipt} valeur={montantCompact(d.factureMois)} unite="FCFA" />
              <StatTile
                libelle="Factures en retard"
                icone={Receipt}
                valeur={entier(d.facturesEnRetard.montant)} unite="FCFA"
                detail={`${d.facturesEnRetard.nombre} factures`}
                statut={d.facturesEnRetard.nombre > 0 ? { ton: 'serieux', texte: 'Relancer' } : undefined}
              />
            </Grille>
            <div className="grid grid-2">
              <Card titre="Facturation SaaS par mois" sousTitre="FCFA">
                <Colonnes donnees={d.factureParMois} cleX="mois" libelleX="Mois" series={[{ cle: 'montant', libelle: 'Facturé' }]} format={fcfa} formatAxe={axeCompact} hauteur={232} />
              </Card>
              <Card titre="Écoles par statut">
                <Barres donnees={d.ecolesParStatut.map((s) => ({ statut: STATUTS[s.statut], nombre: s.nombre }))} cleX="statut" libelleX="Statut" series={[{ cle: 'nombre', libelle: 'Écoles' }]} format={entier} />
              </Card>
            </div>
            <div className="grid grid-main">
              <Card
                titre="Tickets ouverts"
                action={
                  <Bouton variante="fantome" icone={LifeBuoy} onClick={() => naviguer('/tickets')}>
                    Tous les tickets
                  </Bouton>
                }
              >
                <Tableau
                  lignes={d.ticketsOuverts}
                  colonnes={[
                    { cle: 'numero', libelle: 'N°', rendu: (l) => <code>{l.numero}</code> },
                    { cle: 'ecole', libelle: 'École', rendu: (l) => l.ecole },
                    { cle: 'sujet', libelle: 'Sujet', rendu: (l) => <strong>{l.sujet}</strong> },
                    { cle: 'priorite', libelle: 'Priorité', rendu: (l) => <Badge ton={PRIORITE[l.priorite]}>{l.priorite[0].toUpperCase() + l.priorite.slice(1)}</Badge> },
                    { cle: 'depuis', libelle: 'Ouvert depuis', align: 'droite', rendu: (l) => l.depuis },
                  ]}
                />
              </Card>
              <Card titre="Essais qui se terminent">
                <Liste>
                  {d.essaisFinissant.map((e) => (
                    <li key={e.ecole}>
                      <div>
                        <strong>{e.ecole}</strong>
                        <div className="small muted">
                          {e.ville} · fin le {e.finLe}
                        </div>
                      </div>
                      <Bouton onClick={() => ouvrirActivation({ ecoleId: e.ecoleId, ecole: e.ecole })}>Activer</Bouton>
                    </li>
                  ))}
                </Liste>
              </Card>
            </div>
            {activation && (
              <Confirmation
                titre={`Activer l’abonnement de ${activation.ecole} ?`}
                message="L’essai prend fin : l’école passe en abonnement payant jusqu’au 31/08/2027."
                consequences={['L’école sera incluse dans la prochaine émission des factures SaaS.']}
                libelleAction="Activer l’abonnement"
                fermer={fermerActivation}
                confirmer={() => {
                  actionsPlateforme.changerStatut(activation.ecoleId, 'active', '2027-08-31');
                  notifier(`Abonnement de ${activation.ecole} activé.`);
                  recharger();
                }}
              />
            )}
          </>
        )}
      </Charge>
    </>
  );
}

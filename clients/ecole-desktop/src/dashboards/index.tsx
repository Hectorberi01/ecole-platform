import type { ComponentType } from 'react';
import type { Role } from '../domain/roles';
import { AccueilAdminPlateforme } from './AdminPlateforme';
import { TableauIndicateurs } from './Indicateurs';
import { AccueilCaissier, AccueilCenseur, AccueilComptable, AccueilSecretaire } from './Personnel';
import { AccueilEleve, AccueilEnseignant, AccueilParent, AccueilSurveillant } from './Terrain';
import { AvecEnfants } from '../ecrans/famille';

/** Tableau de bord affiché à la racine de la coque, selon le rôle actif. */
export const TABLEAUX_DE_BORD: Record<Role, ComponentType> = {
  'admin-plateforme': AccueilAdminPlateforme,
  fondateur: () => <TableauIndicateurs consolidable />,
  directeur: () => <TableauIndicateurs consolidable={false} />,
  censeur: AccueilCenseur,
  secretaire: AccueilSecretaire,
  caissier: AccueilCaissier,
  comptable: AccueilComptable,
  enseignant: AccueilEnseignant,
  surveillant: AccueilSurveillant,
  parent: () => (
    <AvecEnfants>
      <AccueilParent />
    </AvecEnfants>
  ),
  eleve: () => (
    <AvecEnfants>
      <AccueilEleve />
    </AvecEnfants>
  ),
};

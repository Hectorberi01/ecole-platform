import { useCallback, useEffect, useState, useSyncExternalStore } from 'react';
import { auth, type Contexte } from '../api/http/authentification';
import { passerelle } from '../api/http/passerelle';
import type { Rattachement, Utilisateur } from '../api/types';
import { ROLES, type Role } from '../domain/roles';
import { PLATEFORME_ID, type Compte } from '../demo/comptes';

const estRole = (r: string): r is Role => r in ROLES;

/** Session réelle (mode http) : jeton d'Identité, écoles et rôles lus dans /moi/contextes. */
export function useSessionHttp() {
  const session = useSyncExternalStore(auth.abonner, auth.session);
  const [contextes, setContextes] = useState<Contexte[] | null>(null);
  const connecte = session !== null;

  const chargerContextes = useCallback(async () => {
    if (!auth.session()) return setContextes(null);
    try {
      setContextes(await passerelle.get<Contexte[]>('/api/identite/v1/moi/contextes'));
    } catch {
      setContextes([]);
    }
  }, []);

  useEffect(() => {
    void chargerContextes();
  }, [connecte, chargerContextes]);

  const identifiant = auth.identifiant();
  const rattachements: Rattachement[] = (contextes ?? []).map((c) => ({ ecole: { id: c.ecoleId, nom: c.ecole, ville: '' }, roles: c.roles.filter(estRole) }));
  if (session?.roles.includes('admin-plateforme')) {
    rattachements.unshift({ ecole: { id: PLATEFORME_ID, nom: 'Plateforme École', ville: 'HBA Tech et Trade' }, roles: ['admin-plateforme'] });
  }

  const utilisateur: Utilisateur | null = session && contextes ? { nom: identifiant?.nom ?? '', rattachements } : null;
  const compte: Compte | null = utilisateur
    ? {
        id: identifiant?.id ?? '',
        nom: utilisateur.nom,
        telephone: '',
        poste: '',
        statut: 'actif',
        rattachements: rattachements.map((r) => ({ ecoleId: r.ecole.id, roles: r.roles })),
        creePar: '',
        creeLe: '',
      }
    : null;

  return {
    session,
    utilisateur,
    compte,
    ecolesInactives: new Set((contextes ?? []).filter((c) => !c.ecoleActive).map((c) => c.ecoleId)),
    /** Le jeton porte l'école choisie : il est renouvelé quand l'école change. */
    async entrerDansEcole(ecoleId: string) {
      const cible = ecoleId === PLATEFORME_ID ? null : ecoleId;
      if (auth.session()?.ecoleId !== cible) await auth.renouveler(cible);
    },
    rechargerContextes: chargerContextes,
  };
}

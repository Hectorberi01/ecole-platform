import type { ReactNode } from 'react';
import { useLocation } from 'react-router-dom';
import { ShieldOff } from 'lucide-react';
import { ROLES } from '../domain/roles';
import { useSession } from '../session/SessionContext';
import { Vide } from '../components/ui';

/** Routes ouvertes à tous les rôles (compte, notifications…). */
export const ROUTES_COMMUNES = ['compte', 'notifications', 'synchronisation', 'verifier'];

export function autorise(role: keyof typeof ROLES, chemin: string): boolean {
  const premier = chemin.replace(/^\//, '').split('/')[0];
  return premier === '' || ROUTES_COMMUNES.includes(premier) || ROLES[role].menu.some((m) => m.path === premier);
}

/** Écran 24 : rôle sans droit sur cet écran. */
export function Garde({ children }: { children: ReactNode }) {
  const { role } = useSession();
  const { pathname } = useLocation();
  if (!role || autorise(role, pathname)) return <>{children}</>;
  return (
    <Vide
      icone={ShieldOff}
      titre="Accès refusé"
      texte={`Votre rôle (${ROLES[role].libelle}) ne donne pas accès à cet écran. Changez de rôle ou contactez la direction.`}
    />
  );
}

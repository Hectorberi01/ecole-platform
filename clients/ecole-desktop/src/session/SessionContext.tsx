import { createContext, useContext, useMemo, useState, type ReactNode } from 'react';
import { creerApi, MODE_DEMO, type EcoleApi } from '../api/client';
import { auth } from '../api/http/authentification';
import type { EcoleResume, Utilisateur } from '../api/types';
import type { Role } from '../domain/roles';
import { comptesStore, PLATEFORME_ID, type Compte } from '../demo/comptes';
import { plateforme } from '../demo/plateforme';
import { useStore } from '../demo/store';
import { useSessionHttp } from './sessionHttp';

interface Session {
  api: EcoleApi;
  compte: Compte | null;
  utilisateur: Utilisateur | null;
  ecole: EcoleResume | null;
  /** École suspendue ou résiliée : l'accès est bloqué (sauf pour la plateforme). */
  ecoleBloquee: boolean;
  role: Role | null;
  rolesDisponibles: Role[];
  /** Mode http : renouvelle le jeton pour l'école choisie avant de la sélectionner. */
  choisir: (ecoleId: string, role: Role) => void | Promise<void>;
  connecter: (compteId: string) => void;
  deconnecter: () => void;
}

const SessionContext = createContext<Session | null>(null);
const CLE_SELECTION = 'ecole.session';
const CLE_COMPTE = 'ecole.compte';
const GROUPE_LAURIERS = ['e-calavi', 'e-cotonou', 'e-porto'];

function lire<T>(cle: string, defaut: T): T {
  try {
    const v = localStorage.getItem(cle);
    return v ? (JSON.parse(v) as T) : defaut;
  } catch {
    return defaut;
  }
}

function ecrire(cle: string, valeur: unknown) {
  try {
    if (valeur === null) localStorage.removeItem(cle);
    else localStorage.setItem(cle, JSON.stringify(valeur));
  } catch {
    // Stockage indisponible : la session reste en mémoire.
  }
}

function SessionProviderDemo({ children }: { children: ReactNode }) {
  const api = useMemo(() => creerApi(), []);
  const { comptes } = useStore(comptesStore);
  const { ecoles } = useStore(plateforme);
  const [compteId, setCompteId] = useState<string | null>(() => lire<string | null>(CLE_COMPTE, null));
  const [selection, setSelection] = useState(() => lire<{ ecoleId?: string; role?: Role }>(CLE_SELECTION, {}));

  const compte = comptes.find((c) => c.id === compteId && (c.statut === 'actif' || c.statut === 'invite')) ?? null;

  const ecoleResume = (id: string): EcoleResume => {
    if (id === PLATEFORME_ID) return { id, nom: 'Plateforme École', ville: 'HBA Tech et Trade' };
    const e = ecoles.find((x) => x.id === id);
    return { id, nom: e?.nom ?? id, ville: e?.ville ?? '', groupe: GROUPE_LAURIERS.includes(id) ? 'Groupe scolaire Les Lauriers' : undefined };
  };

  const utilisateur: Utilisateur | null = compte ? { nom: compte.nom, rattachements: compte.rattachements.map((r) => ({ ecole: ecoleResume(r.ecoleId), roles: r.roles })) } : null;
  const rattachement = utilisateur?.rattachements.find((r) => r.ecole.id === selection.ecoleId) ?? utilisateur?.rattachements[0];
  const rolesDisponibles = rattachement?.roles ?? [];
  const role = selection.role && rolesDisponibles.includes(selection.role) ? selection.role : (rolesDisponibles[0] ?? null);
  const statutEcole = ecoles.find((e) => e.id === rattachement?.ecole.id)?.statut;
  const ecoleBloquee = statutEcole === 'suspendue' || statutEcole === 'resiliee';

  const choisir = (ecoleId: string, nouveauRole: Role) => {
    const suivant = { ecoleId, role: nouveauRole };
    setSelection(suivant);
    ecrire(CLE_SELECTION, suivant);
  };

  const connecter = (id: string) => {
    setCompteId(id);
    ecrire(CLE_COMPTE, id);
  };

  const deconnecter = () => {
    setCompteId(null);
    setSelection({});
    ecrire(CLE_COMPTE, null);
    ecrire(CLE_SELECTION, null);
  };

  return (
    <SessionContext.Provider value={{ api, compte, utilisateur, ecole: rattachement?.ecole ?? null, ecoleBloquee, role, rolesDisponibles, choisir, connecter, deconnecter }}>
      {children}
    </SessionContext.Provider>
  );
}

/** Mode http : comptes, écoles et rôles viennent d'Identité ; le jeton suit l'école choisie. */
function SessionProviderHttp({ children }: { children: ReactNode }) {
  const api = useMemo(() => creerApi(), []);
  const http = useSessionHttp();
  const [selection, setSelection] = useState(() => lire<{ ecoleId?: string; role?: Role }>(CLE_SELECTION, {}));

  const rattachement = http.utilisateur?.rattachements.find((r) => r.ecole.id === selection.ecoleId) ?? http.utilisateur?.rattachements[0];
  const rolesDisponibles = rattachement?.roles ?? [];
  const role = selection.role && rolesDisponibles.includes(selection.role) ? selection.role : (rolesDisponibles[0] ?? null);

  const choisir = async (ecoleId: string, nouveauRole: Role) => {
    await http.entrerDansEcole(ecoleId);
    const suivant = { ecoleId, role: nouveauRole };
    setSelection(suivant);
    ecrire(CLE_SELECTION, suivant);
  };

  const deconnecter = () => {
    setSelection({});
    ecrire(CLE_SELECTION, null);
    void auth.deconnexion();
  };

  return (
    <SessionContext.Provider
      value={{
        api,
        compte: http.compte,
        utilisateur: http.utilisateur,
        ecole: rattachement?.ecole ?? null,
        ecoleBloquee: rattachement ? http.ecolesInactives.has(rattachement.ecole.id) : false,
        role,
        rolesDisponibles,
        choisir,
        connecter: () => undefined,
        deconnecter,
      }}
    >
      {children}
    </SessionContext.Provider>
  );
}

export const SessionProvider = MODE_DEMO ? SessionProviderDemo : SessionProviderHttp;

export function useSession(): Session {
  const session = useContext(SessionContext);
  if (!session) throw new Error('useSession hors de SessionProvider');
  return session;
}

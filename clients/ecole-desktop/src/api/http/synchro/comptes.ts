import { passerelle } from '../passerelle';
import { comptesStore, rolesDans, type Compte } from '../../../demo/comptes';
import { ROLES, type Role } from '../../../domain/roles';

const BASE = '/api/identite/v1/utilisateurs';

interface UtilisateurApi {
  id: string;
  nom: string;
  telephone: string | null;
  email: string | null;
  bloque: boolean;
  desactive?: boolean;
  roles: Array<{ attributionId: string; role: string; classeId: string | null }>;
}

/** Le serveur renvoie les noms de claim : identiques aux rôles du client, sauf intendant. */
const ROLE_DE = (claim: string): Role | undefined => (claim === 'intendant' ? 'comptable' : claim in ROLES ? (claim as Role) : undefined);
const ROLE_API: Record<Role, string> = {
  'admin-plateforme': 'AdministrateurPlateforme',
  fondateur: 'Fondateur',
  directeur: 'Directeur',
  censeur: 'Censeur',
  secretaire: 'Secretaire',
  caissier: 'Caissier',
  comptable: 'Comptable',
  enseignant: 'Enseignant',
  surveillant: 'Surveillant',
  parent: 'Parent',
  eleve: 'Eleve',
};

/** Attributions serveur par « compte:rôle », pour retirer un rôle. */
const attributions = new Map<string, string[]>();

/** 16 caractères aléatoires (le serveur en exige 12). */
export function motDePasseServeur() {
  const alphabet = 'ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789';
  const octets = crypto.getRandomValues(new Uint8Array(16));
  const brut = [...octets].map((o) => alphabet[o % alphabet.length]).join('');
  return `${brut.slice(0, 4)}-${brut.slice(4, 8)}-${brut.slice(8, 12)}-${brut.slice(12)}`;
}

/** Comptes de l'école courante (fondateur, directeur). */
export async function chargerComptes(ecoleId: string) {
  const lus: UtilisateurApi[] = [];
  for (let page = 1; page <= 20; page++) {
    const r = await passerelle.page<UtilisateurApi>(`${BASE}?page=${page}&taille=200`);
    lus.push(...r.elements);
    if (lus.length >= r.total || r.elements.length === 0) break;
  }
  attributions.clear();
  const comptes: Compte[] = lus.map((u) => {
    const roles = [...new Set(u.roles.map((r) => ROLE_DE(r.role)).filter((r): r is Role => !!r))];
    u.roles.forEach((r) => {
      const cle = `${u.id}:${ROLE_DE(r.role)}`;
      attributions.set(cle, [...(attributions.get(cle) ?? []), r.attributionId]);
    });
    return {
      id: u.id,
      nom: u.nom,
      telephone: u.telephone ?? '',
      email: u.email ?? undefined,
      poste: roles.map((r) => ROLES[r].libelle).join(', '),
      statut: u.desactive ? 'desactive' : u.bloque ? 'bloque' : 'actif',
      rattachements: [{ ecoleId, roles }],
      creePar: '—',
      creeLe: '',
    };
  });
  comptesStore.modifier((s) => ({ ...s, comptes: [...comptes, ...s.comptes.filter((c) => !c.rattachements.some((r) => r.ecoleId === ecoleId))] }));
}

export const comptesHttp = {
  /**
   * Compte du personnel : un appel par rôle (un e-mail connu reçoit le rôle, son mot de passe ne change pas).
   * Renvoie le mot de passe provisoire si le compte est nouveau.
   */
  async creer(ecoleId: string, n: { nom: string; email: string; telephone: string; roles: Role[] }, existant?: Compte): Promise<string | undefined> {
    if (existant) {
      for (const r of n.roles.filter((x) => !rolesDans(existant, ecoleId).includes(x))) await passerelle.post(`${BASE}/${existant.id}/roles`, { role: ROLE_API[r] });
      await chargerComptes(ecoleId);
      return undefined;
    }
    const motDePasse = motDePasseServeur();
    for (const r of n.roles) {
      await passerelle.post(BASE, { nom: n.nom.trim(), email: n.email.trim(), motDePasseInitial: motDePasse, role: ROLE_API[r], telephone: n.telephone.trim() || null });
    }
    await chargerComptes(ecoleId);
    return motDePasse;
  },

  async attribuerRole(ecoleId: string, id: string, role: Role) {
    await passerelle.post(`${BASE}/${id}/roles`, { role: ROLE_API[role] });
    await chargerComptes(ecoleId);
  },

  async retirerRole(ecoleId: string, id: string, role: Role) {
    for (const a of attributions.get(`${id}:${role}`) ?? []) await passerelle.delete(`${BASE}/${id}/roles/${a}`);
    await chargerComptes(ecoleId);
  },

  /** Mot de passe provisoire, affiché une seule fois ; les sessions du compte sont fermées. */
  async reinitialiser(ecoleId: string, id: string): Promise<string> {
    const motDePasse = await passerelle.post<string>(`${BASE}/${id}/mot-de-passe/reinitialisation`);
    await chargerComptes(ecoleId);
    return motDePasse;
  },

  async desactiver(ecoleId: string, id: string) {
    await passerelle.post(`${BASE}/${id}/desactivation`);
    await chargerComptes(ecoleId);
  },

  async reactiver(ecoleId: string, id: string) {
    await passerelle.post(`${BASE}/${id}/reactivation`);
    await chargerComptes(ecoleId);
  },

  async debloquer(ecoleId: string, id: string) {
    await passerelle.post(`${BASE}/${id}/deblocage`);
    await chargerComptes(ecoleId);
  },
};

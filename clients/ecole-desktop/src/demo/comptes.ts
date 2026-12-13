import { AUJOURDHUI } from '../domain/format';
import type { Role } from '../domain/roles';
import { generateur, NOMS, PRENOMS_F, PRENOMS_G, telephone } from './alea';
import { ENFANTS_DEMO } from './scolarite';
import { creerStore, nouvelId } from './store';

/** Pseudo-école des administrateurs de la plateforme. */
export const PLATEFORME_ID = 'plateforme';

export interface RattachementCompte {
  ecoleId: string;
  roles: Role[];
  /** Parent : ses enfants ; élève : sa propre fiche. */
  eleves?: string[];
}

export interface Compte {
  id: string;
  nom: string;
  telephone: string;
  email?: string;
  poste: string;
  motDePasse?: string;
  /** Mot de passe provisoire : à changer à la première connexion. */
  provisoire?: boolean;
  statut: 'actif' | 'bloque' | 'invite' | 'desactive';
  rattachements: RattachementCompte[];
  creePar: string;
  creeLe: string;
}

const LAURIERS = ['e-calavi', 'e-cotonou', 'e-porto'];
const TOUS_LES_ROLES_ECOLE: Role[] = ['fondateur', 'directeur', 'censeur', 'secretaire', 'caissier', 'comptable', 'enseignant', 'surveillant', 'parent', 'eleve'];

const r = generateur(77);
const nom = (f: boolean) => `${f ? r.choisir(PRENOMS_F) : r.choisir(PRENOMS_G)} ${r.choisir(NOMS)}`;
const sansAccent = (s: string) => s.normalize('NFD').replace(/[̀-ͯ]/g, '').toLowerCase();

function compte(c: Omit<Compte, 'creePar' | 'creeLe' | 'statut'> & Partial<Pick<Compte, 'statut' | 'creePar' | 'creeLe'>>): Compte {
  return { statut: 'actif', creePar: 'Support HBA Tech et Trade', creeLe: '2026-08-20', ...c };
}

const comptes: Compte[] = [
  // Comptes de démonstration : un par profil, mot de passe « demo », code SMS 123456.
  compte({
    id: 'c-demo',
    nom: 'Compte de démonstration',
    telephone: '+229 01 90 00 00 00',
    email: 'demo@ecole.bj',
    motDePasse: 'demo',
    poste: 'Démonstration',
    rattachements: [{ ecoleId: PLATEFORME_ID, roles: ['admin-plateforme'] }, ...LAURIERS.map((ecoleId) => ({ ecoleId, roles: TOUS_LES_ROLES_ECOLE, eleves: ENFANTS_DEMO }))],
  }),
  compte({ id: 'c-admin', nom: 'Support HBA Tech et Trade', telephone: '+229 01 90 11 22 33', email: 'support@hbatechettrade.com', motDePasse: 'demo', poste: 'Administrateur plateforme', rattachements: [{ ecoleId: PLATEFORME_ID, roles: ['admin-plateforme'] }] }),
  compte({ id: 'c-fondateur', nom: 'Barthélemy Akakpo', telephone: '+229 01 97 00 10 01', email: 'fondateur@leslauriers.bj', motDePasse: 'demo', poste: 'Fondateur', rattachements: LAURIERS.map((ecoleId) => ({ ecoleId, roles: ['fondateur'] })) }),
  compte({ id: 'c-directeur', nom: 'Clarisse Hounsou', telephone: '+229 01 97 00 10 02', email: 'directeur@leslauriers.bj', motDePasse: 'demo', poste: 'Directrice', rattachements: [{ ecoleId: 'e-calavi', roles: ['directeur'] }] }),
  compte({ id: 'c-censeur', nom: 'Gildas Fagla', telephone: '+229 01 97 00 10 03', email: 'censeur@leslauriers.bj', motDePasse: 'demo', poste: 'Censeur', rattachements: [{ ecoleId: 'e-calavi', roles: ['censeur', 'enseignant'] }] }),
  compte({ id: 'c-secretaire', nom: 'Carine Fagla', telephone: '+229 01 97 00 10 04', email: 'secretariat@leslauriers.bj', motDePasse: 'demo', poste: 'Secrétaire', rattachements: [{ ecoleId: 'e-calavi', roles: ['secretaire'] }] }),
  compte({ id: 'c-caissier', nom: 'Prisca Agossou', telephone: '+229 01 97 00 10 05', email: 'caisse@leslauriers.bj', motDePasse: 'demo', poste: 'Caissière', rattachements: [{ ecoleId: 'e-calavi', roles: ['caissier'] }] }),
  compte({ id: 'c-comptable', nom: 'Arnaud Codjia', telephone: '+229 01 97 00 10 06', email: 'comptabilite@leslauriers.bj', motDePasse: 'demo', poste: 'Comptable', rattachements: [{ ecoleId: 'e-calavi', roles: ['comptable'] }] }),
  compte({ id: 'c-enseignant', nom: 'Rodrigue Hounkpatin', telephone: '+229 01 97 00 10 07', poste: 'Enseignant', rattachements: [{ ecoleId: 'e-calavi', roles: ['enseignant'] }] }),
  compte({ id: 'c-surveillant', nom: 'Pacôme Adjaho', telephone: '+229 01 97 00 10 08', poste: 'Surveillant général', rattachements: [{ ecoleId: 'e-calavi', roles: ['surveillant'] }] }),
  compte({ id: 'c-parent', nom: 'Fiacre Tossou', telephone: '+229 01 97 12 34 56', poste: 'Parent', rattachements: [{ ecoleId: 'e-calavi', roles: ['parent'], eleves: ENFANTS_DEMO }], creePar: 'Carine Fagla', creeLe: '2026-09-14' }),
  compte({ id: 'c-eleve', nom: 'Ulrich Tossou', telephone: '+229 01 66 45 12 90', poste: 'Élève', rattachements: [{ ecoleId: 'e-calavi', roles: ['eleve'], eleves: ENFANTS_DEMO.slice(0, 1) }], creePar: 'Carine Fagla', creeLe: '2026-09-14' }),
  compte({ id: 'c-suspendue', nom: 'Edwige Kiki', telephone: '+229 01 97 08 33 21', email: 'direction@petitsgenies.bj', motDePasse: 'demo', poste: 'Fondatrice', rattachements: [{ ecoleId: 'ec10', roles: ['fondateur'] }] }),
  compte({ id: 'c-michel', nom: 'Père Didier Agossou', telephone: '+229 01 97 45 23 10', email: 'direction@saintmichel.bj', motDePasse: 'demo', poste: 'Directeur', rattachements: [{ ecoleId: 'ec4', roles: ['fondateur', 'directeur'] }] }),
];

// Personnel enseignant de Calavi.
for (let i = 0; i < 14; i++) {
  const f = i % 3 === 0;
  comptes.push(
    compte({
      id: `c-ens-${i}`,
      nom: nom(f),
      telephone: telephone(r),
      poste: 'Enseignant',
      statut: i === 9 ? 'bloque' : i === 12 ? 'invite' : 'actif',
      rattachements: [{ ecoleId: 'e-calavi', roles: ['enseignant'] }],
      creePar: 'Clarisse Hounsou',
      creeLe: '2026-09-02',
    }),
  );
}
comptes.push(compte({ id: 'c-surv-2', nom: nom(false), telephone: telephone(r), poste: 'Surveillant', statut: 'bloque', rattachements: [{ ecoleId: 'e-calavi', roles: ['surveillant'] }], creePar: 'Clarisse Hounsou', creeLe: '2026-09-02' }));

export const comptesStore = creerStore({ comptes });

export type EtatComptes = ReturnType<typeof comptesStore.lire>;

const chiffres = (t: string) => t.replace(/\D/g, '');
export const compteParTelephone = (tel: string, etat: EtatComptes = comptesStore.lire()) =>
  chiffres(tel).length >= 8 ? etat.comptes.find((c) => chiffres(c.telephone).endsWith(chiffres(tel).slice(-8))) : undefined;
export const compteParEmail = (email: string, etat: EtatComptes = comptesStore.lire()) => etat.comptes.find((c) => c.email && sansAccent(c.email) === sansAccent(email.trim()));
export const rolesDans = (c: Compte, ecoleId: string) => c.rattachements.find((x) => x.ecoleId === ecoleId)?.roles ?? [];

/** Mot de passe provisoire lisible, communiqué une seule fois. */
export function motDePasseProvisoire() {
  const lettres = 'ABCDEFGHJKLMNPQRSTUVWXYZ';
  const n = Math.floor(Math.random() * 9000) + 1000;
  return `${lettres[Math.floor(Math.random() * 24)]}${lettres[Math.floor(Math.random() * 24)]}-${n}`;
}

export interface NouveauCompte {
  nom: string;
  telephone: string;
  email?: string;
  poste: string;
  ecoleId: string;
  roles: Role[];
  eleves?: string[];
  envoi: 'sms' | 'provisoire';
  creePar: string;
}

/**
 * Crée le compte, ou ajoute les rôles au compte existant du même téléphone (un parent inscrit dans deux écoles garde un seul compte).
 * Renvoie le compte, s'il existait déjà, et le mot de passe provisoire éventuel.
 */
export function creerCompte(n: NouveauCompte): { compte: Compte; existant: boolean; motDePasse?: string } {
  const existant = compteParTelephone(n.telephone);
  const motDePasse = n.envoi === 'provisoire' ? motDePasseProvisoire() : undefined;
  if (existant) {
    comptesStore.modifier((s) => ({
      ...s,
      comptes: s.comptes.map((c) => {
        if (c.id !== existant.id) return c;
        const deja = c.rattachements.find((x) => x.ecoleId === n.ecoleId);
        const rattachements = deja
          ? c.rattachements.map((x) =>
              x.ecoleId === n.ecoleId ? { ...x, roles: [...new Set([...x.roles, ...n.roles])], eleves: n.eleves?.length ? [...new Set([...(x.eleves ?? []), ...n.eleves])] : x.eleves } : x,
            )
          : [...c.rattachements, { ecoleId: n.ecoleId, roles: n.roles, eleves: n.eleves }];
        return { ...c, rattachements, email: c.email ?? n.email };
      }),
    }));
    return { compte: comptesStore.lire().comptes.find((c) => c.id === existant.id)!, existant: true };
  }
  const c: Compte = {
    id: nouvelId('c'),
    nom: n.nom.trim(),
    telephone: n.telephone.trim(),
    email: n.email?.trim() || undefined,
    poste: n.poste,
    motDePasse,
    provisoire: !!motDePasse,
    statut: n.envoi === 'sms' ? 'invite' : 'actif',
    rattachements: [{ ecoleId: n.ecoleId, roles: n.roles, eleves: n.eleves }],
    creePar: n.creePar,
    creeLe: AUJOURDHUI,
  };
  comptesStore.modifier((s) => ({ ...s, comptes: [c, ...s.comptes] }));
  return { compte: c, existant: false, motDePasse };
}

const majCompte = (id: string, f: (c: Compte) => Compte) => comptesStore.modifier((s) => ({ ...s, comptes: s.comptes.map((c) => (c.id === id ? f(c) : c)) }));

export const actionsComptes = {
  attribuerRole(id: string, ecoleId: string, role: Role) {
    majCompte(id, (c) => ({
      ...c,
      rattachements: c.rattachements.some((x) => x.ecoleId === ecoleId)
        ? c.rattachements.map((x) => (x.ecoleId === ecoleId && !x.roles.includes(role) ? { ...x, roles: [...x.roles, role] } : x))
        : [...c.rattachements, { ecoleId, roles: [role] }],
    }));
  },
  retirerRole(id: string, ecoleId: string, role: Role) {
    majCompte(id, (c) => ({
      ...c,
      rattachements: c.rattachements.map((x) => (x.ecoleId === ecoleId ? { ...x, roles: x.roles.filter((y) => y !== role) } : x)).filter((x) => x.roles.length > 0),
    }));
  },
  /** Retire tous les rôles du compte dans une école ; ses autres écoles restent. */
  retirerEcole(id: string, ecoleId: string) {
    majCompte(id, (c) => ({ ...c, rattachements: c.rattachements.filter((x) => x.ecoleId !== ecoleId) }));
  },
  debloquer(id: string) {
    majCompte(id, (c) => ({ ...c, statut: 'actif' }));
  },
  bloquer(id: string) {
    majCompte(id, (c) => ({ ...c, statut: 'bloque' }));
  },
  desactiver(id: string) {
    majCompte(id, (c) => ({ ...c, statut: 'desactive' }));
  },
  reactiver(id: string) {
    majCompte(id, (c) => ({ ...c, statut: 'actif' }));
  },
  reinitialiserMotDePasse(id: string) {
    const motDePasse = motDePasseProvisoire();
    majCompte(id, (c) => ({ ...c, motDePasse, provisoire: true, statut: c.statut === 'bloque' ? 'actif' : c.statut }));
    return motDePasse;
  },
  changerMotDePasse(id: string, motDePasse: string) {
    majCompte(id, (c) => ({ ...c, motDePasse, provisoire: false, statut: c.statut === 'invite' ? 'actif' : c.statut }));
  },
  premiereConnexion(id: string) {
    majCompte(id, (c) => (c.statut === 'invite' ? { ...c, statut: 'actif' } : c));
  },
};

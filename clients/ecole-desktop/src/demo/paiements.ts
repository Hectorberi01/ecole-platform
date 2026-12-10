import { AUJOURDHUI } from '../domain/format';
import type { ModePaiement } from './finance';
import { creerStore, nouvelId } from './store';

// Opérateurs de paiement : catalogue géré par la plateforme, configuration par école.
// Les secrets ne sont JAMAIS conservés ni réaffichés : seul un masque (4 derniers caractères) est gardé.

export type MoyenMobile = Exclude<ModePaiement, 'especes'>;
export const MOYENS_MOBILES: MoyenMobile[] = ['mtn-momo', 'moov-money', 'celtiis-cash'];

export type TypeOperateur = 'operateur' | 'agregateur';
export type StatutPlateforme = 'actif' | 'maintenance' | 'desactive';
export type Environnement = 'test' | 'production';
export type Canal = 'parent' | 'caisse';

export interface ChampIdentifiant {
  cle: string;
  libelle: string;
  secret: boolean;
  aide?: string;
}

export interface Verification {
  date: string;
  ok: boolean;
  message: string;
}

export interface Operateur {
  id: string;
  nom: string;
  type: TypeOperateur;
  moyens: MoyenMobile[];
  champs: ChampIdentifiant[];
  statut: StatutPlateforme;
  environnement: Environnement;
  /** Masques des identifiants du compte plateforme (clé → « •••• 3f2a »). */
  identifiants: Record<string, string>;
  /** Frais de l'opérateur, en % du montant. */
  fraisOperateur: number;
  /** Commission ajoutée par la plateforme quand l'école encaisse via le compte plateforme. */
  commissionPlateforme: number;
  compteEcoleAutorise: boolean;
  comptePlateformeAutorise: boolean;
  messageMaintenance?: string;
  verification?: Verification;
  volume30j: number;
}

export type CompteUtilise = 'plateforme' | 'ecole';
export type StatutConfig = 'a-verifier' | 'verifie' | 'erreur';

export interface ConfigEcole {
  ecoleId: string;
  operateurId: string;
  actif: boolean;
  compte: CompteUtilise;
  identifiants: Record<string, string>;
  /** Où la plateforme reverse les encaissements (compte plateforme). */
  reversement?: { moyen: MoyenMobile | 'virement'; numero: string; frequence: 'quotidien' | 'hebdomadaire' };
  canaux: Record<Canal, boolean>;
  fraisPayesPar: 'ecole' | 'parent';
  statut: StatutConfig;
  verification?: Verification;
  modifieLe: string;
  modifiePar: string;
}

export interface EvenementPaiement {
  id: string;
  date: string;
  portee: string; // 'plateforme' ou id de l'école
  operateurId: string;
  auteur: string;
  action: string;
}

const masque = (fin: string) => `•••• ${fin}`;

const CHAMPS: Record<string, ChampIdentifiant[]> = {
  'mtn-momo': [
    { cle: 'subscriptionKey', libelle: 'Clé d’abonnement (Collection)', secret: true, aide: 'Portail développeur MTN MoMo, produit Collection.' },
    { cle: 'apiUser', libelle: 'API User', secret: false },
    { cle: 'apiKey', libelle: 'API Key', secret: true },
  ],
  'moov-money': [
    { cle: 'merchantId', libelle: 'Identifiant marchand', secret: false },
    { cle: 'password', libelle: 'Mot de passe API', secret: true },
  ],
  'celtiis-cash': [
    { cle: 'merchantCode', libelle: 'Code marchand', secret: false },
    { cle: 'apiKey', libelle: 'Clé API', secret: true },
  ],
  fedapay: [
    { cle: 'publicKey', libelle: 'Clé publique', secret: false },
    { cle: 'secretKey', libelle: 'Clé secrète', secret: true },
  ],
  kkiapay: [
    { cle: 'publicKey', libelle: 'Clé publique', secret: false },
    { cle: 'privateKey', libelle: 'Clé privée', secret: true },
    { cle: 'secret', libelle: 'Secret', secret: true },
  ],
};

const operateurs: Operateur[] = [
  {
    id: 'mtn-momo', nom: 'MTN MoMo', type: 'operateur', moyens: ['mtn-momo'], champs: CHAMPS['mtn-momo'],
    statut: 'actif', environnement: 'production',
    identifiants: { subscriptionKey: masque('9c41'), apiUser: '4f2d…a81e', apiKey: masque('77b0') },
    fraisOperateur: 1, commissionPlateforme: 0.5, compteEcoleAutorise: true, comptePlateformeAutorise: true,
    verification: { date: '2026-12-10 07:00', ok: true, message: 'Connexion réussie (312 ms).' }, volume30j: 18_450_000,
  },
  {
    id: 'moov-money', nom: 'Moov Money', type: 'operateur', moyens: ['moov-money'], champs: CHAMPS['moov-money'],
    statut: 'actif', environnement: 'production',
    identifiants: { merchantId: 'HBA-BJ-0042', password: masque('k2Qz') },
    fraisOperateur: 1, commissionPlateforme: 0.5, compteEcoleAutorise: true, comptePlateformeAutorise: true,
    verification: { date: '2026-12-10 07:00', ok: true, message: 'Connexion réussie (488 ms).' }, volume30j: 9_120_000,
  },
  {
    id: 'celtiis-cash', nom: 'Celtiis Cash', type: 'operateur', moyens: ['celtiis-cash'], champs: CHAMPS['celtiis-cash'],
    statut: 'maintenance', environnement: 'production',
    identifiants: { merchantCode: 'CEL-77120', apiKey: masque('e5d1') },
    fraisOperateur: 1.2, commissionPlateforme: 0.5, compteEcoleAutorise: false, comptePlateformeAutorise: true,
    messageMaintenance: 'Interruption chez l’opérateur depuis ce matin. Les paiements Celtiis Cash sont suspendus.',
    verification: { date: '2026-12-10 07:00', ok: false, message: 'Délai dépassé (aucune réponse en 30 s).' }, volume30j: 1_310_000,
  },
  {
    id: 'fedapay', nom: 'FedaPay', type: 'agregateur', moyens: ['mtn-momo', 'moov-money', 'celtiis-cash'], champs: CHAMPS.fedapay,
    statut: 'actif', environnement: 'production',
    identifiants: { publicKey: 'pk_live_…d2f0', secretKey: masque('81aa') },
    fraisOperateur: 1.5, commissionPlateforme: 0.5, compteEcoleAutorise: true, comptePlateformeAutorise: false,
    verification: { date: '2026-12-10 07:00', ok: true, message: 'Connexion réussie (205 ms).' }, volume30j: 6_780_000,
  },
  {
    id: 'kkiapay', nom: 'KkiaPay', type: 'agregateur', moyens: ['mtn-momo', 'moov-money'], champs: CHAMPS.kkiapay,
    statut: 'desactive', environnement: 'test',
    identifiants: {},
    fraisOperateur: 1.5, commissionPlateforme: 0.5, compteEcoleAutorise: true, comptePlateformeAutorise: false,
    volume30j: 0,
  },
];

const config = (c: Partial<ConfigEcole> & Pick<ConfigEcole, 'ecoleId' | 'operateurId' | 'compte' | 'statut'>): ConfigEcole => ({
  actif: true,
  identifiants: {},
  canaux: { parent: true, caisse: true },
  fraisPayesPar: 'ecole',
  modifieLe: '2026-11-04',
  modifiePar: 'Barthélemy Akakpo',
  ...c,
});

const configs: ConfigEcole[] = [
  config({
    ecoleId: 'e-calavi', operateurId: 'mtn-momo', compte: 'ecole', statut: 'verifie',
    identifiants: { subscriptionKey: masque('0b7e'), apiUser: '9a1c…22fd', apiKey: masque('c903') },
    verification: { date: '2026-12-09 18:02', ok: true, message: 'Connexion réussie (290 ms).' },
  }),
  config({
    ecoleId: 'e-calavi', operateurId: 'moov-money', compte: 'plateforme', statut: 'verifie',
    reversement: { moyen: 'moov-money', numero: '+229 01 97 00 10 01', frequence: 'hebdomadaire' }, fraisPayesPar: 'parent',
  }),
  config({
    ecoleId: 'e-cotonou', operateurId: 'fedapay', compte: 'ecole', statut: 'verifie',
    identifiants: { publicKey: 'pk_live_…7c11', secretKey: masque('4e09') }, canaux: { parent: true, caisse: false },
    verification: { date: '2026-12-08 10:40', ok: true, message: 'Connexion réussie (198 ms).' },
  }),
  config({
    ecoleId: 'e-porto', operateurId: 'mtn-momo', compte: 'plateforme', statut: 'verifie',
    reversement: { moyen: 'virement', numero: 'BJ066 01001 012345678901 23', frequence: 'hebdomadaire' },
  }),
  config({
    ecoleId: 'e-porto', operateurId: 'moov-money', compte: 'ecole', statut: 'erreur',
    identifiants: { merchantId: 'LAU-PN-118', password: masque('pP0w') },
    verification: { date: '2026-12-10 08:15', ok: false, message: 'Identifiants refusés par l’opérateur (401).' }, modifiePar: 'Clarisse Hounsou',
  }),
  config({
    ecoleId: 'ec4', operateurId: 'mtn-momo', compte: 'plateforme', statut: 'verifie',
    reversement: { moyen: 'mtn-momo', numero: '+229 01 96 41 00 12', frequence: 'quotidien' }, modifiePar: 'Support HBA Tech et Trade',
  }),
  config({
    ecoleId: 'ec4', operateurId: 'celtiis-cash', compte: 'plateforme', statut: 'a-verifier', actif: false,
    reversement: { moyen: 'mtn-momo', numero: '+229 01 96 41 00 12', frequence: 'quotidien' }, modifiePar: 'Support HBA Tech et Trade',
  }),
];

const routage: Record<string, Partial<Record<MoyenMobile, string>>> = {
  'e-calavi': { 'mtn-momo': 'mtn-momo', 'moov-money': 'moov-money' },
  'e-cotonou': { 'mtn-momo': 'fedapay', 'moov-money': 'fedapay', 'celtiis-cash': 'fedapay' },
  'e-porto': { 'mtn-momo': 'mtn-momo', 'moov-money': 'moov-money' },
  ec4: { 'mtn-momo': 'mtn-momo', 'celtiis-cash': 'celtiis-cash' },
};

const journal: EvenementPaiement[] = [
  { id: 'jp1', date: '2026-12-10 08:15', portee: 'e-porto', operateurId: 'moov-money', auteur: 'Système', action: 'Test de connexion échoué : identifiants refusés (401).' },
  { id: 'jp2', date: '2026-12-10 07:05', portee: 'plateforme', operateurId: 'celtiis-cash', auteur: 'Support HBA Tech et Trade', action: 'Passé en maintenance.' },
  { id: 'jp3', date: '2026-12-09 18:02', portee: 'e-calavi', operateurId: 'mtn-momo', auteur: 'Barthélemy Akakpo', action: 'Identifiants du compte marchand remplacés.' },
  { id: 'jp4', date: '2026-12-08 10:40', portee: 'e-cotonou', operateurId: 'fedapay', auteur: 'Barthélemy Akakpo', action: 'Activé avec le compte de l’école.' },
  { id: 'jp5', date: '2026-11-20 09:00', portee: 'plateforme', operateurId: 'fedapay', auteur: 'Support HBA Tech et Trade', action: 'Passé en production.' },
];

export const paiements = creerStore({ operateurs, configs, routage, journal });
export type EtatPaiements = ReturnType<typeof paiements.lire>;

export const URL_NOTIFICATIONS = 'https://api.ecole.hbatechettrade.com/paiements/notifications';
export const urlNotification = (operateurId: string, ecoleId?: string) => `${URL_NOTIFICATIONS}/${operateurId}${ecoleId ? `/${ecoleId}` : ''}`;

export const masquer = (valeur: string) => {
  const v = valeur.trim();
  return v.length <= 4 ? '••••' : masque(v.slice(-4));
};
const abreger = (v: string) => (v.length > 12 ? `${v.slice(0, 8)}…${v.slice(-4)}` : v);

export const configDe = (ecoleId: string, operateurId: string, etat: EtatPaiements = paiements.lire()) =>
  etat.configs.find((c) => c.ecoleId === ecoleId && c.operateurId === operateurId);

/** L'opérateur est utilisable par l'école : proposé par la plateforme et dans un mode de compte autorisé. */
export function operateurPropose(o: Operateur) {
  return o.statut !== 'desactive' && (o.compteEcoleAutorise || o.comptePlateformeAutorise);
}

/** La configuration peut encaisser : opérateur actif, config active et vérifiée, compte encore autorisé. */
export function configUtilisable(c: ConfigEcole | undefined, etat: EtatPaiements = paiements.lire()) {
  if (!c || !c.actif || c.statut !== 'verifie') return false;
  const o = etat.operateurs.find((x) => x.id === c.operateurId);
  if (!o || o.statut !== 'actif') return false;
  return c.compte === 'ecole' ? o.compteEcoleAutorise : o.comptePlateformeAutorise;
}

/** Moyens mobiles disponibles pour une école sur un canal, avec l'opérateur qui les traite. */
export function moyensDisponibles(ecoleId: string, canal: Canal, etat: EtatPaiements = paiements.lire()) {
  const r = etat.routage[ecoleId] ?? {};
  return MOYENS_MOBILES.flatMap((m) => {
    const opId = r[m];
    const c = opId ? configDe(ecoleId, opId, etat) : undefined;
    return c && configUtilisable(c, etat) && c.canaux[canal] ? [{ moyen: m, operateurId: opId! }] : [];
  });
}

/** Simule l'appel de test chez l'opérateur. */
function tester(o: Operateur, identifiants: Record<string, string>): Verification {
  const date = `${AUJOURDHUI} ${new Date().toTimeString().slice(0, 5)}`;
  if (o.statut === 'maintenance') return { date, ok: false, message: 'Opérateur en maintenance : test impossible.' };
  const manquants = o.champs.filter((ch) => !identifiants[ch.cle]);
  if (manquants.length) return { date, ok: false, message: `Champ manquant : ${manquants.map((m) => m.libelle).join(', ')}.` };
  return { date, ok: true, message: `Connexion réussie (${180 + Math.round(Math.random() * 300)} ms).` };
}

function noter(portee: string, operateurId: string, auteur: string, action: string) {
  const date = `${AUJOURDHUI} ${new Date().toTimeString().slice(0, 5)}`;
  paiements.modifier((s) => ({ ...s, journal: [{ id: nouvelId('jp'), date, portee, operateurId, auteur, action }, ...s.journal] }));
}

/** Les valeurs saisies sont masquées avant d'être conservées ; un champ vide garde la valeur actuelle. */
function fusionner(actuels: Record<string, string>, saisis: Record<string, string>, champs: ChampIdentifiant[]) {
  const r = { ...actuels };
  for (const ch of champs) {
    const v = saisis[ch.cle]?.trim();
    if (v) r[ch.cle] = ch.secret ? masquer(v) : abreger(v);
  }
  return r;
}

export type ReglagesOperateur = Pick<Operateur, 'environnement' | 'fraisOperateur' | 'commissionPlateforme' | 'compteEcoleAutorise' | 'comptePlateformeAutorise'>;

export const actionsPaiements = {
  // Plateforme
  changerStatut(id: string, statut: StatutPlateforme, auteur: string, message?: string) {
    paiements.modifier((s) => ({ ...s, operateurs: s.operateurs.map((o) => (o.id === id ? { ...o, statut, messageMaintenance: statut === 'maintenance' ? message : undefined } : o)) }));
    const libelle = { actif: 'Réactivé', maintenance: 'Passé en maintenance', desactive: 'Désactivé' }[statut];
    noter('plateforme', id, auteur, `${libelle}${message ? ` : ${message}` : '.'}`);
  },
  reglerOperateur(id: string, r: ReglagesOperateur, auteur: string) {
    const avant = paiements.lire().operateurs.find((o) => o.id === id)!;
    paiements.modifier((s) => ({ ...s, operateurs: s.operateurs.map((o) => (o.id === id ? { ...o, ...r } : o)) }));
    if (avant.environnement !== r.environnement) noter('plateforme', id, auteur, r.environnement === 'production' ? 'Passé en production.' : 'Repassé en test.');
    noter('plateforme', id, auteur, 'Réglages modifiés.');
  },
  identifiantsPlateforme(id: string, saisis: Record<string, string>, auteur: string) {
    paiements.modifier((s) => ({ ...s, operateurs: s.operateurs.map((o) => (o.id === id ? { ...o, identifiants: fusionner(o.identifiants, saisis, o.champs) } : o)) }));
    noter('plateforme', id, auteur, 'Identifiants du compte plateforme remplacés.');
  },
  testerPlateforme(id: string, auteur: string) {
    const o = paiements.lire().operateurs.find((x) => x.id === id)!;
    const v = tester(o, o.identifiants);
    paiements.modifier((s) => ({ ...s, operateurs: s.operateurs.map((x) => (x.id === id ? { ...x, verification: v } : x)) }));
    noter('plateforme', id, auteur, v.ok ? 'Test de connexion réussi.' : `Test de connexion échoué : ${v.message}`);
    return v;
  },

  // École
  enregistrerConfig(ecoleId: string, operateurId: string, c: Omit<ConfigEcole, 'ecoleId' | 'operateurId' | 'statut' | 'verification' | 'modifieLe' | 'modifiePar' | 'identifiants'>, saisis: Record<string, string>, auteur: string) {
    const etat = paiements.lire();
    const o = etat.operateurs.find((x) => x.id === operateurId)!;
    const avant = configDe(ecoleId, operateurId, etat);
    const identifiants = c.compte === 'ecole' ? fusionner(avant?.compte === 'ecole' ? avant.identifiants : {}, saisis, o.champs) : {};
    const nouvelle: ConfigEcole = { ...c, ecoleId, operateurId, identifiants, statut: 'a-verifier', modifieLe: AUJOURDHUI, modifiePar: auteur };
    // Le compte plateforme est déjà vérifié par la plateforme ; seul le compte de l'école doit être testé.
    const v = c.compte === 'ecole' ? tester(o, identifiants) : undefined;
    if (c.compte === 'plateforme') nouvelle.statut = o.statut === 'actif' ? 'verifie' : 'a-verifier';
    else { nouvelle.verification = v; nouvelle.statut = v!.ok ? 'verifie' : 'erreur'; }
    paiements.modifier((s) => {
      const routageEcole = { ...(s.routage[ecoleId] ?? {}) };
      // Un moyen sans opérateur choisi est confié au premier opérateur activé qui le couvre.
      if (nouvelle.actif) for (const m of o.moyens) routageEcole[m] ??= operateurId;
      else for (const m of o.moyens) if (routageEcole[m] === operateurId) delete routageEcole[m];
      return {
        ...s,
        configs: avant ? s.configs.map((x) => (x === avant ? nouvelle : x)) : [...s.configs, nouvelle],
        routage: { ...s.routage, [ecoleId]: routageEcole },
      };
    });
    noter(ecoleId, operateurId, auteur, `${avant ? 'Configuration modifiée' : 'Configuré'} (${c.compte === 'ecole' ? 'compte de l’école' : 'compte de la plateforme'}${nouvelle.actif ? '' : ', désactivé'}).`);
    if (v) noter(ecoleId, operateurId, 'Système', v.ok ? 'Test de connexion réussi.' : `Test de connexion échoué : ${v.message}`);
    return nouvelle;
  },
  testerEcole(ecoleId: string, operateurId: string, auteur: string) {
    const etat = paiements.lire();
    const o = etat.operateurs.find((x) => x.id === operateurId)!;
    const c = configDe(ecoleId, operateurId, etat)!;
    const v = c.compte === 'ecole' ? tester(o, c.identifiants) : tester(o, o.identifiants);
    paiements.modifier((s) => ({ ...s, configs: s.configs.map((x) => (x === c ? { ...x, verification: v, statut: v.ok ? 'verifie' : 'erreur' } : x)) }));
    noter(ecoleId, operateurId, auteur, v.ok ? 'Test de connexion réussi.' : `Test de connexion échoué : ${v.message}`);
    return v;
  },
  desactiverEcole(ecoleId: string, operateurId: string, auteur: string) {
    const o = paiements.lire().operateurs.find((x) => x.id === operateurId)!;
    paiements.modifier((s) => {
      const routageEcole = { ...(s.routage[ecoleId] ?? {}) };
      for (const m of o.moyens) if (routageEcole[m] === operateurId) delete routageEcole[m];
      return { ...s, configs: s.configs.map((x) => (x.ecoleId === ecoleId && x.operateurId === operateurId ? { ...x, actif: false } : x)), routage: { ...s.routage, [ecoleId]: routageEcole } };
    });
    noter(ecoleId, operateurId, auteur, 'Désactivé.');
  },
  router(ecoleId: string, moyen: MoyenMobile, operateurId: string | null, auteur: string) {
    paiements.modifier((s) => {
      const r = { ...(s.routage[ecoleId] ?? {}) };
      if (operateurId) r[moyen] = operateurId;
      else delete r[moyen];
      return { ...s, routage: { ...s.routage, [ecoleId]: r } };
    });
    noter(ecoleId, operateurId ?? moyen, auteur, `${moyen === 'mtn-momo' ? 'MTN MoMo' : moyen === 'moov-money' ? 'Moov Money' : 'Celtiis Cash'} ${operateurId ? `traité par ${paiements.lire().operateurs.find((o) => o.id === operateurId)?.nom}` : 'retiré'}.`);
  },
};

/** Frais ajoutés au montant du parent (0 si l'école les prend en charge). */
export function fraisParent(ecoleId: string, moyen: MoyenMobile, montant: number, etat: EtatPaiements = paiements.lire()) {
  const opId = etat.routage[ecoleId]?.[moyen];
  const c = opId ? configDe(ecoleId, opId, etat) : undefined;
  const o = etat.operateurs.find((x) => x.id === opId);
  if (!c || !o || c.fraisPayesPar !== 'parent') return 0;
  const taux = o.fraisOperateur + (c.compte === 'plateforme' ? o.commissionPlateforme : 0);
  return Math.ceil((montant * taux) / 100 / 5) * 5;
}

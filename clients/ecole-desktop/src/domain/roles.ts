import type { LucideIcon } from 'lucide-react';
import {
  BadgeCheck,
  BarChart3,
  BookOpen,
  Building2,
  CalendarDays,
  ClipboardCheck,
  ClipboardList,
  CreditCard,
  FileText,
  GraduationCap,
  Home,
  IdCard,
  Landmark,
  LayoutDashboard,
  LifeBuoy,
  Megaphone,
  MessageSquare,
  Receipt,
  Scale,
  Settings,
  ShieldAlert,
  Shuffle,
  Timer,
  UserPlus,
  Users,
  Wallet,
  Scaling,
  Gavel,
  Columns3,
  KeyRound,
  Smartphone,
  ArrowRightLeft,
  BellRing,
  BookText,
  Package,
  PiggyBank,
  ScrollText,
  Truck,
  PhoneCall,
} from 'lucide-react';

/** Même code que le claim "role" des jetons émis par Identite. */
export type Role =
  | 'admin-plateforme'
  | 'fondateur'
  | 'directeur'
  | 'censeur'
  | 'secretaire'
  | 'caissier'
  | 'comptable'
  | 'enseignant'
  | 'surveillant'
  | 'parent'
  | 'eleve';

export interface MenuItem {
  label: string;
  /** Chemin relatif à la coque ; '' = tableau de bord du rôle. */
  path: string;
  icon: LucideIcon;
}

export interface RoleDefinition {
  role: Role;
  libelle: string;
  /** Supports prévus par la matrice des écrans. */
  supports: Array<'pc' | 'telephone'>;
  menu: MenuItem[];
}

const messages: MenuItem = { label: 'Messages', path: 'messages', icon: MessageSquare };

// Matrice des menus (lot 1, écrans 7 et 8). La 1re entrée est toujours le tableau de bord.
export const ROLES: Record<Role, RoleDefinition> = {
  'admin-plateforme': {
    role: 'admin-plateforme',
    libelle: 'Admin plateforme',
    supports: ['pc'],
    menu: [
      { label: 'Vue d’ensemble', path: '', icon: LayoutDashboard },
      { label: 'Écoles clientes', path: 'ecoles-clientes', icon: Building2 },
      { label: 'Offres', path: 'offres', icon: Package },
      { label: 'Factures SaaS', path: 'factures-saas', icon: Receipt },
      { label: 'Tickets support', path: 'tickets', icon: LifeBuoy },
      { label: 'Comptes', path: 'comptes', icon: KeyRound },
      { label: 'Moyens de paiement', path: 'paiements-plateforme', icon: Smartphone },
      messages,
    ],
  },
  fondateur: {
    role: 'fondateur',
    libelle: 'Fondateur',
    supports: ['pc', 'telephone'],
    menu: [
      { label: 'Tableau de bord', path: '', icon: LayoutDashboard },
      { label: 'Comparer mes écoles', path: 'comparer-ecoles', icon: Columns3 },
      { label: 'Élèves', path: 'eleves', icon: GraduationCap },
      { label: 'Finance', path: 'finance', icon: Wallet },
      { label: 'Relances d’impayés', path: 'relances', icon: PhoneCall },
      { label: 'Personnel', path: 'personnel', icon: Users },
      { label: 'Rapports', path: 'rapports', icon: BarChart3 },
      messages,
      { label: 'Annonces', path: 'annonces', icon: Megaphone },
      { label: 'Journal des notifications', path: 'journal-notifications', icon: BellRing },
      { label: 'Paramètres de l’école', path: 'parametres', icon: Settings },
      { label: 'Abonnement', path: 'abonnement', icon: CreditCard },
    ],
  },
  directeur: {
    role: 'directeur',
    libelle: 'Directeur',
    supports: ['pc', 'telephone'],
    menu: [
      { label: 'Tableau de bord', path: '', icon: LayoutDashboard },
      { label: 'Élèves', path: 'eleves', icon: GraduationCap },
      { label: 'Classes', path: 'classes', icon: Users },
      { label: 'Emploi du temps', path: 'emploi-du-temps', icon: CalendarDays },
      { label: 'Notes et bulletins', path: 'notes', icon: ClipboardList },
      { label: 'Vie scolaire', path: 'vie-scolaire', icon: ShieldAlert },
      { label: 'Finance', path: 'finance', icon: Wallet },
      { label: 'Relances d’impayés', path: 'relances', icon: PhoneCall },
      { label: 'Personnel', path: 'personnel', icon: Users },
      { label: 'Documents', path: 'documents', icon: FileText },
      { label: 'Rapports', path: 'rapports', icon: BarChart3 },
      { label: 'Journal des notifications', path: 'journal-notifications', icon: BellRing },
      messages,
      { label: 'Paramètres', path: 'parametres', icon: Settings },
    ],
  },
  censeur: {
    role: 'censeur',
    libelle: 'Censeur',
    supports: ['pc', 'telephone'],
    menu: [
      { label: 'Accueil', path: '', icon: Home },
      { label: 'Emploi du temps', path: 'emploi-du-temps', icon: CalendarDays },
      { label: 'Notes et bulletins', path: 'notes', icon: ClipboardList },
      { label: 'Conseils de classe', path: 'conseils', icon: Scale },
      { label: 'Vie scolaire', path: 'vie-scolaire', icon: Gavel },
      { label: 'Affectations', path: 'affectations', icon: Shuffle },
      messages,
    ],
  },
  secretaire: {
    role: 'secretaire',
    libelle: 'Secrétaire',
    supports: ['pc'],
    menu: [
      { label: 'Accueil', path: '', icon: Home },
      { label: 'Élèves', path: 'eleves', icon: GraduationCap },
      { label: 'Inscriptions', path: 'inscriptions', icon: UserPlus },
      { label: 'Transferts', path: 'transferts', icon: Shuffle },
      { label: 'Documents', path: 'documents', icon: FileText },
      { label: 'Cartes', path: 'cartes', icon: IdCard },
      { label: 'Examens', path: 'examens', icon: BadgeCheck },
      { label: 'Relances d’impayés', path: 'relances', icon: PhoneCall },
      messages,
    ],
  },
  caissier: {
    role: 'caissier',
    libelle: 'Caissier',
    supports: ['pc'],
    menu: [
      { label: 'Accueil', path: '', icon: Home },
      { label: 'Caisse', path: 'caisse', icon: Landmark },
      { label: 'Journal de caisse', path: 'journal', icon: BookOpen },
      messages,
    ],
  },
  comptable: {
    role: 'comptable',
    libelle: 'Comptable / Intendant',
    supports: ['pc'],
    menu: [
      { label: 'Accueil', path: '', icon: Home },
      { label: 'Dépenses', path: 'depenses', icon: Receipt },
      { label: 'Fournisseurs', path: 'fournisseurs', icon: Truck },
      { label: 'Budgets', path: 'budgets', icon: PiggyBank },
      { label: 'Grand livre', path: 'grand-livre', icon: BookText },
      { label: 'Rapprochement Mobile Money', path: 'rapprochement', icon: Scaling },
      { label: 'Moyens de paiement', path: 'moyens-paiement', icon: Smartphone },
      { label: 'Paie', path: 'paie', icon: Wallet },
      { label: 'Impayés', path: 'impayes', icon: ShieldAlert },
      { label: 'Relances d’impayés', path: 'relances', icon: PhoneCall },
      { label: 'Grilles tarifaires', path: 'grilles', icon: ClipboardList },
      messages,
    ],
  },
  enseignant: {
    role: 'enseignant',
    libelle: 'Enseignant',
    supports: ['telephone', 'pc'],
    menu: [
      { label: 'Accueil', path: '', icon: Home },
      { label: 'Appel', path: 'appel', icon: ClipboardCheck },
      { label: 'Notes', path: 'notes', icon: ClipboardList },
      { label: 'Cahier de textes', path: 'cahier', icon: BookOpen },
      { label: 'Emploi du temps', path: 'emploi-du-temps', icon: CalendarDays },
      messages,
      { label: 'Mes heures', path: 'heures', icon: Timer },
    ],
  },
  surveillant: {
    role: 'surveillant',
    libelle: 'Surveillant',
    supports: ['telephone', 'pc'],
    menu: [
      { label: 'Accueil', path: '', icon: Home },
      { label: 'Appel', path: 'appel', icon: ClipboardCheck },
      { label: 'Absences', path: 'absences', icon: CalendarDays },
      { label: 'Incidents', path: 'incidents', icon: ShieldAlert },
      messages,
    ],
  },
  parent: {
    role: 'parent',
    libelle: 'Parent',
    supports: ['telephone'],
    menu: [
      { label: 'Accueil', path: '', icon: Home },
      { label: 'Mes enfants', path: 'enfants', icon: Users },
      { label: 'Notes', path: 'notes', icon: ClipboardList },
      { label: 'Bulletins', path: 'bulletins', icon: ScrollText },
      { label: 'Paiements', path: 'paiements', icon: Wallet },
      messages,
      { label: 'Emploi du temps', path: 'emploi-du-temps', icon: CalendarDays },
      { label: 'Devoirs', path: 'devoirs', icon: BookOpen },
      { label: 'Absences', path: 'absences', icon: ClipboardCheck },
      { label: 'Documents', path: 'documents', icon: FileText },
      { label: 'Transfert', path: 'transfert', icon: ArrowRightLeft },
    ],
  },
  eleve: {
    role: 'eleve',
    libelle: 'Élève',
    supports: ['telephone'],
    menu: [
      { label: 'Accueil', path: '', icon: Home },
      { label: 'Emploi du temps', path: 'emploi-du-temps', icon: CalendarDays },
      { label: 'Devoirs', path: 'devoirs', icon: BookOpen },
      { label: 'Notes', path: 'notes', icon: ClipboardList },
      { label: 'Bulletins', path: 'bulletins', icon: ScrollText },
      messages,
    ],
  },
};

export const ORDRE_ROLES: Role[] = [
  'fondateur',
  'directeur',
  'censeur',
  'secretaire',
  'caissier',
  'comptable',
  'enseignant',
  'surveillant',
  'parent',
  'eleve',
  'admin-plateforme',
];

const nombre = new Intl.NumberFormat('fr-FR');
const compact = new Intl.NumberFormat('fr-FR', { notation: 'compact', maximumFractionDigits: 1 });
const decimal = new Intl.NumberFormat('fr-FR', { minimumFractionDigits: 1, maximumFractionDigits: 1 });

export const fcfa = (n: number) => `${nombre.format(n)} FCFA`;
export const fcfaCompact = (n: number) => `${compact.format(n)} FCFA`;
export const axeCompact = (n: number) => compact.format(n);
export const entier = (n: number) => nombre.format(n);
export const pourcent = (n: number) => `${decimal.format(n)} %`;
export const note = (n: number, sur = 20) => `${decimal.format(n)} / ${sur}`;

export const LIBELLES_MODE: Record<string, string> = {
  especes: 'Espèces',
  'mtn-momo': 'MTN MoMo',
  'moov-money': 'Moov Money',
  'celtiis-cash': 'Celtiis Cash',
  cheque: 'Chèque',
};

/** Montant compact sans l'unité, pour les tuiles (l'unité s'affiche à part). */
export const montantCompact = (n: number) => compact.format(n);

const UNITES = ['zéro', 'un', 'deux', 'trois', 'quatre', 'cinq', 'six', 'sept', 'huit', 'neuf', 'dix', 'onze', 'douze', 'treize', 'quatorze', 'quinze', 'seize'];
const DIZAINES = ['', 'dix', 'vingt', 'trente', 'quarante', 'cinquante', 'soixante', 'soixante', 'quatre-vingt', 'quatre-vingt'];

function moinsDeCent(n: number): string {
  if (n <= 16) return UNITES[n];
  if (n < 20) return `dix-${UNITES[n - 10]}`;
  const d = Math.floor(n / 10);
  let u = n % 10;
  if (d === 7 || d === 9) u += 10;
  const base = DIZAINES[d];
  if (u === 0) return d === 8 ? 'quatre-vingts' : base;
  if (u === 1 && d < 8) return `${base} et un`;
  if (u === 11 && d === 7) return `${base} et onze`;
  return `${base}-${moinsDeCent(u)}`;
}

function moinsDeMille(n: number): string {
  const c = Math.floor(n / 100);
  const r = n % 100;
  const centaines = c === 0 ? '' : c === 1 ? 'cent' : `${UNITES[c]} cent${r === 0 ? 's' : ''}`;
  if (r === 0) return centaines || 'zéro';
  return centaines ? `${centaines} ${moinsDeCent(r)}` : moinsDeCent(r);
}

/** Montant en toutes lettres (reçus) : 125 000 -> « cent vingt-cinq mille ». */
export function enLettres(n: number): string {
  if (n === 0) return 'zéro';
  const millions = Math.floor(n / 1_000_000);
  const milliers = Math.floor((n % 1_000_000) / 1000);
  const reste = n % 1000;
  const parts: string[] = [];
  if (millions) parts.push(`${millions === 1 ? 'un' : moinsDeMille(millions)} million${millions > 1 ? 's' : ''}`);
  // « cents » et « quatre-vingts » perdent leur s devant « mille ».
  if (milliers) parts.push(milliers === 1 ? 'mille' : `${moinsDeMille(milliers).replace(/(cent|vingt)s$/, '$1')} mille`);
  if (reste) parts.push(moinsDeMille(reste));
  return parts.join(' ');
}

export const dateCourte = (iso: string) => {
  const [a, m, j] = iso.slice(0, 10).split('-');
  return `${j}/${m}/${a}`;
};

const dateDuJour = () => {
  const d = new Date();
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
};
/** Date du jeu de démonstration ; la vraie date en mode http. */
export const AUJOURDHUI = (import.meta.env.VITE_API_MODE ?? 'demo') === 'demo' ? '2026-12-10' : dateDuJour();

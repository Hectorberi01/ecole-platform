import { createContext, useContext, useEffect, useState, type ReactNode } from 'react';

export type ModeTheme = 'clair' | 'sombre';

// Palette de données validée (ordre fixe, jamais cyclé) et encres des graphiques.
const COULEURS = {
  clair: {
    serie: ['#257de0', '#f47230', '#00b894'],
    grille: '#e7e7e7',
    axe: '#c2c2c2',
    texte: '#191919',
    texteSecondaire: '#666666',
    surface: '#ffffff',
  },
  sombre: {
    serie: ['#338ced', '#e76624', '#00a888'],
    grille: '#303030',
    axe: '#474747',
    texte: '#efefef',
    texteSecondaire: '#9c9c9c',
    surface: '#191919',
  },
} as const;

export type Couleurs = (typeof COULEURS)[ModeTheme];

interface Theme {
  mode: ModeTheme;
  couleurs: Couleurs;
  basculer: () => void;
}

const ThemeContext = createContext<Theme | null>(null);

function modeInitial(): ModeTheme {
  try {
    const enregistre = localStorage.getItem('ecole.theme');
    if (enregistre === 'clair' || enregistre === 'sombre') return enregistre;
  } catch {
    // ignoré
  }
  return window.matchMedia?.('(prefers-color-scheme: dark)').matches ? 'sombre' : 'clair';
}

export function ThemeProvider({ children }: { children: ReactNode }) {
  const [mode, setMode] = useState<ModeTheme>(modeInitial);

  useEffect(() => {
    document.documentElement.dataset.theme = mode === 'sombre' ? 'dark' : 'light';
    window.ecole?.definirTheme?.(mode === 'sombre' ? 'dark' : 'light');
    try {
      localStorage.setItem('ecole.theme', mode);
    } catch {
      // ignoré
    }
  }, [mode]);

  return (
    <ThemeContext.Provider value={{ mode, couleurs: COULEURS[mode], basculer: () => setMode((m) => (m === 'clair' ? 'sombre' : 'clair')) }}>
      {children}
    </ThemeContext.Provider>
  );
}

export function useTheme(): Theme {
  const theme = useContext(ThemeContext);
  if (!theme) throw new Error('useTheme hors de ThemeProvider');
  return theme;
}

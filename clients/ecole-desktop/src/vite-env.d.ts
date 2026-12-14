/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_API_MODE?: 'demo' | 'http';
  readonly VITE_API_BASE_URL?: string;
}

interface Window {
  // Absent quand le renderer tourne dans un navigateur (npm run dev:web).
  ecole?: {
    appInfo: () => Promise<{ version: string; platform: string }>;
    surMiseAJourPrete: (rappel: (info: { version: string }) => void) => void;
    installerMiseAJour: () => Promise<void>;
    plateforme?: string;
    definirTheme?: (theme: 'light' | 'dark') => void;
  };
}

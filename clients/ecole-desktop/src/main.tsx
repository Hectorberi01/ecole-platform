import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { App } from './App';
import { MODE_DEMO } from './api/client';
import { BASE_URL } from './api/http/authentification';
import { surveillerReseau } from './api/http/reseau';
import { viderDonneesDemo } from './api/http/synchro/viderDemo';
import './styles.css';

// macOS (app Electron) : barre de titre intégrée et barre latérale au matériau natif.
if (window.ecole?.plateforme === 'darwin') document.documentElement.classList.add('mac');

// Mode http : pas de données fictives à côté des données de la plateforme ; coupures réseau suivies.
if (!MODE_DEMO) {
  viderDonneesDemo();
  surveillerReseau(BASE_URL);
}

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
  </StrictMode>,
);

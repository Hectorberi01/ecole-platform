import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { App } from './App';
import { MODE_DEMO } from './api/client';
import { viderDonneesDemo } from './api/http/synchro/viderDemo';
import './styles.css';

// macOS (app Electron) : barre de titre intégrée et barre latérale au matériau natif.
if (window.ecole?.plateforme === 'darwin') document.documentElement.classList.add('mac');

// Mode http : pas de données fictives à côté des données de la plateforme.
if (!MODE_DEMO) viderDonneesDemo();

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
  </StrictMode>,
);

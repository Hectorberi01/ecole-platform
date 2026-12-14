import { defineConfig } from 'vitest/config';
import react from '@vitejs/plugin-react';

// Rendu de tous les écrans en mode http : données vides, puis jeu anonymisé de la prod locale (npm run test:rendu).
export default defineConfig({
  plugins: [react()],
  test: { include: ['tests/rendu/**/*.test.tsx'], environment: 'jsdom', env: { VITE_API_MODE: 'http' }, testTimeout: 120_000 },
});

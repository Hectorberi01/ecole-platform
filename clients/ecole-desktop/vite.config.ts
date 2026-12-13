import { defineConfig, loadEnv } from 'vite';
import react from '@vitejs/plugin-react';

// base relative : le renderer est chargé en file:// une fois packagé.
// En développement, /api est relayé vers la passerelle (pas de CORS) : VITE_PROXY_PASSERELLE, par défaut la prod locale.
export default defineConfig(({ mode }) => ({
  base: './',
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: { '/api': { target: loadEnv(mode, process.cwd(), 'VITE_').VITE_PROXY_PASSERELLE || 'http://localhost:8080', changeOrigin: true } },
  },
  build: { outDir: 'dist', emptyOutDir: true, chunkSizeWarningLimit: 1500 },
}));

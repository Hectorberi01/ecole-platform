import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// base relative : le renderer est chargé en file:// une fois packagé.
export default defineConfig({
  base: './',
  plugins: [react()],
  server: { port: 5173, strictPort: true },
  build: { outDir: 'dist', emptyOutDir: true, chunkSizeWarningLimit: 1500 },
});

import { defineConfig } from 'vitest/config';

// Tests unitaires sur le jeu de démonstration, quel que soit VITE_API_MODE dans .env.
export default defineConfig({
  test: { include: ['tests/unit/**/*.test.ts'], environment: 'node', env: { VITE_API_MODE: 'demo' } },
});

import { defineConfig, devices } from '@playwright/test';

// Parcours testés sur le serveur de dev Vite, comme dans `npm run dev` : React y signale plus d'erreurs qu'en build.
export default defineConfig({
  testDir: 'tests/e2e',
  fullyParallel: true,
  reporter: [['list']],
  use: { baseURL: 'http://localhost:4174', viewport: { width: 1440, height: 900 }, locale: 'fr-FR' },
  projects: [{ name: 'chromium', use: { ...devices['Desktop Chrome'], viewport: { width: 1440, height: 900 } } }],
  webServer: { command: 'npx vite --port 4174 --strictPort', url: 'http://localhost:4174', reuseExistingServer: !process.env.CI, timeout: 120_000 },
});

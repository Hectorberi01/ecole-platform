import { expect, type Page } from '@playwright/test';
import type { Role } from '../../src/domain/roles';

/** Ouvre l'app avec un rôle donné et échoue sur toute erreur de la page. */
export async function ouvrir(page: Page, role: Role, chemin = '') {
  const erreurs: string[] = [];
  page.on('pageerror', (e) => erreurs.push(e.message));
  page.on('console', (m) => m.type() === 'error' && erreurs.push(m.text()));
  // Compte de démonstration (tous les rôles), déjà connecté.
  await page.addInitScript((r) => {
    localStorage.setItem('ecole.compte', JSON.stringify('c-demo'));
    localStorage.setItem('ecole.session', JSON.stringify({ ecoleId: r === 'admin-plateforme' ? 'plateforme' : 'e-calavi', role: r }));
  }, role);
  await page.goto(`/#/${chemin}`);
  await expect(page.locator('main .page-header, main .empty-state').first()).toBeVisible();
  return erreurs;
}

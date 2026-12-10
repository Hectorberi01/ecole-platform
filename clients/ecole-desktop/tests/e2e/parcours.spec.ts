import { expect, test } from '@playwright/test';
import { ORDRE_ROLES } from '../../src/domain/roles';
import { ouvrir } from './outils';

for (const role of ORDRE_ROLES) {
  test(`tableau de bord : ${role}`, async ({ page }) => {
    const erreurs = await ouvrir(page, role);
    await expect(page.locator('main .card, main .stat').first()).toBeVisible();
    expect(erreurs).toEqual([]);
  });
}

test('caissier : encaisser en espèces puis retrouver le reçu sur l’accueil', async ({ page }) => {
  const erreurs = await ouvrir(page, 'caissier', 'caisse');
  await page.getByLabel('Rechercher un élève').fill('Tossou');
  await page.getByRole('button', { name: 'Choisir' }).first().click();
  await page.getByRole('button', { name: /^Solde/ }).click();
  await page.getByRole('button', { name: /^Encaisser \d/ }).click();
  await expect(page.locator('main h1')).toHaveText(/^Reçu REC-P01-2026-\d{6}$/);
  const numero = (await page.locator('main h1').textContent())!.replace('Reçu ', '');
  await expect(page.getByText(/francs CFA\)/)).toBeVisible();
  await page.getByRole('link', { name: 'Accueil' }).click();
  await expect(page.locator('main tbody code', { hasText: numero })).toBeVisible();
  expect(erreurs).toEqual([]);
});

test('secrétaire : valider une inscription en attente', async ({ page }) => {
  await ouvrir(page, 'secretaire', 'inscriptions');
  await page.locator('tbody .badge', { hasText: 'Demandée' }).first().click();
  await page.getByRole('button', { name: 'Valider' }).click();
  await expect(page.locator('main .badge', { hasText: 'Validée' })).toBeVisible();
});

test('enseignant : faire l’appel', async ({ page }) => {
  await ouvrir(page, 'enseignant', 'appel');
  await page.locator('tbody .badge', { hasText: 'À faire' }).first().click();
  await page.getByRole('button', { name: 'Tous présents' }).click();
  await page.getByRole('button', { name: 'Absent' }).first().click();
  await page.getByRole('button', { name: 'Valider l’appel' }).click();
  await expect(page.getByText(/Appel validé : 1 absent/)).toBeVisible();
});

test('enseignant : saisir des notes au clavier', async ({ page }) => {
  await ouvrir(page, 'enseignant', 'notes/ev-4b-i3');
  await page.locator('input.note-input').first().click();
  await page.keyboard.type('12');
  await page.keyboard.press('Enter');
  await page.keyboard.type('a');
  await page.keyboard.type('15,5');
  await expect(page.locator('.stat-value').first()).toHaveText(/^3 \/ \d+$/);
  await expect(page.locator('input.note-input').nth(2)).toHaveValue('15,5');
});

test('parent : payer par Mobile Money', async ({ page }) => {
  await ouvrir(page, 'parent', 'paiements');
  await page.getByRole('button', { name: 'Payer' }).first().click();
  await page.getByRole('button', { name: 'Suivant' }).click();
  await page.getByRole('button', { name: 'Suivant' }).click();
  await page.getByRole('button', { name: 'Confirmer' }).click();
  await expect(page.getByText('Paiement réussi')).toBeVisible({ timeout: 6000 });
});

test('accès refusé hors du menu du rôle', async ({ page }) => {
  await ouvrir(page, 'caissier', 'classes');
  await expect(page.getByText('Accès refusé')).toBeVisible();
});

test('censeur : publication bloquée tant qu’un conflit existe', async ({ page }) => {
  await ouvrir(page, 'censeur', 'emploi-du-temps');
  await expect(page.locator('.tt-conflict')).toHaveCount(1);
  await expect(page.getByRole('button', { name: 'Publier' })).toBeDisabled();
});

test('messages : ouvrir une conversation et répondre (école de Cotonou)', async ({ page }) => {
  const erreurs: string[] = [];
  page.on('pageerror', (e) => erreurs.push(e.message));
  page.on('console', (m) => m.type() === 'error' && erreurs.push(m.text()));
  await page.addInitScript(() => {
    localStorage.setItem('ecole.compte', JSON.stringify('c-demo'));
    localStorage.setItem('ecole.session', JSON.stringify({ ecoleId: 'e-cotonou', role: 'fondateur' }));
  });
  await page.goto('/#/messages');
  await page.getByText('Afiavi Dossou').first().click();
  await page.getByLabel('Message').fill('Accord pour la sortie.');
  await page.getByRole('button', { name: 'Envoyer' }).click();
  await expect(page.locator('.bubble.mine', { hasText: 'Accord pour la sortie.' })).toBeVisible();
  expect(erreurs).toEqual([]);
});

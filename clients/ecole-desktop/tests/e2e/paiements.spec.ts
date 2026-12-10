import { expect, test, type Page } from '@playwright/test';
import { ouvrir } from './outils';

/** Ligne dont la première cellule porte exactement ce nom, dans la carte donnée (ou la page). */
function ligne(page: Page, nom: string, carte?: string) {
  const zone = carte ? page.locator('section.card', { hasText: carte }) : page.locator('main');
  return zone.locator('tbody tr').filter({ has: page.locator('td:first-child strong', { hasText: new RegExp(`^${nom}$`) }) });
}
const OPERATEURS = 'Proposés par la plateforme';
const MOYENS = 'Ce que voient les parents';

async function changerRole(page: Page, ecole: string, role: string) {
  await page.locator('.appbar').getByLabel('École').selectOption({ label: ecole });
  await page.locator('.appbar').getByLabel('Rôle').selectOption({ label: role });
}

test('plateforme : mettre un opérateur en maintenance, l’école le voit', async ({ page }) => {
  const erreurs = await ouvrir(page, 'admin-plateforme', 'paiements-plateforme');
  await ligne(page, 'Moov Money').click();
  await page.getByRole('button', { name: 'Mettre en maintenance' }).click();
  await page.getByLabel('Motif (obligatoire)').fill('Incident chez Moov, retour prévu demain.');
  await page.getByRole('dialog', { name: /maintenance/ }).getByRole('button', { name: 'Mettre en maintenance' }).click();
  await page.getByRole('button', { name: 'Fermer' }).click();
  await expect(ligne(page, 'Moov Money')).toContainText('En maintenance');

  await changerRole(page, 'CS Les Lauriers Calavi', 'Fondateur');
  await page.getByRole('link', { name: 'Paramètres de l’école' }).click();
  await page.getByRole('tab', { name: 'Moyens de paiement' }).click();
  await expect(ligne(page, 'Moov Money', MOYENS)).toContainText('Opérateur en maintenance');
  await expect(page.getByText('Incident chez Moov, retour prévu demain.')).toBeVisible();
  expect(erreurs).toEqual([]);
});

test('plateforme : passer en production demande une confirmation', async ({ page }) => {
  await ouvrir(page, 'admin-plateforme', 'paiements-plateforme');
  await ligne(page, 'KkiaPay').click();
  await expect(page.getByRole('button', { name: 'Réactiver' })).toBeDisabled();
  await page.getByRole('radio', { name: 'Production' }).click();
  await page.getByRole('button', { name: 'Enregistrer les réglages' }).click();
  await expect(page.getByText('Les paiements KkiaPay deviennent réels : les parents seront débités.')).toBeVisible();
});

test('fondateur : configurer FedaPay avec son compte, puis Celtiis Cash est payable à la caisse', async ({ page }) => {
  await ouvrir(page, 'fondateur', 'parametres/paiements');
  await expect(ligne(page, 'Celtiis Cash', MOYENS)).toContainText('Aucun opérateur choisi');
  await ligne(page, 'FedaPay', OPERATEURS).getByRole('button', { name: 'Configurer' }).click();
  const panneau = page.getByRole('dialog', { name: 'Configurer FedaPay' });
  await expect(panneau.getByRole('button', { name: 'Enregistrer et tester' })).toBeDisabled();
  await panneau.getByLabel('Clé publique').fill('pk_live_1234567890abcdef');
  await panneau.getByLabel('Clé secrète').fill('sk_live_supersecret9z9z');
  await expect(panneau.getByText('/fedapay/e-calavi')).toBeVisible();
  await panneau.getByRole('button', { name: 'Enregistrer et tester' }).click();
  await expect(ligne(page, 'FedaPay', OPERATEURS)).toContainText('Vérifié');
  // Le secret saisi n'est jamais réaffiché.
  await expect(page.getByText('sk_live_supersecret9z9z')).toHaveCount(0);

  await page.getByLabel('Opérateur pour Celtiis Cash').locator('select').selectOption({ label: 'FedaPay' });
  await expect(ligne(page, 'Celtiis Cash', MOYENS)).toContainText('Disponible');

  await changerRole(page, 'CS Les Lauriers Calavi', 'Caissier');
  await page.getByRole('link', { name: 'Caisse', exact: true }).click();
  await page.getByLabel('Rechercher un élève').fill('Tossou');
  await page.getByRole('button', { name: 'Choisir' }).first().click();
  await page.getByText('Mobile Money', { exact: true }).click();
  await expect(page.locator('main').getByLabel('Opérateur').locator('option')).toHaveText(['MTN MoMo', 'Moov Money', 'Celtiis Cash']);
});

test('fondateur : changer le compte de reversement demande une confirmation', async ({ page }) => {
  await ouvrir(page, 'fondateur', 'parametres/paiements');
  await ligne(page, 'Moov Money', OPERATEURS).getByRole('button', { name: 'Modifier' }).click();
  await page.getByLabel('Numéro du compte').fill('+229 01 61 99 88 77');
  await page.getByRole('button', { name: 'Enregistrer', exact: true }).click();
  await expect(page.getByText('Les prochains reversements iront vers : Moov Money +229 01 61 99 88 77.')).toBeVisible();
  await page.getByRole('button', { name: 'Confirmer' }).click();
  await expect(page.getByText(/Configuration modifiée \(compte de la plateforme\)/)).toBeVisible();
});

test('comptable : moyens de paiement en lecture seule', async ({ page }) => {
  await ouvrir(page, 'comptable', 'moyens-paiement');
  await expect(page.getByText('Lecture seule : seul le fondateur modifie les moyens de paiement de l’école.')).toBeVisible();
  await expect(page.getByRole('button', { name: 'Configurer' })).toHaveCount(0);
  await expect(page.getByRole('button', { name: 'Modifier' })).toHaveCount(0);
  await expect(page.getByRole('button', { name: 'Tester' }).first()).toBeVisible();
});

test('parent : seuls les moyens ouverts, frais ajoutés quand l’école le décide', async ({ page }) => {
  await ouvrir(page, 'parent', 'paiements');
  await page.getByRole('button', { name: 'Payer' }).first().click();
  await page.getByRole('button', { name: 'Suivant' }).click();
  await expect(page.locator('.radio-card')).toHaveText(['MTN MoMo', 'Moov Money']);
  await page.locator('.radio-card', { hasText: 'Moov Money' }).click();
  await page.getByRole('button', { name: 'Suivant' }).click();
  await expect(page.getByText('Frais de paiement')).toBeVisible();
  await expect(page.getByText('Total débité')).toBeVisible();
});

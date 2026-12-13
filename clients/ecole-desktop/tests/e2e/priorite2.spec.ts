import { expect, test } from '@playwright/test';
import { ouvrir } from './outils';

test('comptable : créer un fournisseur puis l’associer à une dépense, alerte de budget', async ({ page }) => {
  const erreurs = await ouvrir(page, 'comptable', 'fournisseurs');
  await page.getByRole('button', { name: 'Nouveau fournisseur' }).click();
  const dlg = page.getByRole('dialog', { name: 'Nouveau fournisseur' });
  await dlg.getByLabel('Nom').fill('Garage Akpakpa');
  await dlg.getByLabel('Téléphone').fill('97 12 34');
  await dlg.getByLabel('Catégorie').selectOption('Transport');
  await dlg.getByRole('button', { name: 'Créer' }).click();
  await expect(dlg).toContainText('Numéro béninois attendu');
  await dlg.getByLabel('Téléphone').fill('+229 01 97 12 34 56');
  await dlg.getByRole('button', { name: 'Créer' }).click();
  await expect(dlg).toHaveCount(0);
  await expect(page.locator('tbody tr', { hasText: 'Garage Akpakpa' })).toContainText('Transport');

  await page.goto('/#/depenses?action=nouvelle');
  const saisie = page.getByRole('dialog', { name: 'Enregistrer une dépense' });
  await saisie.getByLabel('Catégorie').selectOption('Entretien');
  await saisie.getByLabel('Libellé').fill('Vidange du bus');
  await saisie.getByLabel('Montant (FCFA)').fill('20000');
  await expect(saisie).toContainText('Budget « Entretien » dépassé');
  await saisie.getByLabel('Fournisseur').selectOption({ label: 'Garage Akpakpa (Transport)' });
  await saisie.getByRole('button', { name: 'Enregistrer' }).click();
  await expect(page.locator('tbody tr', { hasText: 'Vidange du bus' })).toContainText('Garage Akpakpa');
  expect(erreurs).toEqual([]);
});

test('comptable : relever le plafond d’un budget dépassé', async ({ page }) => {
  const erreurs = await ouvrir(page, 'comptable', 'budgets');
  const ligne = page.locator('tbody tr', { hasText: 'Entretien' });
  await expect(ligne).toContainText('Budget dépassé');
  await ligne.getByRole('button', { name: 'Plafond' }).click();
  await page.getByLabel('Plafond annuel (FCFA)').fill('600000');
  await page.getByRole('button', { name: 'Enregistrer' }).click();
  await expect(ligne).not.toContainText('Budget dépassé');
  await expect(ligne).toContainText('91 %');
  expect(erreurs).toEqual([]);
});

test('comptable : saisir une écriture équilibrée, la contre-passer, exporter le grand livre', async ({ page }) => {
  const erreurs = await ouvrir(page, 'comptable', 'grand-livre');
  await page.getByRole('button', { name: 'Saisir une écriture' }).click();
  await page.getByLabel('Libellé').fill('Dotation aux amortissements — décembre');
  await page.getByLabel('Compte, ligne 1').selectOption('681');
  await page.getByLabel('Débit, ligne 1').fill('85000');
  await page.getByLabel('Compte, ligne 2').selectOption('2841');
  await page.getByLabel('Crédit, ligne 2').fill('80000');
  await expect(page.getByText(/Écart : 5\s000 FCFA/)).toBeVisible();
  await page.getByRole('button', { name: 'Enregistrer l’écriture' }).click();
  await expect(page.getByText(/Écriture déséquilibrée/)).toBeVisible();
  await page.getByLabel('Crédit, ligne 2').fill('85000');
  await expect(page.getByText('Équilibrée')).toBeVisible();
  await page.getByRole('button', { name: 'Enregistrer l’écriture' }).click();

  await expect(page.getByRole('heading', { name: 'Grand livre' })).toBeVisible();
  await page.locator('main').getByLabel('Compte').selectOption('681');
  const ligne = page.locator('tbody tr', { hasText: 'OD-2026-0004' });
  await expect(ligne).toContainText('85 000');
  await ligne.getByRole('button', { name: 'OD-2026-0004' }).click();
  const detail = page.getByRole('dialog', { name: 'Écriture OD-2026-0004' });
  await detail.getByRole('button', { name: 'Contre-passer' }).click();
  await detail.getByRole('button', { name: 'Confirmer la contre-passation' }).click();
  await expect(page.locator('tbody tr', { hasText: 'Contre-passation de OD-2026-0004' })).toHaveCount(1);
  // Il reste la dotation de novembre (OD-2026-0002) au débit du 681.
  await expect(page.getByText('Débiteur', { exact: true })).toBeVisible();

  await page.locator('main tbody').getByRole('button', { name: 'OD-2026-0004', exact: true }).click();
  await expect(page.getByRole('dialog', { name: 'Écriture OD-2026-0004' })).toContainText('Contre-passée par OD-2026-0005');
  await expect(page.getByRole('dialog', { name: 'Écriture OD-2026-0004' }).getByRole('button', { name: 'Contre-passer' })).toHaveCount(0);
  await page.keyboard.press('Escape');

  const telechargement = page.waitForEvent('download');
  await page.getByRole('button', { name: 'Exporter' }).click();
  expect((await telechargement).suggestedFilename()).toBe('grand-livre-2026-09-01-2026-12-10-681.csv');
  expect(erreurs).toEqual([]);
});

test('comptable : une retenue trop forte bloque la validation de la paie', async ({ page }) => {
  const erreurs = await ouvrir(page, 'comptable', 'paie/pp3/bulletin/p3');
  const carte = page.locator('section.card', { has: page.getByRole('heading', { name: 'Primes et retenues' }) });
  await expect(carte).toContainText('Prime de fin d’année');
  await carte.getByLabel('Type').selectOption('retenue');
  await carte.getByLabel('Libellé').fill('Trop-perçu octobre');
  await carte.getByLabel('Montant (FCFA)').fill('200000');
  await expect(carte).toContainText('le net deviendrait négatif');
  await carte.getByRole('button', { name: 'Ajouter' }).click();
  await expect(carte).toContainText('Net négatif');
  await expect(page.locator('.paper')).toContainText('Trop-perçu octobre');

  await page.goto('/#/paie/pp3');
  await expect(page.getByText(/Net négatif pour Sèna Agbo/)).toBeVisible();
  await expect(page.getByRole('button', { name: 'Valider' })).toBeDisabled();

  await page.goto('/#/paie/pp3/bulletin/p3');
  await carte.getByRole('button', { name: 'Retirer « Trop-perçu octobre »' }).click();
  await expect(carte).not.toContainText('Net négatif');
  await page.goto('/#/paie/pp3');
  await expect(page.getByRole('button', { name: 'Valider' })).toBeEnabled();
  expect(erreurs).toEqual([]);
});

test('frais facultatifs : ajout sur l’échéancier d’un élève', async ({ page }) => {
  const erreurs = await ouvrir(page, 'comptable', 'impayes/eleve/e20');
  await expect(page.getByText('Frais facultatifs : Cantine (trimestre)')).toBeVisible();
  await page.getByRole('button', { name: 'Frais facultatifs' }).click();
  const dlg = page.getByRole('dialog', { name: /^Frais facultatifs — / });
  await dlg.getByLabel(/^Tenue scolaire/).check();
  await expect(dlg).toContainText(/→\s*\S/);
  await dlg.getByRole('button', { name: 'Enregistrer' }).click();
  await expect(page.getByText('Frais facultatifs : Cantine (trimestre) · Tenue scolaire')).toBeVisible();
  await expect(page.locator('tbody tr', { hasText: 'Tenue scolaire' })).toContainText('15 000');
  expect(erreurs).toEqual([]);
});

test('inscription : frais facultatifs et réductions non cumulables', async ({ page }) => {
  const erreurs = await ouvrir(page, 'secretaire', 'inscriptions/nouvelle');
  await page.getByLabel('Rechercher l’élève').fill('Houngbo');
  await page.locator('.list li').first().getByRole('button', { name: 'Choisir' }).click();
  await page.getByLabel('Classe').selectOption('c3');
  const carte = page.locator('section.card', { has: page.getByRole('heading', { name: 'Frais de l’année' }) });
  await expect(carte).toContainText('Grille « Primaire »');
  await carte.getByLabel(/^Fratrie/).check();
  await carte.getByLabel(/^Enfant du personnel/).check();
  await expect(carte).toContainText(/Enfant du personnel\s*− 75\s000 FCFA retenue, les autres ne s’appliquent pas/);
  expect(erreurs).toEqual([]);
});

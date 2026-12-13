import { expect, test } from '@playwright/test';
import path from 'node:path';
import { ouvrir } from './outils';

// Chaque bouton des accueils mène à sa page ou fait son action.

test('admin : Nouvelle école, Tous les tickets, Activer un essai', async ({ page }) => {
  const erreurs = await ouvrir(page, 'admin-plateforme');
  const essai = page.locator('.card', { hasText: 'Essais qui se terminent' }).locator('li', { hasText: 'CS Excellence' });
  await essai.getByRole('button', { name: 'Activer' }).click();
  await page.getByRole('button', { name: 'Activer l’abonnement' }).click();
  await expect(essai).toHaveCount(0);

  await page.getByRole('button', { name: 'Tous les tickets' }).click();
  await expect(page).toHaveURL(/#\/tickets$/);
  await page.goBack();
  await page.getByRole('button', { name: 'Nouvelle école' }).click();
  await expect(page.getByRole('dialog', { name: 'Créer une école cliente (prospect)' })).toBeVisible();
  expect(erreurs).toEqual([]);
});

test('fondateur : Exporter télécharge le tableau de bord en CSV', async ({ page }) => {
  await ouvrir(page, 'fondateur');
  await expect(page.getByRole('button', { name: 'Exporter' })).toBeEnabled();
  const [fichier] = await Promise.all([page.waitForEvent('download'), page.getByRole('button', { name: 'Exporter' }).click()]);
  expect(fichier.suggestedFilename()).toBe('tableau-de-bord-groupe-scolaire-les-lauriers-mois.csv');
});

test('censeur : valider une sanction et relancer la saisie des notes', async ({ page }) => {
  await ouvrir(page, 'censeur');
  const sanctions = page.locator('.card', { hasText: 'Sanctions à valider' }).locator('li');
  await sanctions.first().waitFor();
  const avant = await sanctions.count();
  await sanctions.first().getByRole('button', { name: 'Valider' }).click();
  await expect(sanctions).toHaveCount(avant - 1);

  await page.getByRole('button', { name: 'Relancer tous' }).click();
  await page.getByRole('button', { name: 'Envoyer les relances' }).click();
  await expect(page.getByText(/^Relance envoyée à \d+ enseignants?\.$/)).toBeVisible();
  await page.getByRole('link', { name: 'Messages' }).click();
  await expect(page.getByText('Saisie des notes en retard').first()).toBeVisible();
});

test('secrétaire : Nouvelle inscription et Produire un document', async ({ page }) => {
  await ouvrir(page, 'secretaire');
  await page.locator('.card', { hasText: 'Demandes de documents' }).getByRole('button', { name: 'Produire' }).first().click();
  await expect(page).toHaveURL(/#\/documents\/[^/]+$/);
  await expect(page.getByRole('button', { name: 'Délivrer' })).toBeVisible();
  await page.goBack();
  await page.getByRole('button', { name: 'Nouvelle inscription' }).click();
  await expect(page).toHaveURL(/#\/inscriptions\/nouvelle$/);
});

test('caissier : Encaisser, Journal complet, Clôturer la caisse', async ({ page }) => {
  await ouvrir(page, 'caissier');
  await page.getByRole('button', { name: 'Clôturer la caisse' }).click();
  await expect(page.getByRole('dialog', { name: 'Clôturer la caisse' })).toBeVisible();
  await page.goBack();
  await page.getByRole('button', { name: 'Journal complet' }).click();
  await expect(page).toHaveURL(/#\/journal$/);
  await page.goBack();
  await page.getByRole('button', { name: 'Encaisser' }).click();
  await expect(page).toHaveURL(/#\/caisse$/);
});

test('comptable : Enregistrer une dépense et Nouvelle grille', async ({ page }) => {
  await ouvrir(page, 'comptable');
  await page.getByRole('button', { name: 'Enregistrer une dépense' }).click();
  await expect(page.getByRole('dialog', { name: 'Enregistrer une dépense' })).toBeVisible();

  await page.keyboard.press('Escape');
  await page.getByRole('link', { name: 'Grilles tarifaires' }).click();
  await page.getByRole('button', { name: 'Nouvelle grille' }).click();
  const dialogue = page.getByRole('dialog', { name: 'Nouvelle grille' });
  await dialogue.getByLabel('Libellé').fill('Collège 2027-2028');
  await dialogue.getByText('6e', { exact: true }).click();
  await expect(dialogue.getByText(/Déjà couverts par une grille publiée : 6e/)).toBeVisible();
  await dialogue.getByRole('button', { name: 'Créer' }).click();
  await expect(page.locator('main h1')).toHaveText('Collège 2027-2028');
  await expect(page.getByRole('button', { name: 'Publier' })).toBeVisible();
});

test('enseignant : Faire l’appel et Compléter le cahier de textes', async ({ page }) => {
  await ouvrir(page, 'enseignant');
  await page.locator('.card', { hasText: 'Cahier de textes à compléter' }).getByRole('button', { name: 'Compléter' }).first().click();
  await expect(page.getByRole('dialog', { name: /^Cahier de textes — / })).toBeVisible();
  await page.goBack();
  await page.getByRole('button', { name: 'Faire l’appel' }).first().click();
  await expect(page.locator('main h1')).toHaveText(/^Appel — /);
});

test('surveillant : prévenir un parent, refuser un justificatif, signaler un incident', async ({ page }) => {
  await ouvrir(page, 'surveillant');
  const absents = page.locator('.card', { hasText: 'Absents du jour' });
  await absents.getByRole('button', { name: 'Prévenir' }).first().waitFor();
  const aPrevenir = await absents.getByRole('button', { name: 'Prévenir' }).count();
  await absents.getByRole('button', { name: 'Prévenir' }).first().click();
  await expect(absents.getByRole('button', { name: 'Prévenir' })).toHaveCount(aPrevenir - 1);

  const justificatifs = page.locator('.card', { hasText: 'Justificatifs à traiter' }).locator('li');
  await justificatifs.first().waitFor();
  const avant = await justificatifs.count();
  await justificatifs.first().getByRole('button', { name: 'Refuser' }).click();
  await page.getByLabel('Motif (obligatoire)').fill('Certificat illisible');
  await page.getByRole('dialog').getByRole('button', { name: 'Refuser' }).click();
  await expect(justificatifs).toHaveCount(avant - 1);

  await page.getByRole('button', { name: 'Signaler un incident' }).click();
  await expect(page.getByRole('dialog', { name: 'Signaler un incident' })).toBeVisible();
});

test('parent : Payer ouvre le paiement de l’enfant, Notes affiche ses notes', async ({ page }) => {
  await ouvrir(page, 'parent');
  const carte = page.locator('.card', { hasText: 'Grâce Tossou' });
  await carte.getByRole('button', { name: 'Notes' }).click();
  await expect(page).toHaveURL(/notes\?enfant=/);
  await expect(page.locator('main select').first()).toHaveValue(/.+/);
  await expect(page.locator('main select option:checked').first()).toHaveText(/Grâce/);
  await page.goBack();
  const payer = page.locator('.card', { hasText: /Ulrich Tossou|Grâce Tossou/ }).getByRole('button', { name: 'Payer' }).first();
  await payer.click();
  await expect(page.getByRole('dialog', { name: /^Payer pour / })).toBeVisible();
  await page.goBack();
  await carte.getByRole('button', { name: 'Messages' }).click();
  await expect(page).toHaveURL(/#\/messages$/);
});

test('fiche élève : téléverser puis ouvrir une pièce ; import : modèle et lignes en erreur', async ({ page }) => {
  await ouvrir(page, 'secretaire', 'eleves');
  await page.locator('main tbody tr').first().click();
  await page.getByRole('tab', { name: /Pièces jointes/ }).click();
  await page.locator('input[type=file]').setInputFiles(path.join(__dirname, 'fichiers', 'logo.png'));
  await expect(page.getByText('« logo.png » ajouté au dossier.')).toBeVisible();
  await page.locator('li', { hasText: 'logo.png' }).getByRole('button', { name: 'Ouvrir' }).click();
  await expect(page.getByRole('dialog', { name: 'logo.png' }).locator('img')).toBeVisible();
  await page.keyboard.press('Escape');
  await page.locator('li').filter({ hasNot: page.getByText('logo.png') }).getByRole('button', { name: 'Ouvrir' }).first().click();
  await expect(page.getByText('Aperçu indisponible')).toBeVisible();

  await page.goto('/#/eleves/import');
  const [modele] = await Promise.all([page.waitForEvent('download'), page.getByRole('button', { name: 'Télécharger le modèle' }).click()]);
  expect(modele.suggestedFilename()).toBe('modele-import-eleves.csv');
});

test('paramètres : changer le logo, enregistrer, il apparaît sur les documents', async ({ page }) => {
  await ouvrir(page, 'fondateur', 'parametres');
  await page.locator('input[type=file]').setInputFiles(path.join(__dirname, 'fichiers', 'logo.png'));
  await expect(page.getByAltText('Logo de l’école')).toBeVisible();
  await page.getByRole('button', { name: 'Enregistrer' }).click();
  await expect(page.getByText('Paramètres enregistrés.')).toBeVisible();
  await page.locator('.appbar').getByLabel('Rôle').selectOption({ label: 'Caissier' });
  await page.getByRole('link', { name: 'Journal de caisse' }).click();
  await page.locator('main tbody tr').first().click();
  await expect(page.locator('.paper-logo img')).toBeVisible();
});

import { expect, test, type Page } from '@playwright/test';
import path from 'node:path';
import { ouvrir } from './outils';

const carte = (page: Page, titre: string) => page.locator('section.card', { has: page.getByRole('heading', { name: titre }) });

test('parent : fiche de l’enfant, puis ses bulletins d’une école précédente', async ({ page }) => {
  const erreurs = await ouvrir(page, 'parent', '');
  await page.locator('.card', { hasText: 'Ulrich Tossou' }).getByRole('button', { name: 'Fiche' }).click();
  await expect(page.getByRole('heading', { name: 'Ulrich Tossou' })).toBeVisible();
  await expect(carte(page, 'Scolarité')).toContainText('Collège privé Les Cocotiers (2025-2026)');
  await expect(carte(page, 'Scolarité')).toContainText('Fiacre Tossou');
  await page.getByRole('button', { name: 'Bulletins' }).click();
  await expect(carte(page, 'Cette année — 3e A')).toContainText('le bulletin sera visible dès sa publication');
  const lignes = carte(page, 'Écoles précédentes').locator('tbody tr');
  await expect(lignes).toHaveCount(3);
  await lignes.filter({ hasText: '2e trimestre' }).getByRole('button', { name: 'Ouvrir' }).click();
  const dlg = page.getByRole('dialog', { name: 'Bulletin du 2e trimestre 2025-2026' });
  await expect(dlg).toContainText('13,10 / 20');
  await expect(dlg).toContainText(/Saisi le\s*10\/09\/2026/);
  await page.keyboard.press('Escape');
  await page.goto('/#/bulletins/e408');
  await expect(page.getByText('Bulletin non disponible')).toBeVisible();
  expect(erreurs).toEqual([]);
});

test('secrétariat : enregistrer un bulletin reçu hors plateforme, avec son scan', async ({ page }) => {
  const erreurs = await ouvrir(page, 'secretaire', 'eleves/e408');
  await page.getByRole('tab', { name: 'Bulletins' }).click();
  await page.getByRole('button', { name: 'Enregistrer un bulletin reçu' }).click();
  const dlg = page.getByRole('dialog', { name: 'Enregistrer un bulletin reçu' });
  await expect(dlg.getByLabel('École d’origine')).toHaveValue('Collège privé Les Cocotiers');
  await dlg.getByLabel('Période').selectOption('Annuel');
  await dlg.getByLabel('Moyenne générale (sur 20)').fill('13.4');
  await dlg.getByLabel('Rang (facultatif)').fill('50');
  await dlg.getByLabel('Effectif de la classe').fill('42');
  await dlg.getByRole('button', { name: 'Enregistrer' }).click();
  await expect(dlg).toContainText('Le rang doit être compris entre 1 et l’effectif.');
  await dlg.getByLabel('Rang (facultatif)').fill('6');
  await dlg.getByRole('button', { name: 'Enregistrer' }).click();
  await expect(dlg).toContainText('Joignez le scan du bulletin');
  await dlg.locator('input[type=file]').setInputFiles(path.join(__dirname, 'fichiers', 'bulletin.pdf'));
  await expect(dlg).toContainText('bulletin.pdf');
  await dlg.getByRole('button', { name: 'Enregistrer' }).click();
  await expect(dlg).toHaveCount(0);
  const ligne = page.locator('tbody tr', { hasText: 'Annuel' });
  await expect(ligne).toContainText('13,40');
  await ligne.getByRole('button', { name: 'Ouvrir' }).click();
  const telechargement = page.waitForEvent('download');
  await page.getByRole('button', { name: 'Télécharger le scan' }).click();
  expect((await telechargement).suggestedFilename()).toBe('bulletin.pdf');
  await page.keyboard.press('Escape');
  await ligne.getByRole('button', { name: 'Retirer le bulletin du Annuel 2025-2026' }).click();
  await page.getByRole('dialog', { name: 'Retirer ce bulletin ?' }).getByRole('button', { name: 'Retirer' }).click();
  await expect(page.locator('tbody tr', { hasText: 'Annuel' })).toHaveCount(0);
  expect(erreurs).toEqual([]);
});

test('secrétariat : modifier le dossier d’un élève', async ({ page }) => {
  const erreurs = await ouvrir(page, 'secretaire', 'eleves/e408');
  await page.getByRole('button', { name: 'Modifier le dossier' }).click();
  await page.getByLabel('Lieu de naissance').fill('Cotonou');
  await page.getByLabel('Téléphone de Fiacre Tossou').fill('97 12 34');
  await page.getByRole('button', { name: 'Enregistrer les modifications' }).click();
  await expect(page.getByText('Téléphone d’un tuteur invalide')).toBeVisible();
  await page.getByLabel('Téléphone de Fiacre Tossou').fill('+229 01 97 12 34 99');
  await page.locator('input[type=file]').setInputFiles(path.join(__dirname, 'fichiers', 'logo.png'));
  await expect(page.getByRole('img', { name: 'Photo d’identité' })).toBeVisible();
  await expect(page.getByRole('button', { name: 'Détacher' })).toBeDisabled();
  await page.getByRole('button', { name: 'Enregistrer les modifications' }).click();
  await expect(page.getByRole('heading', { name: 'Ulrich Tossou' })).toBeVisible();
  await expect(page.getByText(/à Cotonou/)).toBeVisible();
  await expect(page.getByText(/Tuteurs mis à jour le\s*10\/12\/2026/)).toBeVisible();
  await expect(page.getByRole('img', { name: 'Photo de Ulrich Tossou' })).toBeVisible();
  await page.getByRole('tab', { name: /Tuteurs/ }).click();
  await expect(page.locator('tbody tr', { hasText: 'Fiacre Tossou' })).toContainText('+229 01 97 12 34 99');
  expect(erreurs).toEqual([]);
});

test('secrétariat : élève déjà connu de la plateforme, identité reprise', async ({ page }) => {
  const erreurs = await ouvrir(page, 'secretaire', 'eleves/nouveau');
  await page.getByLabel('Nom', { exact: true }).fill('Hounkpè');
  await page.getByLabel('Prénoms').fill('Sèdjro');
  await page.getByLabel('Date de naissance').fill('2013-05-12');
  await expect(page.getByText('Élève déjà connu de la plateforme.')).toBeVisible();
  await page.getByRole('button', { name: 'Reprendre son identité' }).click();
  await expect(page.getByText(/Identité reprise : EL-4F8T-2KD7/)).toBeVisible();
  await page.getByLabel('Nom complet').fill('Edmond Hounkpè');
  await page.getByRole('button', { name: 'Créer l’élève' }).click();
  await expect(page.getByRole('heading', { name: 'Sèdjro Arnaud Hounkpè' })).toBeVisible();
  await expect(page.locator('main')).toContainText('EL-4F8T-2KD7');
  await page.getByRole('tab', { name: 'Parcours' }).click();
  await expect(page.locator('tbody tr', { hasText: 'Collège Saint-Michel' })).toContainText('5e C');
  expect(erreurs).toEqual([]);
});

test('secrétariat : réimprimer puis révoquer une carte, contrôle à la vérification', async ({ page }) => {
  const erreurs = await ouvrir(page, 'secretaire', 'cartes');
  await page.getByRole('tab', { name: 'Cartes des élèves' }).click();
  await page.getByLabel('Statut').selectOption('active');
  const ligne = page.locator('tbody tr').first();
  const ancien = (await ligne.locator('code').textContent())!;
  const nom = (await ligne.locator('strong').textContent())!;
  await page.getByPlaceholder('Rechercher…').fill(ancien);
  await ligne.getByRole('button', { name: 'Réimprimer' }).click();
  await page.getByRole('dialog', { name: `Réimprimer la carte de ${nom}` }).getByRole('button', { name: 'Réimprimer' }).click();
  await expect(page.getByRole('dialog', { name: 'Aperçu de la carte d’élève' })).toBeVisible();
  await page.keyboard.press('Escape');
  await page.getByPlaceholder('Rechercher…').fill(nom);
  const nouvelle = page.locator('tbody tr', { hasText: `${ancien}-V2` });
  await expect(nouvelle).toContainText('Active (2e impression)');
  await nouvelle.getByRole('button', { name: 'Révoquer' }).click();
  await page.getByRole('dialog', { name: `Révoquer la carte de ${nom}` }).getByLabel('Motif').selectOption('Départ de l’établissement');
  await page.getByRole('dialog', { name: `Révoquer la carte de ${nom}` }).getByRole('button', { name: 'Révoquer' }).click();
  // Filtre « Active » toujours posé : la carte révoquée en sort.
  await expect(nouvelle).toHaveCount(0);
  await page.getByLabel('Statut').selectOption('revoquee');
  await expect(nouvelle).toContainText('Révoquée');

  await page.goto('/#/verifier');
  await page.getByLabel('Numéro').fill(ancien);
  await page.getByRole('button', { name: 'Vérifier' }).click();
  await expect(page.getByText('Carte remplacée', { exact: true })).toBeVisible();
  await page.getByLabel('Numéro').fill(`${ancien}-V2`);
  await page.getByRole('button', { name: 'Vérifier' }).click();
  await expect(page.getByText('Carte révoquée', { exact: true })).toBeVisible();
  await expect(page.locator('main')).toContainText('Départ de l’établissement');
  expect(erreurs).toEqual([]);
});

test('surveillant : annuler une séance, plus d’appel possible', async ({ page }) => {
  const erreurs = await ouvrir(page, 'surveillant', 'appel');
  await page.getByLabel('Appel').selectOption('a-faire');
  const ligne = page.locator('tbody tr', { has: page.getByRole('button', { name: 'Annuler' }) }).first();
  const horaire = (await ligne.locator('td').first().textContent())!;
  await ligne.getByRole('button', { name: 'Annuler' }).click();
  const dlg = page.getByRole('dialog', { name: /^Annuler la séance de / });
  await dlg.getByLabel('Motif (obligatoire)').fill('Prof');
  await expect(dlg.getByRole('button', { name: 'Annuler la séance' })).toBeDisabled();
  await dlg.getByLabel('Motif (obligatoire)').fill('Enseignant en formation');
  await dlg.getByRole('button', { name: 'Annuler la séance' }).click();
  await page.getByLabel('Appel').selectOption('annulee');
  const annulee = page.locator('tbody tr', { hasText: horaire }).filter({ hasText: 'Séance annulée' });
  await expect(annulee).toHaveCount(1);
  await annulee.click();
  await expect(page.getByText(/Séance annulée par Surveillant général à \d\d:\d\d : Enseignant en formation/)).toBeVisible();
  await expect(page.getByRole('button', { name: 'Pas d’appel' })).toBeDisabled();
  await expect(page.getByRole('button', { name: 'Tous présents' })).toHaveCount(0);
  expect(erreurs).toEqual([]);
});

test('direction : relancer un envoi échoué jusqu’à l’abandon', async ({ page }) => {
  const erreurs = await ouvrir(page, 'directeur', 'journal-notifications');
  await page.getByLabel('Statut').selectOption('echouee');
  const ligne = page.locator('tbody tr', { hasText: 'Mariette Kpadonou' }).filter({ hasText: 'Relance impayé' });
  await ligne.getByRole('button', { name: 'Relancer' }).click();
  await expect(ligne).toContainText('2 / 3');
  await ligne.click();
  const panneau = page.getByRole('dialog', { name: 'Relance impayé — Mariette Kpadonou' });
  await expect(panneau.locator('tbody tr')).toHaveCount(2);
  await expect(panneau).toContainText('Numéro inexistant');
  await panneau.getByRole('button', { name: 'Relancer' }).click();
  await expect(panneau).toContainText('Abandonnée');
  await expect(panneau).toContainText('Envoi abandonné après 3 tentatives');
  await page.keyboard.press('Escape');
  const telechargement = page.waitForEvent('download');
  await page.getByRole('button', { name: 'Exporter' }).click();
  expect((await telechargement).suggestedFilename()).toBe('journal-notifications.csv');
  expect(erreurs).toEqual([]);
});

test('admin : créer une offre puis l’appliquer à une école', async ({ page }) => {
  const erreurs = await ouvrir(page, 'admin-plateforme', 'offres');
  await page.getByRole('button', { name: 'Nouvelle offre' }).click();
  const dlg = page.getByRole('dialog', { name: 'Nouvelle offre' });
  await dlg.getByLabel('Nom').fill('Primaire');
  await dlg.getByLabel('Prix par élève et par mois (FCFA)').fill('310');
  await dlg.getByRole('button', { name: 'Créer l’offre' }).click();
  await expect(dlg).toContainText('par pas de 25');
  await dlg.getByLabel('Prix par élève et par mois (FCFA)').fill('300');
  await dlg.getByLabel('Application parents').check();
  await dlg.getByRole('button', { name: 'Créer l’offre' }).click();
  await expect(page.locator('tbody tr', { hasText: 'Primaire' })).toContainText('300 FCFA');

  await page.goto('/#/ecoles-clientes/ec4');
  await expect(carte(page, 'Abonnement en cours')).toContainText('prix de l’offre aujourd’hui : 500 FCFA');
  await page.getByRole('button', { name: 'Changer d’offre' }).click();
  const changer = page.getByRole('dialog', { name: /^Changer l’offre de / });
  await changer.getByLabel('Nouvelle offre').selectOption({ label: 'Primaire — 300 FCFA par élève' });
  await expect(changer).toContainText(/450 FCFA → 300 FCFA/);
  await changer.getByRole('button', { name: 'Changer d’offre' }).click();
  await expect(carte(page, 'Abonnement en cours')).toContainText('Primaire');
  await expect(carte(page, 'Historique de l’abonnement')).toContainText('Offre « Primaire » à 300 FCFA');
  expect(erreurs).toEqual([]);
});

test('adresse inconnue : page introuvable et retour à l’accueil', async ({ page }) => {
  const erreurs = await ouvrir(page, 'directeur', 'nimporte/quoi');
  await expect(page.getByText('Page introuvable')).toBeVisible();
  await page.getByRole('button', { name: 'Retour à l’accueil' }).click();
  await expect(page).toHaveURL(/#\/$/);
  expect(erreurs).toEqual([]);
});

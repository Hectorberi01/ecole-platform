import { expect, test } from '@playwright/test';
import { ouvrir } from './outils';

test('direction : marquer une sanction exécutée, en annuler une autre', async ({ page }) => {
  const erreurs = await ouvrir(page, 'directeur', 'vie-scolaire');
  await page.getByRole('tab', { name: /^Sanctions/ }).click();
  await page.locator('tbody tr', { hasText: 'Tenue non conforme répétée' }).click();
  const panneau = page.getByRole('dialog', { name: /^Retenue — / });
  await expect(panneau).toContainText('Prononcée');
  await expect(panneau).toContainText('Incident lié');
  await panneau.getByRole('button', { name: 'Marquer exécutée' }).click();
  await page.getByRole('dialog', { name: 'Marquer la sanction exécutée ?' }).getByRole('button', { name: 'Marquer exécutée' }).click();
  await expect(panneau).toContainText(/Exécutée le\s*10\/12\/2026/);
  await expect(panneau.getByRole('button', { name: 'Annuler' })).toHaveCount(0);
  await page.keyboard.press('Escape');

  await page.locator('tbody tr', { hasText: 'Insolence' }).click();
  await page.getByRole('dialog', { name: /^Avertissement — / }).getByRole('button', { name: 'Annuler' }).click();
  await page.getByLabel('Motif (obligatoire)').fill('Excuses présentées et acceptées');
  await page.getByRole('button', { name: 'Annuler la sanction' }).click();
  await expect(page.getByRole('dialog', { name: /^Avertissement — / })).toContainText(/Annulée le\s*10\/12\/2026 : Excuses présentées et acceptées/);
  expect(erreurs).toEqual([]);
});

test('bulletin en brouillon : saisir les appréciations ; bulletin validé : figées', async ({ page }) => {
  await ouvrir(page, 'directeur', 'notes/bulletins/c14');
  await page.locator('tbody tr').first().getByRole('link', { name: 'Aperçu' }).click();
  await page.getByRole('button', { name: 'Appréciations' }).click();
  const panneau = page.getByRole('dialog', { name: /^Appréciations — / });
  await panneau.getByLabel(/^Mathématiques — /).fill('Raisonnement solide, soigner la rédaction');
  await panneau.getByLabel(/^Appréciation générale/).fill('Trimestre sérieux, élève moteur en classe.');
  await panneau.getByRole('button', { name: 'Enregistrer' }).click();
  await expect(page.locator('.paper')).toContainText('Raisonnement solide, soigner la rédaction');
  await expect(page.locator('.paper')).toContainText('Trimestre sérieux, élève moteur en classe.');

  await page.goto('/#/notes/bulletins/c12');
  await page.locator('tbody tr').first().getByRole('link', { name: 'Aperçu' }).click();
  await expect(page.getByText('Bulletins validés : appréciations figées.')).toBeVisible();
  await expect(page.getByRole('button', { name: 'Appréciations' })).toHaveCount(0);
});

test('RH : la sortie d’un employé liste ses contrats, affectations et accès avant confirmation', async ({ page }) => {
  await ouvrir(page, 'directeur', 'personnel/p1');
  await page.getByRole('button', { name: 'Enregistrer la sortie' }).click();
  const dialogue = page.getByRole('dialog', { name: 'Sortie de Rodrigue Hounkpatin' });
  await expect(dialogue).toContainText('Les 2 contrats en cours prennent fin');
  await expect(dialogue).toContainText('Cours de soutien');
  await expect(dialogue).toContainText(/Affectations libérées, à réattribuer : .*Mathématiques/);
  await expect(dialogue).toContainText('Accès retirés : Rodrigue Hounkpatin ne peut plus se connecter');
  await dialogue.getByLabel('Date de sortie').fill('2027-01-15');
  await expect(dialogue.getByText(/aujourd’hui ou avant/)).toBeVisible();
  await expect(dialogue.getByRole('button', { name: 'Enregistrer la sortie' })).toBeDisabled();
  await dialogue.getByLabel('Date de sortie').fill('2026-12-10');
  await dialogue.getByRole('button', { name: 'Enregistrer la sortie' }).click();
  await expect(page.locator('main .page-header')).toContainText('sorti');
  await expect(page.getByText('10/12/2026 · Démission')).toBeVisible();
  await expect(page.getByRole('button', { name: 'Enregistrer la sortie' })).toHaveCount(0);
});

test('vacataire : corriger la feuille rejetée, la soumettre ; la direction la voit à valider', async ({ page }) => {
  await ouvrir(page, 'enseignant', 'heures');
  await page.getByRole('tab', { name: /Ma feuille d’heures/ }).click();
  await expect(page.getByText(/Rejetée par la direction : La séance du 18\/11 est comptée deux fois\./)).toBeVisible();
  const lignes = page.locator('.card', { hasText: 'Feuille d’heures — Novembre 2026' }).locator('tbody tr');
  await expect(lignes).toHaveCount(5);
  await lignes.filter({ hasText: '18/11/2026' }).first().getByRole('button', { name: 'Retirer' }).click();
  await expect(lignes).toHaveCount(4);
  await page.getByRole('button', { name: 'Soumettre à nouveau' }).click();
  await page.getByRole('dialog').getByRole('button', { name: 'Soumettre' }).click();
  await expect(page.locator('.card', { hasText: 'Feuille d’heures — Novembre 2026' }).locator('.badge').first()).toHaveText('Soumise');
  await expect(page.getByRole('button', { name: 'Retirer' })).toHaveCount(0);

  await page.locator('.appbar').getByLabel('Rôle').selectOption({ label: 'Directeur' });
  await page.getByRole('link', { name: 'Personnel' }).click();
  await page.getByRole('tab', { name: /Feuilles d’heures/ }).click();
  const ligne = page.locator('tbody tr', { hasText: 'Rodrigue Hounkpatin' });
  await expect(ligne).toContainText('Novembre 2026');
  await expect(ligne).toContainText('8 h');
  await expect(ligne.getByRole('button', { name: 'Valider' })).toBeVisible();
});

test('support : prendre en charge, résoudre ; l’école ferme le ticket', async ({ page }) => {
  await ouvrir(page, 'admin-plateforme', 'tickets/tk3');
  const detail = page.locator('.card', { hasText: 'T-0187 — Ajouter un second caissier' });
  await detail.getByRole('button', { name: 'Prendre en charge' }).click();
  await expect(detail.locator('.badge').first()).toHaveText('Pris en charge');
  await detail.getByRole('button', { name: 'Marquer résolu' }).click();
  await expect(detail.locator('.badge').first()).toHaveText('Résolu');

  await page.locator('.appbar').getByLabel('École').selectOption({ label: 'CS Les Lauriers Calavi' });
  await page.locator('.appbar').getByLabel('Rôle').selectOption({ label: 'Fondateur' });
  await page.getByRole('link', { name: 'Abonnement' }).click();
  await page.getByRole('tab', { name: /Mes tickets/ }).click();
  await page.locator('.conv-item', { hasText: 'Ajouter un second caissier' }).click();
  await page.getByRole('button', { name: 'Fermer le ticket' }).click();
  await expect(page.getByText(/Ticket fermé le 10\/12\/2026 : plus de réponse possible/)).toBeVisible();
  await expect(page.getByLabel('Réponse')).toHaveCount(0);
});

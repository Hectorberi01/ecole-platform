import { expect, test, type Page } from '@playwright/test';
import { ouvrir } from './outils';

async function connexionEmail(page: Page, email: string, motDePasse: string) {
  await page.goto('/#/connexion');
  await page.getByRole('tab', { name: 'E-mail' }).click();
  await page.getByLabel('E-mail').fill(email);
  await page.getByLabel('Mot de passe').fill(motDePasse);
  await page.getByRole('button', { name: 'Se connecter' }).click();
}

async function connexionTelephone(page: Page, telephone: string, code = '123456') {
  await page.goto('/#/connexion');
  await page.getByLabel('Numéro de téléphone').fill(telephone);
  await page.getByRole('button', { name: 'Recevoir le code' }).click();
  await page.getByLabel('Code reçu par SMS').fill(code);
  await page.getByRole('button', { name: 'Valider' }).click();
}

test('sans session, l’app ouvre la page de connexion', async ({ page }) => {
  await page.goto('/#/caisse');
  await expect(page).toHaveURL(/#\/connexion$/);
  await expect(page.getByRole('button', { name: 'Recevoir le code' })).toBeVisible();
});

test('connexion par e-mail : un seul rôle, entrée directe', async ({ page }) => {
  await connexionEmail(page, 'directeur@leslauriers.bj', 'demo');
  await expect(page.locator('main h1')).toHaveText('Tableau de bord');
  await expect(page.locator('.brand .small')).toHaveText('Directeur');
});

test('connexion par e-mail : erreur unique « Identifiants incorrects »', async ({ page }) => {
  await connexionEmail(page, 'directeur@leslauriers.bj', 'faux');
  await expect(page.getByText('Identifiants incorrects')).toBeVisible();
});

test('connexion par téléphone : numéro inconnu', async ({ page }) => {
  await page.goto('/#/connexion');
  await page.getByLabel('Numéro de téléphone').fill('+229 01 99 99 99 99');
  await page.getByRole('button', { name: 'Recevoir le code' }).click();
  await expect(page.getByText(/Aucun compte pour ce numéro/)).toBeVisible();
});

test('connexion par téléphone : plusieurs rôles, choix puis déconnexion', async ({ page }) => {
  await connexionTelephone(page, '+229 01 90 00 00 00');
  await page.locator('.school-card', { hasText: 'CS Les Lauriers Calavi' }).getByRole('button', { name: 'Caissier' }).click();
  await expect(page.locator('main h1')).toHaveText('Accueil');
  await page.getByLabel('Menu du compte').click();
  await page.getByRole('menuitem', { name: 'Se déconnecter' }).click();
  await expect(page).toHaveURL(/#\/connexion$/);
  await page.reload();
  await expect(page.getByRole('button', { name: 'Recevoir le code' })).toBeVisible();
});

test('trois codes faux bloquent le compte', async ({ page }) => {
  await page.goto('/#/connexion');
  await page.getByLabel('Numéro de téléphone').fill('+229 01 97 00 10 08');
  await page.getByRole('button', { name: 'Recevoir le code' }).click();
  for (let i = 0; i < 3; i++) {
    await page.getByLabel('Code reçu par SMS').fill('000000');
    await page.getByRole('button', { name: 'Valider' }).click();
  }
  await expect(page.getByText('Compte bloqué')).toBeVisible();
});

test('école suspendue : accès refusé après connexion', async ({ page }) => {
  await connexionEmail(page, 'direction@petitsgenies.bj', 'demo');
  await expect(page.getByText('L’accès de votre école est suspendu. Contactez votre fondateur.')).toBeVisible();
});

test('la plateforme crée un directeur avec mot de passe provisoire, qui le change à sa première connexion', async ({ page }) => {
  await ouvrir(page, 'admin-plateforme', 'comptes/nouveau');
  await page.getByLabel('Téléphone').fill('+229 01 96 55 44 33');
  await page.getByLabel('E-mail (facultatif)').fill('directeur@saintmichel.bj');
  await page.getByLabel('Nom complet').fill('Sandrine Lokossou');
  await page.getByText('Mot de passe provisoire', { exact: true }).click();
  await page.locator('main').getByLabel('École').selectOption({ label: 'Collège Saint-Michel — Cotonou' });
  await page.locator('.role-grid label', { hasText: 'Directeur' }).click();
  await page.getByRole('button', { name: 'Créer le compte' }).click();
  const motDePasse = (await page.locator('.secret-value code').textContent())!;
  expect(motDePasse).toMatch(/^[A-Z]{2}-\d{4}$/);
  await page.getByRole('button', { name: 'Terminer' }).click();
  await expect(page.locator('tbody tr', { hasText: 'Sandrine Lokossou' })).toContainText('Directeur');

  // Première connexion du nouveau directeur (même onglet : les comptes de démo vivent en mémoire).
  await page.getByLabel('Menu du compte').click();
  await page.getByRole('menuitem', { name: 'Se déconnecter' }).click();
  await page.getByRole('tab', { name: 'E-mail' }).click();
  await page.getByLabel('E-mail').fill('directeur@saintmichel.bj');
  await page.getByLabel('Mot de passe').fill(motDePasse);
  await page.getByRole('button', { name: 'Se connecter' }).click();
  await page.getByLabel('Nouveau mot de passe').fill('Calavi2027!');
  await page.getByLabel('Confirmer').fill('Calavi2027!');
  await page.getByRole('button', { name: 'Enregistrer et continuer' }).click();
  await expect(page.locator('main h1')).toHaveText('Tableau de bord');
  await expect(page.getByLabel('École')).toHaveValue('ec4');
});

test('le directeur crée un compte parent rattaché à un enfant', async ({ page }) => {
  await ouvrir(page, 'directeur', 'parametres/utilisateurs/nouveau');
  await expect(page.locator('.role-grid label', { hasText: 'Fondateur' })).toHaveCount(0);
  await page.getByLabel('Téléphone').fill('+229 01 61 22 33 44');
  await page.getByLabel('Nom complet').fill('Mariette Gbaguidi');
  await page.locator('.role-grid label', { hasText: 'Parent' }).click();
  await expect(page.getByText('Un parent doit être rattaché à au moins un enfant.')).toBeVisible();
  await page.getByPlaceholder('Nom ou matricule de l’élève').fill('Tossou');
  await page.locator('.suggestions button').first().click();
  await page.getByRole('button', { name: 'Créer le compte' }).click();
  await expect(page.getByText(/Invitation envoyée par SMS/)).toBeVisible();
  await page.getByRole('button', { name: 'Terminer' }).click();
  await expect(page.locator('tbody tr', { hasText: 'Mariette Gbaguidi' })).toContainText('Parent');
});

test('un numéro déjà connu ajoute le rôle au compte existant', async ({ page }) => {
  await ouvrir(page, 'fondateur', 'parametres/utilisateurs/nouveau');
  await page.getByLabel('Téléphone').fill('+229 01 97 12 34 56');
  await expect(page.getByText(/Ce numéro a déjà un compte : Fiacre Tossou/)).toBeVisible();
  await page.locator('.role-grid label', { hasText: 'Surveillant' }).click();
  await page.getByRole('button', { name: 'Ajouter les rôles' }).click();
  await expect(page.getByRole('heading', { name: 'Rôles ajoutés' })).toBeVisible();
});

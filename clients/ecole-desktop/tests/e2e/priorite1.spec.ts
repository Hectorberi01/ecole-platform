import { expect, test, type Page } from '@playwright/test';
import { ouvrir } from './outils';

const carte = (page: Page, texte: string | RegExp) => page.locator('.card', { hasText: texte });

test('parent : consentir au transfert demandé par l’école, avec le code SMS', async ({ page }) => {
  const erreurs = await ouvrir(page, 'parent');
  await page.getByRole('link', { name: 'Transfert' }).click();
  const grace = carte(page, 'Grâce → Complexe La Grâce');
  await expect(grace).toContainText('Consentement du parent attendu');
  await grace.getByRole('button', { name: 'Examiner et consentir' }).click();
  const dialogue = page.getByRole('dialog', { name: 'Consentir au transfert de Grâce' });
  await expect(dialogue).toContainText('Bulletins publiés');
  await expect(dialogue).toContainText('Impayés');
  await dialogue.getByLabel(/Code reçu par SMS/).fill('000000');
  await dialogue.getByRole('button', { name: 'Je consens' }).click();
  await expect(dialogue.getByText('Code incorrect. Vérifiez le SMS reçu.')).toBeVisible();
  await dialogue.getByLabel(/Code reçu par SMS/).fill('123456');
  await dialogue.getByRole('button', { name: 'Je consens' }).click();
  await expect(grace.locator('.badge').first()).toHaveText('Consenti');
  await expect(grace.getByRole('button', { name: 'Annuler le transfert' })).toBeVisible();

  // Côté secrétariat, le transfert n'attend plus le parent.
  await page.locator('.appbar').getByLabel('Rôle').selectOption({ label: 'Secrétaire' });
  await page.getByRole('link', { name: 'Transferts' }).click();
  await page.locator('tbody tr', { hasText: 'Complexe La Grâce' }).click();
  await expect(page.getByText('En attente de l’acceptation par Complexe La Grâce.')).toBeVisible();
  expect(erreurs).toEqual([]);
});

test('parent : demander un transfert puis l’annuler', async ({ page }) => {
  await ouvrir(page, 'parent', 'transfert');
  await page.getByRole('button', { name: 'Demander un transfert' }).click();
  // Grâce a déjà un transfert en cours : seul Ulrich est proposé.
  await expect(page.getByLabel('Enfant').locator('option')).toHaveText([/^Ulrich/]);
  await page.getByPlaceholder('Nom de l’école').fill('Saint');
  await page.getByRole('button', { name: 'Collège Saint-Michel' }).click();
  await expect(page.getByText(/En envoyant la demande, vous donnez votre consentement/)).toBeVisible();
  await page.getByRole('button', { name: 'Envoyer la demande' }).click();
  const ulrich = carte(page, 'Ulrich → Collège Saint-Michel');
  await expect(ulrich).toContainText('demandé par vous');
  await expect(ulrich.locator('.badge').first()).toHaveText('Consenti');
  await ulrich.getByRole('button', { name: 'Annuler le transfert' }).click();
  await page.getByLabel('Motif (obligatoire)').fill('Nous restons à Calavi');
  await page.getByRole('dialog').getByRole('button', { name: 'Annuler le transfert' }).click();
  await expect(ulrich).toContainText('Annulé par le parent : Nous restons à Calavi');
});

test('parent : refuser le transfert proposé par l’école', async ({ page }) => {
  await ouvrir(page, 'parent', 'transfert');
  const grace = carte(page, 'Grâce → Complexe La Grâce');
  await grace.getByRole('button', { name: 'Je refuse' }).click();
  await page.getByRole('dialog').getByRole('button', { name: 'Refuser le transfert' }).click();
  await expect(grace.locator('.badge').first()).toHaveText('Annulé');
  await expect(grace).toContainText('Refusé par le parent');
});

test('secrétariat : le motif de report refuse les chiffres', async ({ page }) => {
  await ouvrir(page, 'secretaire', 'transferts');
  await page.locator('tbody tr', { hasText: 'CS Les Lauriers Cotonou' }).click();
  await page.getByRole('button', { name: 'Différer la libération' }).click();
  await page.getByLabel('Motif (obligatoire)').fill('Reste 45 000 FCFA à payer');
  await expect(page.getByText('Le motif ne doit contenir aucun chiffre ni montant.')).toBeVisible();
  await expect(page.getByRole('dialog').getByRole('button', { name: 'Différer' })).toBeDisabled();
  await page.getByLabel('Motif (obligatoire)').fill('Frais du trimestre non soldés.');
  await page.getByRole('dialog').getByRole('button', { name: 'Différer' }).click();
  await expect(page.getByText('Libération différée (motif visible par le parent) : Frais du trimestre non soldés.')).toBeVisible();
});

test('secrétariat : refuser une demande de document ; le parent voit le motif', async ({ page }) => {
  await ouvrir(page, 'parent', 'documents');
  await page.getByRole('button', { name: 'Demander un document' }).click();
  await page.getByRole('dialog').getByRole('button', { name: /Envoyer|Demander/ }).last().click();

  await page.locator('.appbar').getByLabel('Rôle').selectOption({ label: 'Secrétaire' });
  await page.getByRole('link', { name: 'Documents' }).click();
  await page.locator('tbody tr', { hasText: 'Parent' }).filter({ hasText: 'À délivrer' }).first().click();
  await page.getByRole('button', { name: 'Refuser' }).click();
  await page.getByLabel('Motif (obligatoire)').fill('Frais d’inscription non réglés');
  await page.getByRole('dialog').getByRole('button', { name: 'Refuser la demande' }).click();
  await expect(page.locator('tbody tr', { hasText: 'Frais d’inscription non réglés' })).toContainText('Refusé');

  await page.locator('.appbar').getByLabel('Rôle').selectOption({ label: 'Parent' });
  await page.getByRole('link', { name: 'Documents' }).click();
  await expect(page.locator('tbody tr', { hasText: 'Frais d’inscription non réglés' })).toContainText('Refusée');
});

test('admin : renouveler puis résilier une école', async ({ page }) => {
  await ouvrir(page, 'admin-plateforme', 'ecoles-clientes/ec4');
  await page.getByRole('button', { name: 'Renouveler' }).click();
  await expect(page.getByText(/Nouvelle fin : 30\/06\/2028/)).toBeVisible();
  await page.getByRole('dialog').getByRole('button', { name: 'Renouveler' }).click();
  await expect(page.locator('.card', { hasText: 'Abonnement en cours' })).toContainText('30/06/2028');
  await expect(carte(page, 'Historique de l’abonnement')).toContainText('renouvelé jusqu’au 30/06/2028');

  await page.getByRole('button', { name: 'Résilier' }).click();
  const dialogue = page.getByRole('dialog', { name: 'Résiliation définitive de Collège Saint-Michel' });
  await expect(dialogue).toContainText('Irréversible');
  await dialogue.getByLabel('Motif (obligatoire)').fill('Fin de contrat demandée par le collège');
  await dialogue.getByRole('button', { name: 'Résilier définitivement' }).click();
  await expect(page.getByText(/Résiliée le 10\/12\/2026 : Fin de contrat demandée par le collège/)).toBeVisible();
  await expect(page.getByRole('button', { name: 'Renouveler' })).toHaveCount(0);
  await expect(page.getByRole('button', { name: 'Activer l’abonnement' })).toHaveCount(0);
});

test('admin : préparer, modifier, émettre une facture, puis paiement partiel et avoir', async ({ page }) => {
  await ouvrir(page, 'admin-plateforme', 'factures-saas');
  await page.getByRole('button', { name: 'Préparer les factures de janvier' }).click();
  await page.locator('tbody tr', { hasText: 'CS Les Lauriers Calavi' }).filter({ hasText: 'Janvier 2027' }).click();
  await expect(page.locator('main h1')).toHaveText('Brouillon — CS Les Lauriers Calavi');
  await page.getByRole('button', { name: 'Ajouter une ligne' }).click();
  await page.getByLabel('Désignation ligne 2').fill('Pack SMS 1 000');
  await page.locator('tbody tr').nth(1).locator('input[type=number]').nth(1).fill('15000');
  await page.getByRole('button', { name: 'Enregistrer les lignes' }).click();
  await page.getByRole('button', { name: 'Émettre', exact: true }).click();
  await page.getByRole('dialog').getByRole('button', { name: 'Émettre' }).click();
  await expect(page.locator('main h1')).toHaveText(/^Facture FAC-SAAS-2027-01-\d{3}$/);
  await expect(page.locator('.paper')).toContainText('Pack SMS 1 000');
  await expect(page.getByRole('button', { name: 'Ajouter une ligne' })).toHaveCount(0);

  await page.getByRole('button', { name: 'Enregistrer un paiement' }).click();
  const paiement = page.getByRole('dialog', { name: 'Enregistrer un paiement' });
  await paiement.getByLabel('Montant (FCFA)').fill('100000');
  await paiement.getByLabel('Référence').fill('VIR-0127-001');
  await paiement.getByRole('button', { name: 'Enregistrer' }).click();
  await expect(carte(page, 'Situation').locator('.badge')).toHaveText('Partiellement payée');

  await page.getByRole('button', { name: 'Émettre un avoir' }).click();
  const avoir = page.getByRole('dialog', { name: 'Émettre un avoir' });
  await avoir.getByLabel('Montant (FCFA)').fill('99999999');
  await expect(avoir.getByText(/Entre 1 et/)).toBeVisible();
  await avoir.getByLabel('Montant (FCFA)').fill('5000');
  await avoir.getByLabel('Motif (obligatoire)').fill('Remise de bienvenue sur les SMS');
  await avoir.getByRole('button', { name: 'Émettre l’avoir' }).click();
  await expect(page.locator('.card').filter({ has: page.getByRole('heading', { name: 'Avoirs', exact: true }) })).toContainText(/AV-SAAS-2026-\d{3}/);
  await expect(page.locator('.paper')).toContainText('Reste dû');
});

test('école : voir une facture SaaS depuis Abonnement', async ({ page }) => {
  await ouvrir(page, 'fondateur', 'abonnement');
  await page.locator('tbody tr', { hasText: 'FAC-SAAS-2026-12-001' }).getByRole('button', { name: 'Voir' }).click();
  const dialogue = page.getByRole('dialog', { name: 'Facture FAC-SAAS-2026-12-001' });
  await expect(dialogue.locator('.paper')).toContainText('HBA Tech et Trade');
  await expect(dialogue.locator('.paper')).toContainText('Paiements reçus');
  await expect(dialogue.getByRole('button', { name: 'Imprimer' })).toBeVisible();
});

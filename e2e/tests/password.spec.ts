import { expect, test } from '@playwright/test';
import { unique } from './helpers';

test.describe('password reset', () => {
  test('login page links to the forgot-password page', async ({ page }) => {
    await page.goto('/login');
    await page.getByTestId('login-forgot').click();

    await expect(page).toHaveURL(/\/forgot-password$/);
  });

  test('shows the same confirmation for an unknown email', async ({ page }) => {
    await page.goto('/forgot-password');
    await page.getByTestId('forgot-email').fill(`${unique('nobody')}@example.com`);
    await page.getByTestId('forgot-submit').click();

    await expect(page.getByTestId('forgot-message')).toContainText('If an account exists for that email');
  });

  test('rejects a made-up reset link', async ({ page }) => {
    await page.goto('/reset-password?token=not-a-real-token');
    await page.getByTestId('reset-password').fill('Brand!New2026');
    await page.getByTestId('reset-confirm').fill('Brand!New2026');
    await page.getByTestId('reset-submit').click();

    await expect(page.getByTestId('reset-error')).toContainText('invalid or has expired');
  });

  test('checks that the two passwords match before sending', async ({ page }) => {
    await page.goto('/reset-password?token=anything');
    await page.getByTestId('reset-password').fill('Brand!New2026');
    await page.getByTestId('reset-confirm').fill('Different!2026');
    await page.getByTestId('reset-submit').click();

    await expect(page.getByTestId('reset-error')).toHaveText('The two passwords do not match.');
  });

  test('explains a reset page opened without a token', async ({ page }) => {
    await page.goto('/reset-password');

    await expect(page.getByTestId('reset-missing')).toBeVisible();
  });
});

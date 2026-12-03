import { expect, test } from '@playwright/test';
import { demo, signIn } from './helpers';

test.describe('authentication', () => {
  test('signs in and lands on the courses page', async ({ page }) => {
    await signIn(page, demo.teacher.email, demo.teacher.password);

    await expect(page).toHaveURL(/\/courses$/);
    await expect(page.getByTestId('current-user')).toContainText('Teacher');
  });

  test('shows an error for a wrong password', async ({ page }) => {
    await page.goto('/login');
    await page.getByTestId('login-email').fill(demo.admin.email);
    await page.getByTestId('login-password').fill('not-the-password');
    await page.getByTestId('login-submit').click();

    await expect(page.getByTestId('login-error')).toHaveText('Invalid email or password.');
    await expect(page).toHaveURL(/\/login/);
  });

  test('redirects anonymous visitors to login and returns them afterwards', async ({ page }) => {
    await page.goto('/courses');
    await expect(page).toHaveURL(/\/login\?returnUrl=%2Fcourses/);

    await page.getByTestId('login-email').fill(demo.student.email);
    await page.getByTestId('login-password').fill(demo.student.password);
    await page.getByTestId('login-submit').click();

    await expect(page).toHaveURL(/\/courses$/);
  });

  test('signing out ends the session', async ({ page }) => {
    await signIn(page, demo.admin.email, demo.admin.password);
    await page.getByTestId('logout').click();

    await expect(page).toHaveURL(/\/login/);
    await page.goto('/courses');
    await expect(page).toHaveURL(/\/login/);
  });
});

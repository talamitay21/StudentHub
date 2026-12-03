import { expect, test } from '@playwright/test';
import { demo, signIn, unique } from './helpers';

test.describe('course, student and user management', () => {
  test('admin creates, edits and deletes a course', async ({ page }) => {
    const code = unique('C').slice(0, 20).toUpperCase();
    await signIn(page, demo.admin.email, demo.admin.password);

    await page.getByTestId('course-code').fill(code);
    await page.getByTestId('course-title').fill('Playwright course');
    await page.getByTestId('course-capacity').fill('12');
    await page.getByTestId('course-save').click();

    const row = page.locator(`tr[data-course-code="${code}"]`);
    await expect(row).toBeVisible();

    await row.getByTestId('course-edit').click();
    await page.getByTestId('course-title').fill('Playwright course renamed');
    await page.getByTestId('course-save').click();
    await expect(row).toContainText('Playwright course renamed');

    await row.getByTestId('course-delete').click();
    await expect(page.locator(`tr[data-course-code="${code}"]`)).toHaveCount(0);
  });

  test('a duplicate course code shows an error', async ({ page }) => {
    const code = unique('D').slice(0, 20).toUpperCase();
    await signIn(page, demo.admin.email, demo.admin.password);

    await page.getByTestId('course-code').fill(code);
    await page.getByTestId('course-title').fill('Duplicate test');
    await page.getByTestId('course-capacity').fill('5');
    await page.getByTestId('course-save').click();
    await expect(page.locator(`tr[data-course-code="${code}"]`)).toBeVisible();

    await page.getByTestId('course-code').fill(code);
    await page.getByTestId('course-title').fill('Duplicate test');
    await page.getByTestId('course-capacity').fill('5');
    await page.getByTestId('course-save').click();

    await expect(page.getByTestId('course-error')).toHaveText('That course code is already in use.');
  });

  test('admin adds a student and finds them in the list', async ({ page }) => {
    const name = unique('Student ');
    await signIn(page, demo.admin.email, demo.admin.password);
    await page.getByTestId('nav-students').click();

    await page.getByTestId('student-name').fill(name);
    await page.getByTestId('student-email').fill(`${name.replace(/\s/g, '').toLowerCase()}@example.com`);
    await page.getByTestId('student-save').click();

    await page.getByTestId('student-search').fill(name);
    await expect(page.getByTestId('students-table')).toContainText(name);
  });

  test('admin creates a user and sees them in the users table', async ({ page }) => {
    const name = unique('Created ');
    const email = `${unique('u')}@example.com`;
    await signIn(page, demo.admin.email, demo.admin.password);
    await page.getByTestId('nav-users').click();

    await page.getByTestId('user-name').fill(name);
    await page.getByTestId('user-email').fill(email);
    await page.getByTestId('user-password').fill('Passw0rd!');
    await page.getByTestId('user-role').selectOption('Teacher');
    await page.getByTestId('user-create').click();

    await page.getByTestId('users-search').fill(name);
    await expect(page.getByTestId('users-table')).toContainText(email);
  });
});

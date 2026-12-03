import { expect, test } from '@playwright/test';
import { demo, signIn } from './helpers';

test.describe('role-based access in the UI', () => {
  test('students see only courses; teachers also see students; admins see users', async ({ page }) => {
    await signIn(page, demo.student.email, demo.student.password);
    await expect(page.getByTestId('nav-students')).toHaveCount(0);
    await expect(page.getByTestId('nav-users')).toHaveCount(0);

    await signIn(page, demo.teacher.email, demo.teacher.password);
    await expect(page.getByTestId('nav-students')).toBeVisible();
    await expect(page.getByTestId('nav-users')).toHaveCount(0);

    await signIn(page, demo.admin.email, demo.admin.password);
    await expect(page.getByTestId('nav-students')).toBeVisible();
    await expect(page.getByTestId('nav-users')).toBeVisible();
  });

  test('a student opening the users page is redirected to courses', async ({ page }) => {
    await signIn(page, demo.student.email, demo.student.password);
    await page.goto('/users');

    await expect(page).toHaveURL(/\/courses$/);
  });

  test('a teacher opening the users page is redirected to courses', async ({ page }) => {
    await signIn(page, demo.teacher.email, demo.teacher.password);
    await page.goto('/users');

    await expect(page).toHaveURL(/\/courses$/);
  });

  test('a student does not see course management controls', async ({ page }) => {
    await signIn(page, demo.student.email, demo.student.password);

    await expect(page.getByTestId('course-code')).toHaveCount(0);
    await expect(page.getByTestId('course-delete').first()).toHaveCount(0);
  });
});

import { expect, test } from '@playwright/test';
import { demo, signIn, unique } from './helpers';

test.describe('hardened behaviour', () => {
  test('a teacher sees edit and delete only for courses they teach', async ({ page }) => {
    const ownCode = unique('O').slice(0, 20).toUpperCase();
    const otherCode = unique('X').slice(0, 20).toUpperCase();
    await signIn(page, demo.admin.email, demo.admin.password);

    for (const [code, teacher] of [[ownCode, 'Demo Teacher'], [otherCode, '']] as const) {
      await page.getByTestId('course-code').fill(code);
      await page.getByTestId('course-title').fill(`Course ${code}`);
      await page.getByTestId('course-capacity').fill('10');
      if (teacher) {
        await page.getByTestId('course-teacher').selectOption({ label: teacher });
      }
      await page.getByTestId('course-save').click();
      await expect(page.locator(`tr[data-course-code="${code}"]`)).toBeVisible();
    }

    await signIn(page, demo.teacher.email, demo.teacher.password);
    await expect(page.locator(`tr[data-course-code="${ownCode}"]`).getByTestId('course-edit')).toBeVisible();
    await expect(page.locator(`tr[data-course-code="${otherCode}"]`).getByTestId('course-edit')).toHaveCount(0);
    await expect(page.locator(`tr[data-course-code="${otherCode}"]`).getByTestId('course-delete')).toHaveCount(0);
  });

  test('a student sees their enrollments and can leave a course', async ({ page }) => {
    const code = unique('L').slice(0, 20).toUpperCase();
    await signIn(page, demo.admin.email, demo.admin.password);
    await page.getByTestId('course-code').fill(code);
    await page.getByTestId('course-title').fill(`Course ${code}`);
    await page.getByTestId('course-capacity').fill('10');
    await page.getByTestId('course-save').click();
    await expect(page.locator(`tr[data-course-code="${code}"]`)).toBeVisible();

    await signIn(page, demo.student.email, demo.student.password);
    await page.locator(`tr[data-course-code="${code}"]`).getByTestId('enroll-self').click();
    await expect(page.locator(`[data-my-course="${code}"]`)).toBeVisible();

    await page.locator(`[data-my-course="${code}"]`).getByTestId('leave-course').click();
    await expect(page.locator(`[data-my-course="${code}"]`)).toHaveCount(0);
  });

  test('admin edits a student and changes another user role', async ({ page }) => {
    const name = unique('Edit ');
    const email = `${unique('e')}@example.com`;
    await signIn(page, demo.admin.email, demo.admin.password);
    await page.getByTestId('nav-students').click();
    await page.getByTestId('student-name').fill(name);
    await page.getByTestId('student-email').fill(email);
    await page.getByTestId('student-save').click();

    const row = page.locator(`tr[data-student-name="${name}"]`);
    await expect(row).toBeVisible();
    await row.getByTestId('student-edit').click();
    await page.getByTestId('student-name').fill(`${name} renamed`);
    await page.getByTestId('student-save').click();
    await expect(page.locator(`tr[data-student-name="${name} renamed"]`)).toBeVisible();

    await page.getByTestId('nav-users').click();
    const roleEmail = `${unique('r')}@example.com`;
    await page.getByTestId('user-name').fill('Role Target');
    await page.getByTestId('user-email').fill(roleEmail);
    await page.getByTestId('user-password').fill('Passw0rd!');
    await page.getByTestId('user-create').click();
    const userRow = page.locator(`tr[data-user-email="${roleEmail}"]`);
    await expect(userRow).toBeVisible();
    await userRow.getByTestId('user-role-change').selectOption('Teacher');
    await expect(userRow.getByTestId('user-role-change')).toHaveValue('Teacher');
  });

  test('admin cannot change their own role in the UI', async ({ page }) => {
    await signIn(page, demo.admin.email, demo.admin.password);
    await page.getByTestId('nav-users').click();

    const ownRow = page.locator(`tr[data-user-email="${demo.admin.email}"]`);
    await expect(ownRow.getByTestId('user-role-change')).toBeDisabled();
  });
});

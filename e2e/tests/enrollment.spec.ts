import { expect, test } from '@playwright/test';
import { demo, signIn, unique } from './helpers';

async function createCourse(page: import('@playwright/test').Page, code: string, capacity: number): Promise<void> {
  await page.getByTestId('course-code').fill(code);
  await page.getByTestId('course-title').fill(`Course ${code}`);
  await page.getByTestId('course-capacity').fill(String(capacity));
  await page.getByTestId('course-save').click();
  await expect(page.locator(`tr[data-course-code="${code}"]`)).toBeVisible();
}

test.describe('enrollment workflow', () => {
  test('student enrolls in a course and the count goes up', async ({ page }) => {
    const code = unique('S').slice(0, 20).toUpperCase();
    await signIn(page, demo.admin.email, demo.admin.password);
    await createCourse(page, code, 20);

    await signIn(page, demo.student.email, demo.student.password);
    const row = page.locator(`tr[data-course-code="${code}"]`);
    await expect(row.locator('td').nth(2)).toHaveText('0');
    await row.getByTestId('enroll-self').click();

    await expect(row.locator('td').nth(2)).toHaveText('1');
  });

  test('a full course rejects a second enrollment with a message', async ({ page }) => {
    const code = unique('F').slice(0, 20).toUpperCase();
    await signIn(page, demo.admin.email, demo.admin.password);
    await createCourse(page, code, 1);

    await signIn(page, demo.student.email, demo.student.password);
    const row = page.locator(`tr[data-course-code="${code}"]`);
    await row.getByTestId('enroll-self').click();
    await expect(row.locator('td').nth(2)).toHaveText('1');
    await row.getByTestId('enroll-self').click();

    await expect(page.getByTestId('courses-error')).toContainText(`${code} is full or already joined`);
  });

  test('admin enrolls a picked student and removes them from the roster', async ({ page }) => {
    const code = unique('R').slice(0, 20).toUpperCase();
    await signIn(page, demo.admin.email, demo.admin.password);
    await createCourse(page, code, 20);

    const row = page.locator(`tr[data-course-code="${code}"]`);
    await page.getByTestId('student-picker').selectOption({ label: `Demo Student (${demo.student.email})` });
    await row.getByTestId('enroll-picked').click();
    await expect(row.locator('td').nth(2)).toHaveText('1');

    await row.getByTestId('course-roster').click();
    await expect(page.getByTestId('roster')).toContainText('Demo Student');

    await page.getByTestId('unenroll').click();
    await expect(page.getByTestId('roster')).toContainText('No students enrolled.');
  });

  test('teacher can open a roster of their own course but cannot remove students', async ({ page }) => {
    const code = unique('T').slice(0, 20).toUpperCase();
    await signIn(page, demo.admin.email, demo.admin.password);
    await page.getByTestId('course-code').fill(code);
    await page.getByTestId('course-title').fill(`Course ${code}`);
    await page.getByTestId('course-capacity').fill('20');
    await page.getByTestId('course-teacher').selectOption({ label: 'Demo Teacher' });
    await page.getByTestId('course-save').click();
    await expect(page.locator(`tr[data-course-code="${code}"]`)).toBeVisible();

    await signIn(page, demo.teacher.email, demo.teacher.password);
    await page.locator(`tr[data-course-code="${code}"]`).getByTestId('course-roster').click();

    await expect(page.getByTestId('roster')).toBeVisible();
    await expect(page.getByTestId('unenroll')).toHaveCount(0);
  });
});

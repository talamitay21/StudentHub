import { Page, expect, test } from '@playwright/test';
import { demo } from '../tests/helpers';

// A short tour of the app with a caption for each step. Each caption appears after the screen it describes.
// Run with: npx playwright test -c playwright.demo.config.ts

const PAUSE_MS = 2200;

async function caption(page: Page, text: string): Promise<void> {
  await page.evaluate((message) => {
    let bar = document.getElementById('demo-caption');
    if (!bar) {
      bar = document.createElement('div');
      bar.id = 'demo-caption';
      Object.assign(bar.style, {
        position: 'fixed', left: '0', right: '0', bottom: '0', zIndex: '99999',
        padding: '16px 28px', background: 'rgba(20, 24, 40, 0.9)', color: '#fff',
        font: '600 22px system-ui, sans-serif', textAlign: 'center'
      });
      document.body.appendChild(bar);
    }
    bar.textContent = message;
  }, text);
  await page.waitForTimeout(PAUSE_MS);
}

/** Clears the field, then types like a person would so the viewer sees the input */
async function typeInto(page: Page, testId: string, text: string): Promise<void> {
  const field = page.getByTestId(testId);
  await field.fill('');
  await field.pressSequentially(text, { delay: 45 });
}

async function signInVisibly(page: Page, email: string, password: string): Promise<void> {
  await page.goto('/login');
  await typeInto(page, 'login-email', email);
  await typeInto(page, 'login-password', password);
  await page.getByTestId('login-submit').click();
  await expect(page.getByTestId('current-user')).toBeVisible();
}

test('StudentHub walkthrough', async ({ page }) => {
  test.setTimeout(240_000);
  const code = `DEMO${Date.now().toString(36).slice(-6).toUpperCase()}`;

  await page.goto('/login');
  await caption(page, 'StudentHub: role-based student management, Angular on .NET 10 with SQL Server');

  await signInVisibly(page, demo.admin.email, demo.admin.password);
  await caption(page, 'Admins sign in and can manage courses, students and users');
  await typeInto(page, 'course-code', code);
  await typeInto(page, 'course-title', 'Demo course for the walkthrough');
  await typeInto(page, 'course-capacity', '10');
  await page.getByTestId('course-teacher').selectOption({ label: demo.teacher.name });
  await page.getByTestId('course-save').click();
  await expect(page.locator(`tr[data-course-code="${code}"]`)).toBeVisible();
  await caption(page, 'Admins create a course and assign its teacher');

  await page.getByTestId('nav-users').click();
  await expect(page.getByTestId('users-table')).toBeVisible();
  await caption(page, 'Users are paged and searched on the server; admins change roles, but never their own');
  await page.getByTestId('logout').click();

  await signInVisibly(page, demo.teacher.email, demo.teacher.password);
  await expect(page.locator(`tr[data-course-code="${code}"]`).getByTestId('course-edit')).toBeVisible();
  await caption(page, 'Teachers see edit controls only for the courses they teach');
  await page.getByTestId('logout').click();

  await signInVisibly(page, demo.student.email, demo.student.password);
  await caption(page, 'Students browse courses and enroll themselves');
  await page.locator(`tr[data-course-code="${code}"]`).getByTestId('enroll-self').click();
  await expect(page.locator(`[data-my-course="${code}"]`)).toBeVisible();
  await caption(page, 'Enrolled courses appear under My enrollments');
  await page.locator(`[data-my-course="${code}"]`).getByTestId('leave-course').click();
  await expect(page.locator(`[data-my-course="${code}"]`)).toHaveCount(0);
  await caption(page, 'Students can leave a course again');
  await page.getByTestId('logout').click();

  await page.goto('/forgot-password');
  await caption(page, 'Password reset: the reply is the same whether or not the email has an account');
  await typeInto(page, 'forgot-email', `nobody-${Date.now().toString(36)}@example.com`);
  await page.getByTestId('forgot-submit').click();
  await expect(page.getByTestId('forgot-message')).toBeVisible();
  await caption(page, 'Reset links expire after 30 minutes and work once');

  await page.goto('http://localhost:5182/swagger/index.html');
  await caption(page, 'The API is documented in Swagger, with JWT bearer authentication');
});

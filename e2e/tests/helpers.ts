import { APIRequestContext, Page, expect } from '@playwright/test';

export const demo = {
  admin: { email: 'admin@studenthub.local', password: 'Admin!Demo2026', name: 'Demo Admin' },
  teacher: { email: 'teacher@studenthub.local', password: 'Teacher!Demo2026', name: 'Demo Teacher' },
  student: { email: 'student@studenthub.local', password: 'Student!Demo2026', name: 'Demo Student' }
};

/** Unique suffix so repeated runs never collide on unique columns */
export function unique(prefix: string): string {
  return `${prefix}${Date.now().toString(36)}${Math.random().toString(36).slice(2, 6)}`;
}

export async function signIn(page: Page, email: string, password: string): Promise<void> {
  await page.goto('/login');
  await page.getByTestId('login-email').fill(email);
  await page.getByTestId('login-password').fill(password);
  await page.getByTestId('login-submit').click();
  await expect(page.getByTestId('current-user')).toBeVisible();
}

/** Token for API-level checks */
export async function apiLogin(request: APIRequestContext, email: string, password: string): Promise<string> {
  const response = await request.post('http://localhost:5182/auth/login', { data: { email, password } });
  expect(response.status()).toBe(200);
  const body = (await response.json()) as { accessToken: string };
  return body.accessToken;
}

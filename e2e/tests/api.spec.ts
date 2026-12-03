import { expect, test } from '@playwright/test';
import { apiLogin, demo } from './helpers';

const API = 'http://localhost:5182';

test.describe('API authorization', () => {
  test('rejects requests without a token', async ({ request }) => {
    const response = await request.get(`${API}/user/get-all`);
    expect(response.status()).toBe(401);
  });

  test('rejects a wrong password', async ({ request }) => {
    const response = await request.post(`${API}/auth/login`, { data: { email: demo.admin.email, password: 'bad' } });
    expect(response.status()).toBe(401);
  });

  test('student is forbidden from user management', async ({ request }) => {
    const token = await apiLogin(request, demo.student.email, demo.student.password);
    const response = await request.get(`${API}/user/get-all`, { headers: { Authorization: `Bearer ${token}` } });
    expect(response.status()).toBe(403);
  });

  test('admin can list users', async ({ request }) => {
    const token = await apiLogin(request, demo.admin.email, demo.admin.password);
    const response = await request.get(`${API}/user/get-all`, { headers: { Authorization: `Bearer ${token}` } });
    expect(response.status()).toBe(200);
  });

  test('student cannot enroll someone else', async ({ request }) => {
    const token = await apiLogin(request, demo.student.email, demo.student.password);
    const headers = { Authorization: `Bearer ${token}` };
    const courses = await (await request.get(`${API}/course/get-all`, { headers })).json() as { id: number }[];
    const response = await request.post(`${API}/enrollment/enroll`, {
      headers,
      data: { studentId: 999999, courseId: courses[0]?.id ?? 1 }
    });
    expect(response.status()).toBe(403);
  });

  test('health endpoint stays public', async ({ request }) => {
    const response = await request.get(`${API}/health`);
    expect(response.status()).toBe(200);
  });
});

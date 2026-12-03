import { defineConfig, devices } from '@playwright/test';

// The API runs against its own database so UI tests never touch the development data.
const e2eConnection =
  process.env.E2E_CONNECTION_STRING ??
  'Server=localhost,1433;Database=StudentHub_E2E;User Id=sa;Password=StudentHub!Dev2026;TrustServerCertificate=True;Encrypt=False';
const reuse = !process.env.CI;

export default defineConfig({
  testDir: './tests',
  fullyParallel: false,
  workers: 1,
  retries: process.env.CI ? 1 : 0,
  timeout: 45_000,
  reporter: [['list'], ['html', { open: 'never', outputFolder: 'playwright-report' }]],
  use: {
    baseURL: 'http://localhost:4200',
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure'
  },
  projects: [{ name: 'chromium', use: { ...devices['Desktop Chrome'] } }],
  webServer: [
    {
      command: 'dotnet run --project ../src/StudentHub --no-launch-profile --urls http://localhost:5182',
      url: 'http://localhost:5182/health',
      reuseExistingServer: reuse,
      timeout: 240_000,
      env: { ConnectionStrings__DefaultConnection: e2eConnection, ASPNETCORE_ENVIRONMENT: 'Development' }
    },
    {
      command: 'npx ng serve --port 4200',
      cwd: '../web',
      url: 'http://localhost:4200',
      reuseExistingServer: reuse,
      timeout: 240_000
    }
  ]
});

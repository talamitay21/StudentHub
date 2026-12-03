import { defineConfig, devices, PlaywrightTestConfig } from '@playwright/test';
import base from './playwright.config';

// Records the walkthrough with fresh API and web servers. The API gets its own new database for each
// run, so the recording shows only the demo data and never the leftovers of earlier test runs.
const demoDatabase = `StudentHub_Demo_${Date.now()}`;
const baseConnection =
  process.env.E2E_CONNECTION_STRING ??
  'Server=localhost,1433;Database=StudentHub_E2E;User Id=sa;Password=StudentHub!Dev2026;TrustServerCertificate=True;Encrypt=False';
const demoConnection = baseConnection.replace(/Database=[^;]*/i, `Database=${demoDatabase}`);

type ServerEntry = { command: string; env?: Record<string, string>; [key: string]: unknown };
const servers = (Array.isArray(base.webServer) ? base.webServer : [base.webServer]) as unknown as ServerEntry[];

export default defineConfig({
  ...base,
  testDir: './demo',
  outputDir: './demo-output',
  workers: 1,
  retries: 0,
  timeout: 240_000,
  reporter: [['list']],
  projects: [
    {
      name: 'demo',
      use: {
        ...devices['Desktop Chrome'],
        viewport: { width: 1280, height: 720 },
        video: { mode: 'on', size: { width: 1280, height: 720 } }
      }
    }
  ],
  webServer: servers.map((server) => ({
    ...server,
    reuseExistingServer: false,
    env: server.command.includes('dotnet run')
      ? { ...server.env, ConnectionStrings__DefaultConnection: demoConnection }
      : server.env
  })) as unknown as PlaywrightTestConfig['webServer']
});

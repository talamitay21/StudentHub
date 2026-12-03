# StudentHub: project status

Last updated: 2026-12-03

## Status

All eight roadmap milestones are complete and merged to `main`. CI passes on `main`.

| # | Milestone | Status |
|---|---|---|
| 1 | Standalone repo, baseline verified, branding to StudentHub | Done |
| 2 | Domain and CQRS | Done |
| 3 | SQL Server, migrations, seed, stored procedures, benchmarks | Done |
| 4 | JWT login and role-based authorization | Done |
| 5 | Angular frontend in `web/` | Done |
| 6 | xUnit and Playwright E2E tests | Done |
| 7 | GitHub Actions CI | Done (green on `main`) |
| 8 | README rewrite and push | Done |

## Verified results

- xUnit (`dotnet test StudentHub.sln`): 55 of 55 pass, locally and in CI.
- Playwright (`e2e/`, Chromium): 22 of 22 pass, locally and in CI.
- CI on `main`: build, migrations, xUnit, Angular build and Playwright all succeed (latest run 3m24s).
- Benchmarks: measured numbers are in `docs/benchmarks.md` and summarised in the README.

## Environment

- Local folder: `C:\Users\talgx\Desktop\student_hub`. Origin: `https://github.com/talamitay21/StudentHub`.
- SQL Server container `studenthub-sql` (SQL Server 2022, port 1433). Start it with `docker start studenthub-sql` after a reboot.
- Node 22.15 on this machine. Angular 21 CLI is used because the newest CLI needs Node 22.22 or later.
- Frontend installs need `--legacy-peer-deps` (npm peer-resolution issue).

## Known issues

- The development database `StudentHub` contains test rows from early test runs (before the test server got its own database). The benchmark data is unaffected because it was measured before those runs.
- Demo accounts and the JWT signing key in `appsettings.json` are for development only.
- The Angular project has no unit-test suite yet (the scaffolded spec was removed with `jsdom`).

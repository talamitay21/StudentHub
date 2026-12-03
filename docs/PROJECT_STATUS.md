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

- xUnit (`dotnet test StudentHub.sln`): 79 of 79 pass locally (0 skipped). See the CI note below for the GitHub run.
- Angular unit tests (`npm test` in `web/`): 5 of 5 pass, locally and in CI.
- Playwright (`e2e/`, Chromium): 32 of 32 pass locally (one earlier test was flaky and is fixed).
- CI on `main`: build, migrations, xUnit, Angular build and unit tests, and Playwright all succeed.
- Benchmarks: measured numbers are in `docs/benchmarks.md` and summarised in the README.

## Environment

- Local folder: `C:\Users\talgx\Desktop\student_hub`. Origin: `https://github.com/talamitay21/StudentHub`.
- SQL Server container `studenthub-sql` (SQL Server 2022, port 1433). Start it with `docker start studenthub-sql` after a reboot.
- Node 22.15 on this machine. Angular 21 CLI is used because the newest CLI needs Node 22.22 or later.
- Frontend installs need `--legacy-peer-deps` (npm peer-resolution issue).

## Account recovery and first administrator (2026-12-03)

- **First administrator:** on startup, if no user has the Admin role, the API creates one from `Bootstrap__AdminEmail`, `Bootstrap__AdminPassword` and optionally `Bootstrap__AdminFullName`. The password must be at least 12 characters. Nothing is created when an admin already exists, so restarts are safe. The password is never stored in source control.
- **Password reset:** `POST /auth/forgot-password` always returns 200, so it cannot be used to find accounts. A reset link is valid for 30 minutes and can be used once. Only a SHA-256 hash of the token is stored. `POST /auth/reset-password` sets the new password and retires the user's other outstanding links.
- **Delivery:** only Development delivers links, and it does so by writing them to the API log (`PasswordReset:AppBaseUrl` sets the link's base URL, default `http://localhost:4200`). Other environments use `UndeliveredPasswordResetSender`, which logs that a reset was requested but never logs the link. **Real email delivery is not implemented.** Until an `IPasswordResetSender` that sends email is registered, a reset cannot be completed outside Development.
- **Web:** `/forgot-password` and `/reset-password?token=...` pages, with a link from the sign-in page.

## Hardening (2026-12-03)

- Signing key exists only in Development; production refuses to start without `Jwt__Key`. Demo accounts are created only in Development.
- Teachers manage only their own courses and rosters. Students can see and leave their own enrollments. Admins can change roles, but not their own.
- Swagger has an Authorize button. Docker: `docker compose up --build` runs SQL Server, API and web.

## Known issues

- The development database `StudentHub` contains test rows from early test runs (before the test server got its own database). The benchmark data is unaffected because it was measured before those runs.
- The legacy `Student` table is merged into `User` (students are users with the Student role). The development database had 70 old student rows: 11 were copied as new users, and 59 were skipped because their emails already existed in `Users`. The old rows were not checked before the table was dropped.
- Users and students lists are paged. Users use the `usp_SearchUsers` stored procedure.
- No real email delivery for password reset (see above).
- No account lockout after failed sign-ins, no refresh tokens, and no HTTPS configuration in this repository.
- Frontend installs need `--legacy-peer-deps`. Angular unit tests must be run from PowerShell on Windows (drive-letter casing).

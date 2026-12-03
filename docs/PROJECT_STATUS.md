# StudentHub: project status

Last updated: 2026-12-03

## Repository and environment

- Local folder: `C:\Users\talgx\Desktop\student_hub` (branch `main`, clean working tree)
- GitHub origin: `https://github.com/talamitay21/StudentHub.git`. `main` is pushed (HEAD `71a1b13`).
- `gh` is authenticated as `talamitay21`.
- .NET SDK 10.0.404. Docker Desktop 28.1.1.
- SQL Server container: `studenthub-sql` (image `mcr.microsoft.com/mssql/server:2022-latest`, port 1433, sa password from `appsettings.json`). It must be running for the API and tests. Start it with `docker start studenthub-sql` after a reboot.
- `includeCoAuthoredBy: false` and empty attribution are set in `~/.claude/settings.json`. No commit contains a `Co-Authored-By` line.

## Milestone status (from the roadmap)

| # | Milestone | Status |
|---|---|---|
| 1 | Standalone repo, baseline verified, branding to StudentHub | Done. Single-root history starts at `af9899d`. LICENSE has the copyright line. No upstream references in the tree. |
| 2 | Domain and CQRS (`feat/domain-cqrs`) | Done and merged to `main` (`1783e4f`). |
| 3 | SQL Server, migrations, seed, stored procedures, benchmarks (`feat/sqlserver-performance`) | Done and merged to `main` (`71a1b13`). Benchmarks are in `docs/benchmarks.md`. |
| 4 | JWT auth and RBAC (`feat/jwt-rbac`) | Not started. No auth code on `main`. |
| 5 | Angular frontend in `/web` | Not started. |
| 6 | Testing: xUnit extensions and `/e2e` Playwright | Partial. xUnit exists (40 tests). Playwright not started. |
| 7 | GitHub Actions CI (`.github/workflows/ci.yml`) | Not started. |
| 8 | README rewrite and push | Not started. The README is still the placeholder. |

## Verified results (2026-12-03)

- `dotnet build StudentHub.sln`: succeeded, 0 warnings, 0 errors.
- `dotnet test StudentHub.sln`: 40 total, 40 passed, 0 failed (run against the SQL Server container).
- Benchmarks (from `docs/benchmarks.md`, measured 2026-12-02): on 100,000 users, 2,000 courses and 284,850 enrollments, the role and name search median went from 28.25 ms to 13.40 ms (-52.6%). Full course enrollment counts went from 33.32 ms to 26.58 ms (-20.2%).

## Known issues

- The test suite needs the SQL Server container. Without it, all 80 test runs fail with a connection timeout (the earlier 80/80 failure was for this reason; the count is now 40).
- The working tree has `TestResults/`, `tools/**/bin` and `obj` folders. Check `.gitignore` before committing.

## Next steps

1. Milestone 4: JWT login, role-based authorization (`Admin`, `Teacher`, `Student`) on every endpoint, branch `feat/jwt-rbac`.
2. Milestone 5: Angular app in `/web`.
3. Milestone 6: Playwright E2E in `/e2e`, plus xUnit tests for auth and RBAC.
4. Milestone 7: CI workflow with a SQL Server service container.
5. Milestone 8: README rewrite (Mermaid diagram, setup, benchmark summary), then push `main`.

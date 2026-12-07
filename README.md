# StudentHub

StudentHub is a role-based student management system. Admins manage users, students and courses and enroll students. Teachers manage courses and see enrollment rosters. Students browse courses and enroll themselves.

The backend is an ASP.NET Core Minimal API (.NET 10) that follows CQRS with MediatR, uses SQL Server with EF Core migrations and T-SQL stored procedures, and authenticates with JWT bearer tokens. The frontend is an Angular app in `web/`. Playwright E2E tests live in `e2e/`, and GitHub Actions runs everything on each pull request.

## Screenshots

Admin view: course catalogue with enrollment counts, plus add, edit, roster and enroll actions.

![Admin course management](docs/screenshots/admin-courses.png)

Student view: browse courses, enroll, and see your own enrollments.

![Student enrollments](docs/screenshots/student-enrollments.png)

Captured from the app running locally with `docker compose up --build`, signed in with the demo accounts below.

## Architecture

```mermaid
flowchart LR
  subgraph Browser
    SPA["Angular app (web/)<br/>login, guards, role-based screens"]
  end

  subgraph API["ASP.NET Core Minimal API (src/StudentHub)"]
    Auth["JWT auth<br/>POST /auth/login"]
    Policies["Role policies<br/>Admin · Teacher · Student"]
    Endpoints["Endpoints<br/>user · student · course · enrollment"]
    Mediator["MediatR<br/>commands and queries"]
    Handlers["Handlers<br/>validation and business rules"]
    Data["EF Core DataContext<br/>and stored procedures"]
  end

  DB[("SQL Server 2022<br/>Docker container")]
  E2E["Playwright E2E (e2e/)"] -. drives .-> SPA
  XUnit["xUnit tests (tests/)"] -. calls .-> API

  SPA -- "Bearer token" --> Auth
  SPA -- "Bearer token" --> Endpoints
  Endpoints --> Policies
  Endpoints --> Mediator --> Handlers --> Data --> DB
```

## Tech stack

| Layer | Technology |
|---|---|
| API | .NET 10, ASP.NET Core Minimal APIs, MediatR 12 (CQRS), Swashbuckle (Swagger UI) |
| Auth | JWT bearer tokens (`Microsoft.AspNetCore.Authentication.JwtBearer`), PBKDF2-SHA256 password hashes |
| Data | SQL Server 2022, EF Core 10 with migrations, T-SQL stored procedures, targeted indexes |
| Frontend | Angular 21 (standalone components, signals, functional guards and interceptors) |
| Tests | xUnit v3 with `WebApplicationFactory` (backend), Playwright with TypeScript (E2E) |
| CI | GitHub Actions with a SQL Server service container |

## Roles

| Area | Admin | Teacher | Student |
|---|:---:|:---:|:---:|
| Sign in | yes | yes | yes |
| Users (list, create, get) | yes | no | no |
| Students (read, paged) | yes | yes | no |
| Students (create, update, delete) | yes | no | no |
| Courses (read) | yes | yes | yes |
| Courses (create, update, delete) | any course | own courses only | no |
| Enroll a student | any student | no | only themselves |
| Remove an enrollment | yes | no | only their own |
| Course roster | any course | own courses only | no |
| View own enrollments | yes | no | yes |
| Change a user's role | yes (not their own) | no | no |

Students are users with the Student role. Their details (address, date of birth, active flag) live on the user record. Users and students can be listed one page at a time: `/user/page` runs through the `usp_SearchUsers` stored procedure, and `/student/page` pages students directly.

Every endpoint requires a signed-in user unless it is public (`/auth/login`, `/health`, Swagger).

## Quick start with Docker

```bash
docker compose up --build
```

This starts SQL Server, the API and the web app. Open http://localhost:8080 for the app and http://localhost:5182/swagger for the API. The compose stack runs the API in Development mode so the demo accounts exist.

## Repository layout

```
src/StudentHub/     API: endpoints, MediatR commands and handlers, auth, EF Core, migrations
tests/StudentHub.Tests/  xUnit integration and unit tests
web/                Angular frontend (unit tests in *.spec.ts)
e2e/                Playwright end-to-end tests
docker-compose.yml  SQL Server, API and web app as containers
scripts/sql/        Seed script for the 100k-row benchmark data set
tools/StudentHub.Benchmarks/  Benchmark runner for the SQL Server queries
docs/               Benchmark write-up and raw results
.github/workflows/  CI pipeline
```

## Prerequisites

- .NET 10 SDK
- Node.js 22 or newer, with npm
- Docker Desktop (or any SQL Server 2022 instance reachable at `localhost,1433`)

## Setup

### 1. Start SQL Server

```bash
docker run -d --name studenthub-sql \
  -e ACCEPT_EULA=Y -e "MSSQL_SA_PASSWORD=StudentHub!Dev2026" \
  -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
```

After a reboot, start the container again with `docker start studenthub-sql`.

### 2. Run the API

```bash
dotnet run --project src/StudentHub --launch-profile StudentHub
```

The database is migrated and seeded on startup. Open Swagger UI at http://localhost:5182/swagger.

### 3. Run the Angular app

```bash
cd web
npm install --legacy-peer-deps
npm start
```

Open http://localhost:4200. The dev server proxies API routes to `http://localhost:5182` (see `web/proxy.conf.json`).

`--legacy-peer-deps` is needed with the npm version bundled with Node 22 because of a peer-dependency resolution issue in npm.

### 4. Demo accounts

The development database is seeded with one account per role. These passwords are for local development only:

| Role | Email | Password |
|---|---|---|
| Admin | `admin@studenthub.local` | `Admin!Demo2026` |
| Teacher | `teacher@studenthub.local` | `Teacher!Demo2026` |
| Student | `student@studenthub.local` | `Student!Demo2026` |

### 5. Configuration

Settings live in `src/StudentHub/appsettings.json`:

- `ConnectionStrings:DefaultConnection`: SQL Server connection string
- `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiryMinutes`: token settings

The JWT signing key is set only in `appsettings.Development.json`. Outside Development the API refuses to start until a key is supplied, for example through the `Jwt__Key` environment variable (at least 32 characters). Demo accounts are created only in Development.

**First administrator.** When no user has the Admin role, the API creates one at startup from these settings (set them as environment variables, never in source control):

- `Bootstrap__AdminEmail`
- `Bootstrap__AdminPassword` (at least 12 characters)
- `Bootstrap__AdminFullName` (optional, defaults to "Administrator")

If no admin exists and these are not set, the API logs a warning outside Development. Restarts never create a second admin.

**Password reset.** `POST /auth/forgot-password` and `POST /auth/reset-password` back the reset pages in the web app. Links expire after 30 minutes and work once. In Development the link is written to the API log; `PasswordReset__AppBaseUrl` sets its base URL. **Email delivery is not implemented**: outside Development no email is sent, so a reset cannot be completed until a real `IPasswordResetSender` is registered.

Swagger UI has an **Authorize** button. Paste the `accessToken` from `POST /auth/login` to call protected endpoints.

## Running the tests

### Backend (xUnit)

Requires the SQL Server container. Each test class creates its own database, migrates and seeds it, and drops it afterwards.

```bash
dotnet test StudentHub.sln
```

### Angular unit tests

```bash
cd web
npm test
```

On Windows, run this from PowerShell. Git Bash can start the test runner with a lower-case drive letter, which breaks Vitest's module loading.

### End-to-end (Playwright)

Playwright starts the API (on a separate `StudentHub_E2E` database) and the Angular dev server itself.

```bash
cd e2e
npm install --legacy-peer-deps
npx playwright install chromium
npx playwright test
npx playwright show-report
```

### Demo video

`npm run demo` (in `e2e/`) records a captioned walkthrough of the app to `e2e/demo-output/`. It starts fresh API and web servers on a new, empty database each run, so the recording shows only the demo data. Convert the recording to MP4 with ffmpeg:

```bash
ffmpeg -i e2e/demo-output/<run>/video.webm -c:v libx264 -crf 23 -pix_fmt yuv420p e2e/demo-output/studenthub-walkthrough.mp4
```

### Continuous integration

`.github/workflows/ci.yml` runs on every pull request and on pushes to `main`. It builds the backend and the Angular app, starts a SQL Server service container, applies migrations, runs the xUnit tests and the Playwright suite, and uploads the Playwright HTML report as the `playwright-report` artifact.

## CI/CD

- **Pull requests:** `ci.yml` runs the build, migrations and all tests. Nothing is published.
- **Push to `main`:** after a successful CI run, `.github/workflows/cd.yml` builds the two Docker images and pushes them to GitHub Container Registry (GHCR), tagged `sha-<short commit>` and `latest`.
- **Tag `v*`:** the same workflow also pushes the version tag (for example `1.2.0`) and creates a GitHub Release with generated notes.
- **Images:** `ghcr.io/talamitay21/studenthub-api` and `ghcr.io/talamitay21/studenthub-web`. Layer caching uses the GitHub Actions cache.
- **Run from the published images:** `docker compose -f docker-compose.release.yml up`. Pin a version with `STUDENTHUB_TAG=1.2.0`. If the packages are private, run `docker login ghcr.io` first with a token that has `read:packages`.
- The workflows only build and publish images. Nothing is deployed to a server or cloud host.

## Test results

Latest local run (Windows 11, SQL Server 2022 in Docker, Node 22.15). CI on `main` is green for the same suites:

- xUnit: 80 total, 80 passed, 0 failed, 0 skipped
- Angular unit tests (Vitest): 5 passed
- Playwright (Chromium): 32 passed

## Performance benchmarks

Measured with `tools/StudentHub.Benchmarks` on SQL Server 2022 in Docker, with 100,000 users, 2,000 courses and 284,850 enrollments. Each query ran 3 warm-up and 30 measured times. Times are client-side wall-clock milliseconds, including reading all rows. The full write-up is in [docs/benchmarks.md](docs/benchmarks.md).

| Query | Rows | Before median (ms) | After median (ms) | Median change |
|---|---:|---:|---:|---:|
| Users: role + name prefix search (`usp_SearchUsers`, page 1) | 20 | 28.25 | 13.40 | -52.6% |
| Users: name prefix search across roles (`usp_SearchUsers`, page 1) | 20 | 29.63 | 13.64 | -54.0% |
| Enrollments: students of one course, ordered by name | 142 | 1.30 | 1.04 | -19.3% |
| Courses: enrolled count per course (full catalogue) | 2,000 | 33.32 | 26.58 | -20.2% |
| Courses: courses taught by one teacher | 1 | 0.58 | 0.55 | -5.0% |
| Enrollments: courses of one student (control) | 3 | 0.60 | 0.58 | -4.1% |

The gains come from indexes on `Users (Role, FullName)` and `Users (FullName)`, added in the `PerformanceIndexes` migration.

## Reproducing the benchmarks

1. Apply the migrations (the API does this on startup), then run `scripts/sql/seed-100k.sql` against the `StudentHub` database. The script is set-based and stops if the data is already present.
2. Measure the "before" phase, then apply the `PerformanceIndexes` migration and measure the "after" phase:

   ```bash
   dotnet run --project tools/StudentHub.Benchmarks -- --phase before
   dotnet run --project tools/StudentHub.Benchmarks -- --phase after
   ```

3. Regenerate the report with `dotnet run --project tools/StudentHub.Benchmarks -- --render`, which writes [docs/benchmarks.md](docs/benchmarks.md).

## Acknowledgements

StudentHub started from [CQRS.MinimalAPI.Demo](https://github.com/matjazbravc/CQRS.MinimalAPI.Demo) by Matjaž Bravc, released under the MIT License. That project provided the original Minimal API and CQRS skeleton with MediatR. Its copyright notice is kept in [LICENSE](LICENSE).

## License

MIT. See [LICENSE](LICENSE). The original copyright (c) 2020 Matjaž Bravc is retained alongside copyright (c) 2026 Tal Amitay for the changes in this repository.

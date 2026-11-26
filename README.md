# Baby Tracker

Baby Tracker is a web application for parents to keep information about their children and record day-to-day health, treatment, and food observations. A parent signs in, chooses a child, completes a form, and can review saved reports later. The app is built as a React frontend, an ASP.NET Core Web API, and a PostgreSQL database.

> The health and food records are intended to help organize observations for discussion with a healthcare professional. The application does not diagnose conditions or replace medical advice.

## What the project does

### Parent accounts and child profiles

- Parents sign in to accounts created by an administrator or medical professional.
- Parent accounts are created through the authenticated `/api/account/register-parent` endpoint and assigned the `Parent` role.
- After signing in, a parent can list their children and add a child with a name, date of birth, and gender.
- The API associates children and their records with the authenticated parent. Requests for a child that does not belong to the signed-in parent are rejected or return not found.

### Daily symptom reports

- The app loads active symptom types and their questions from the API.
- Mandatory symptoms are included automatically; parents can select other available symptoms.
- A report can include answers and supported image or video attachments.
- Reports are grouped by child and local report date. Saving again for the same date creates a new version, preserving the earlier version for review.
- The parent can browse report history and open a saved, read-only version.
- Report dates are calculated using the `Europe/Sofia` time zone in the API.

### Treatment records

- Parents can select treatments and fill out treatment-specific and shared questions.
- Treatment reports can include supported attachments and are stored per child.
- The app provides treatment history and read-only saved report views.

### Food diary

- Parents can log a meal or drink for a child and a selected date.
- Entries can include the meal time and type, food name, portion, amount eaten, whether the food is new, reaction, observed symptoms, and notes.
- Entries can include up to 10 image or video attachments, with a 20 MB limit per file.
- The diary can be browsed by date, and saved media can be opened from an entry.

## Technology and layout

| Part | Technology | Location |
| --- | --- | --- |
| Frontend | React 19, Vite 7, JavaScript | `vite-project/` |
| Backend API | ASP.NET Core 8, ASP.NET Core Identity | `Asp_logic/WebApplication1/` |
| Data access | Entity Framework Core 8 and Npgsql | `Asp_logic/WebApplication1/Data/` and `Migrations/` |
| Database | PostgreSQL 16 | `docker-compose.yml` |
| Container publishing | GitHub Actions and GitHub Container Registry (GHCR) | `.github/workflows/publish-api-image.yml` |

At a high level, the browser calls the API; the API authenticates users, checks record ownership, and reads or writes data in PostgreSQL. New symptom, treatment, and food diary media is uploaded to Cloudinary as authenticated assets. PostgreSQL stores each asset's Cloudinary URL and public ID with its file metadata; the API checks access permissions and proxies signed downloads. Legacy files remain available from the existing Docker volumes.

```text
Browser (Vite, http://localhost:5173)
                 │ HTTP + bearer token
                 ▼
ASP.NET Core API (http://localhost:8080)
          │                  │
          ▼                  ▼
PostgreSQL             Cloudinary
localhost:5433         authenticated image/video assets
```

## Requirements

For the recommended Docker-based setup:

- Git
- Docker Desktop with Docker Compose
- Node.js and npm (a Vite-compatible Node.js version; use a current supported Node.js LTS release)

For running the API directly on the host instead of in a container, install the .NET 8 SDK as well.

## Run the application locally (recommended)

These steps run PostgreSQL and the API in Docker, and run the Vite frontend in a terminal on your computer.

### 1. Get the project

```bash
git clone https://github.com/Nikolai-Marinov/Website.git
cd Website
```

If you already have the repository checked out, open a terminal in its root folder (the folder containing `docker-compose.yml`).

### 2. Start the database and API

Copy `.env.example` to `.env` in the repository root. Set `CLOUDINARY_URL` from Cloudinary's API Keys page to enable uploads. Set `EMAIL_SCRIPT_URL` and `EMAIL_SCRIPT_SECRET` to enable email verification for accounts you create locally. Keep the secret server-side and out of frontend variables. Without the email settings, account creation is disabled; without Cloudinary, uploads return a clear service-unavailable response while existing media remains readable.

Make sure Docker Desktop is running, then run this from the repository root:

```bash
docker compose up --build -d
```

Compose starts:

- PostgreSQL on `localhost:5433` (inside the Compose network the API connects to `db:5432`).
- The ASP.NET API on `http://localhost:8080`.

The API applies Entity Framework migrations and creates the `Parent`, `Admin`, and `HealthcareProfessional` roles when it starts. In Development mode, Swagger is available at [http://localhost:8080/swagger](http://localhost:8080/swagger).

Check container status and API logs with:

```bash
docker compose ps
docker compose logs -f api
```

### 3. Configure and start the frontend

In a second terminal, create `vite-project/.env.local` with this setting:

```dotenv
VITE_API_URL=http://localhost:8080
```

This value is used by the shared API helper and the food diary for requests and media. Keep local environment files out of source control. Restart Vite after changing an environment file.

Install dependencies and start Vite:

```bash
cd vite-project
npm ci
npm run dev
```

Open the local address Vite prints, normally [http://localhost:5173](http://localhost:5173). The API's CORS policy allows this origin.

### 4. Use the app

1. Create a parent account from the sign-in page. New accounts continue to the child-information form; returning parents sign in and see their child list.
2. Add a child if the account has none yet, or use **Add child** from the child list.
3. Select a child to start a daily symptom report, record treatment information, or open the food diary.
4. Save entries and use the history pages to review previous reports.

The API stores the bearer access token in the browser's `sessionStorage` for authenticated requests. Closing the browser tab/session clears that session data.

## Run the API directly on your computer (optional)

This is useful when developing the C# API. PostgreSQL must still be available on port `5433` with the database settings from `Asp_logic/WebApplication1/appsettings.json`, or with equivalent environment overrides.

One option is to start only the database service in Docker:

```bash
docker compose up -d db
```

Then, in another terminal:

```bash
cd Asp_logic/WebApplication1
dotnet restore
dotnet run --urls http://localhost:8080
```

The API applies database migrations on startup. Start the frontend using the steps above. The API CORS configuration currently permits `http://localhost:5173`.

## Publish the app on Render

The repository includes `render.yaml` for a Render Blueprint deployment. It creates a public static frontend, an ASP.NET API, and a managed PostgreSQL database. The frontend/API URLs and CORS origin are linked automatically. The API applies database migrations at startup and exposes `/health` for deployment health checks. The API and database use Render's free plans for an initial trial.

1. Push this repository to GitHub and connect the repository to a Render account.
2. In Render, create a new **Blueprint** and select this repository. Review the free service plans before applying them.
3. Enter the `CLOUDINARY_URL` value from the Cloudinary dashboard when prompted. Enter `ADMIN_EMAIL` and a strong `ADMIN_PASSWORD` for the initial administrator account. These values are stored as service secrets and must not be committed to Git.
4. Apply the Blueprint and wait for both services to deploy. Use the `babytracker-web` URL to open the app. The API URL is for service communication and health checks.

The hosted database is new and starts empty; it does not copy data from your local Docker database. Render's free API can sleep after inactivity and take about a minute to wake. Its free PostgreSQL database expires 30 days after creation, is not backed up, and can be deleted after an additional 14-day grace period. Do not store long-term or irreplaceable child health records there; upgrade the database and arrange backups before relying on it. Treat child health records and uploaded media as sensitive information, and share the public URL only with intended users.

### Email confirmation

New parent and medical-professional accounts require email confirmation before sign-in. The API calls a Google Apps Script web app, which sends mail through the Gmail account that deployed the script. To set it up, create a script at [script.google.com](https://script.google.com), paste in `email-sender/Code.gs`, and add a long random secret as the `EMAIL_SCRIPT_SECRET` Script Property in Project Settings. Deploy it as a Web app that executes as you and allows access to anyone; the shared secret protects the endpoint. Authorize Gmail access when prompted, then copy the deployed `/exec` URL. Set `EMAIL_SCRIPT_URL` and the same `EMAIL_SCRIPT_SECRET` on the `babytracker-api` service in Render. For local Docker use, put those values in the root `.env`. Keep the shared secret private. The Blueprint sets `PUBLIC_APP_URL` from the frontend service. If the Blueprint already exists, add the email variables manually and redeploy the API. Existing accounts are marked confirmed by the migration so current users are not locked out.

## Main API endpoints

Most account and child-specific endpoints require the bearer token returned by login. Swagger in Development mode shows request and response schemas.

| Endpoint | Purpose |
| --- | --- |
| `POST /api/account/register-parent` | Create an account and assign the Parent role |
| `POST /auth/login` | Sign in and receive an Identity bearer token |
| `GET /api/auth-test` | Check that an authenticated request is accepted |
| `GET /api/babies` | List children belonging to the signed-in parent |
| `POST /api/babies` | Add a child to the signed-in parent's account |
| `GET /api/symptom-types` | Load active symptom types and questions |
| `GET /api/daily-symptom-reports/today/{babyId}` | Load today's report, if one exists |
| `POST /api/daily-symptom-reports` | Save a symptom report/version and any uploaded files |
| `GET /api/daily-symptom-reports/history/{babyId}` | Load a child's report history |
| `GET /api/daily-symptom-reports/versions/{versionId}` | Load a saved report version |
| `GET /api/treatments/setup` | Load treatment categories and questions |
| `GET /api/treatment-reports/{babyId}` | Load treatment history for a child |
| `GET /api/treatment-reports/versions/{versionId}` | Load a saved treatment report version |
| `POST /api/treatment-reports` | Save treatment information and attachments |
| `POST /api/food-diary` | Save a food diary entry and attachments |
| `GET /api/food-diary/{babyId}` | Load food diary entries for a child |

### Data and uploaded files

The Docker Compose file declares three persistent volumes:

- `postgres_data`: PostgreSQL tables and records.
- `uploads_data`: uploaded symptom and treatment media saved under the API's uploads folder.
- `food_diary_files_data`: food diary attachments.

`docker compose down` stops and removes the containers but keeps these volumes. **`docker compose down -v` deletes the volumes and their data.**

Migrations create/update the database schema, and startup creates the Identity roles. They do not automatically restore `database.dump` or `Bd/DataBase.backup`. Symptom types, questions, and treatment setup are database-backed; an empty database needs the appropriate catalog records loaded before those screens have options.

## Docker image publishing

The API image is published to GitHub Container Registry as:

```text
ghcr.io/nikolai-marinov/website-api:latest
```

The workflow at `.github/workflows/publish-api-image.yml` runs when changes to `Asp_logic/WebApplication1/**` or the workflow itself are pushed to `main`. It can also be started manually from the repository's **Actions** tab. It publishes both the `latest` tag and a commit-specific `sha-...` tag. It builds only the API image; PostgreSQL is pulled from Docker Hub as `postgres:16`. There is not currently a frontend Docker image.

The Compose service has both a `build` definition and an `image` name:

- To build and run the API from the local source, use `docker compose up --build`.
- To use the published image, pull it and start without rebuilding:

```bash
docker compose pull api
docker compose up -d --no-build
```

If the GHCR package is private, authenticate Docker with GitHub and an account token that can read packages before pulling. If the image has not been published yet or the pull fails, use the local build command above.

## Configuration and deployment notes

- The Compose file and Development app settings currently contain a sample PostgreSQL password for local development. Replace it with a private value before using this setup with real data or deploying it. Do not commit production credentials.
- The API currently enables Development settings in Compose and exposes plain HTTP on port `8080`; this is for local development, not a production deployment.
- The CORS policy currently allows only `http://localhost:5173`.
- Some frontend report and treatment screens currently use `http://localhost:8080` directly, while shared requests use `VITE_API_URL`. A production frontend/API deployment needs a consistent API base URL and matching CORS configuration.
- The frontend is not included in Docker Compose as a container. It currently runs with Vite during development.
- Symptom and food diary upload validation currently permits supported image/video formats up to 20 MB per file; the API also limits the number of attachments per report/entry.

## Useful commands

From the repository root:

```bash
# Start or rebuild the local stack
docker compose up --build -d

# Follow API logs
docker compose logs -f api

# Stop containers and preserve database/media volumes
docker compose down

# Stop containers and permanently remove database/media volumes
docker compose down -v
```

From `vite-project/`:

```bash
npm ci
npm run dev
npm run build
npm run lint
```

## Troubleshooting

### The frontend reports a network or failed API request

- Confirm Docker Desktop is running and `docker compose ps` shows both `api` and `db` healthy/running.
- Check `docker compose logs -f api` for startup or database errors.
- Confirm `vite-project/.env.local` contains `VITE_API_URL=http://localhost:8080`, then restart Vite.
- Use `http://localhost:5173` for the frontend; the API only allows that CORS origin at present.

### The API cannot connect to PostgreSQL

- When both services run in Compose, the API connects to `db:5432`; from the host, PostgreSQL is exposed at `localhost:5433`.
- Wait for the database health check before retrying.
- If an existing PostgreSQL volume was created with a different password, changing the Compose environment alone does not change the password inside that existing database. Preserve data and update the database credentials deliberately.

### Sign-in works but a protected request fails

- Sign out/in by reloading the page and logging in again to get a fresh token.
- Check that the `Authorization: Bearer ...` header reaches the API.
- Confirm the requested child belongs to the signed-in parent.

### There are no symptom or treatment choices

The API loads active symptom types and treatment setup from PostgreSQL. Migrations create the tables but do not seed these catalogs. Load the catalog data into the database before testing these flows.

### Uploaded files disappear after recreating containers

Confirm the named volumes still exist. Avoid `docker compose down -v` unless you intend to erase all stored database data and uploaded media.

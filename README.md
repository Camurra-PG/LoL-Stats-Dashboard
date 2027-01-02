# LoL Stats Dashboard

![CI](https://github.com/Camurra-PG/LoL-Stats-Dashboard/actions/workflows/ci.yml/badge.svg)

A full-stack web application that fetches League of Legends match data from the official Riot Games API, caches it in a local database and turns it into personal statistics such as winrate, KDA, CS per minute and performance per champion, shown in a filterable dashboard.

This is a learning project built to practice **C# / ASP.NET Core**, **object-oriented design**, **REST APIs**, **Entity Framework Core**, **automated testing**, **React with TypeScript**, **Docker** and **CI with GitHub Actions**.

![Dashboard](docs/dashboard.png)

---

## Features

**Backend**
- Look up a player by Riot ID (`Name#Tag`) and resolve their PUUID
- Fetch a player's most recent match IDs and match details
- Cache matches in a SQLite database – only new matches are requested from Riot
- Personal match history: champion, role, K/D/A, win/loss, CS, CS per minute and KDA per game
- Overall statistics: games, wins, losses, winrate, average K/D/A, KDA and CS per minute
- Statistics per champion, sorted by games played
- Filter history and statistics by queue (Ranked Solo/Duo, Ranked Flex, ARAM)
- Database migrations are applied automatically on startup
- Interactive API documentation with Swagger UI

**Frontend**
- Single-page application built with **React + TypeScript** and Vite
- Client-side routing with React Router: search page and dashboard (`/dashboard?gameName=...&tagLine=...`)
- Search page for a Riot ID with input validation
- Dashboard with stat cards (winrate, KDA, CS per minute, games)
- Champion table and recent match list with win/loss highlighting
- Filters for game mode and number of games – the data reloads automatically when a filter changes
- Split into reusable components (`StatCard`, `ChampionTable`, `MatchList`, `Filters`) with typed props
- Typed API responses (`types.ts`) – TypeScript checks every access to the API data at build time
- The production build is served by ASP.NET Core from `wwwroot`, with a fallback to `index.html` so that routes like `/dashboard` also work after a page reload

**Testing**
- Unit tests with xUnit for the statistics logic, the Riot API client and both services
- Test doubles instead of real Riot calls: a fake `HttpMessageHandler` and a `FakeRiotApiClient` behind the `IRiotApiClient` interface
- In-memory SQLite database for service tests – every test starts with a fresh, empty database
- Integration tests with `WebApplicationFactory` for every API endpoint: the whole app is started in memory and called with real HTTP requests (200, 404, query parameters)

**DevOps**
- Docker image with a three-stage build: Node builds the frontend, the .NET SDK builds the backend, and only the ASP.NET runtime ends up in the final image
- CI pipeline with GitHub Actions on every push and pull request, with three jobs:
  - **Backend:** build, all tests and a vulnerable-package check
  - **Frontend:** lint (ESLint), type check and build, `npm audit`
  - **Docker:** builds the image once backend and frontend are green

---

## Tech Stack

| Area | Technology |
|---|---|
| Backend | C#, ASP.NET Core Web API (.NET 10) |
| Database | SQLite with Entity Framework Core 10 |
| External API | [Riot Games API](https://developer.riotgames.com/) (account-v1, match-v5) |
| Frontend | React 19, TypeScript, React Router, Vite, CSS |
| API documentation | OpenAPI + Swagger UI |
| Testing | xUnit, ASP.NET Core `WebApplicationFactory`, SQLite in-memory, ESLint |
| Container | Docker |
| CI | GitHub Actions |
| Tools | JetBrains Rider, Node.js / npm, Git, Postman, Docker Desktop |

---

## Architecture

```
Browser: React SPA  (SearchPage, DashboardPage + components)
        │  fetch() – HTTP / JSON
        ▼
Controllers         PlayersController, MatchesController
        │
        ▼
PlayerStatsService  finds the player in each match, calculates statistics
        │
        ▼
MatchService        caching logic: load from DB, fetch only missing matches
        │
        ├──► RiotApiClient      ──►  Riot Games API
        │
        └──► LolStatsDbContext  ──►  SQLite (lolstats.db)
```

- **Frontend** (`frontend/`) is a React + TypeScript app. `npm run build` compiles it into static files in `wwwroot`, which are served by the same ASP.NET Core app, so frontend and API share one origin (no CORS needed). Unknown URLs fall back to `index.html`, where React Router picks the right page.
- **Pages** (`DashboardPage`) hold the state and load the data; **components** only display what they receive as props and report changes back through callback props (e.g. `Filters`).
- **Controllers** handle incoming HTTP requests and return HTTP responses.
- **PlayerStatsService** extracts the requested player from each match and aggregates the statistics (overall and per champion).
- **MatchService** implements the caching: it asks Riot for the latest match IDs, checks which ones are already stored and only fetches the missing ones. Concurrent requests that try to store the same match are handled gracefully.
- **RiotApiClient** encapsulates all communication with the Riot API (base URL, API key, endpoints). The services depend on the **`IRiotApiClient`** interface, so the client can be replaced by a fake in tests.
- **DTOs** describe the JSON structure returned by Riot and by this API.
- **Entities** (`Models`) describe the database tables.
- **LolStatsDbContext** is the entry point to the database.

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/players/{gameName}/{tagLine}` | Account (PUUID, name, tag) |
| `GET` | `/api/players/{gameName}/{tagLine}/matches?count=20` | Most recent match IDs |
| `GET` | `/api/players/{gameName}/{tagLine}/history?count=10&queueId=420` | Personal match history with KDA and CS/min |
| `GET` | `/api/players/{gameName}/{tagLine}/stats?count=10&queueId=420` | Overall and per-champion statistics |
| `GET` | `/api/matches/{matchId}` | Details of a single match |

**Query parameters**
- `count` – number of matches to include
- `queueId` *(optional)* – filter by queue, e.g. `420` = Ranked Solo/Duo, `440` = Ranked Flex, `450` = ARAM. Omit for all queues.

Example response of `/stats`:

```json
{
  "gameName": "Camurra",
  "tagLine": "EUW",
  "games": 20,
  "wins": 10,
  "losses": 10,
  "winrate": 50,
  "avgKills": 9.15,
  "avgDeaths": 5.7,
  "avgAssists": 6.7,
  "kda": 2.78,
  "avgCsPerMinute": 7.21,
  "champions": [
    { "championName": "LeeSin", "games": 12, "wins": 4, "losses": 8, "winrate": 33.33, "kda": 3.03, "csPerMinute": 6.72 }
  ]
}
```

---

## Getting Started

You need a Riot Games **development API key** from the [Riot Developer Portal](https://developer.riotgames.com/) (development keys expire every 24 hours).

### Option A: Run with Docker

Requires [Docker Desktop](https://www.docker.com/products/docker-desktop/). No .NET or Node.js installation needed – the image builds the frontend and the backend itself.

```bash
# 1. Clone the repository
git clone https://github.com/Camurra-PG/LoL-Stats-Dashboard.git
cd LoL-Stats-Dashboard

# 2. Build the image
docker build -t lolstats .

# 3. Start a container
docker run --rm -p 8080:8080 -e "Riot__ApiKey=RGAPI-your-key-here" lolstats
```

Open `http://localhost:8080` and search for a Riot ID.

> The container runs in production mode, so Swagger UI is not available there. The database lives inside the container and starts empty on every run.

### Option B: Run locally with .NET

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download) and [Node.js](https://nodejs.org/) 22 or newer.

```bash
# 1. Clone the repository
git clone https://github.com/Camurra-PG/LoL-Stats-Dashboard.git
cd LoL-Stats-Dashboard

# 2. Build the frontend into src/LolStats/wwwroot
cd frontend
npm ci
npm run build

# 3. Store your Riot API key (never commit it!)
cd ../src/LolStats
dotnet user-secrets set "Riot:ApiKey" "RGAPI-your-key-here"

# 4. Run the application (the database is created automatically)
dotnet run
```

- **Dashboard:** `http://localhost:5248`
- **Swagger UI:** `http://localhost:5248/swagger` – browse and try out all endpoints
- **Example requests:** `src/LolStats/LolStats.http`

### Frontend development

For working on the frontend, run the Vite dev server next to the backend. It reloads the page instantly on every change and forwards all `/api` requests to the backend.

```bash
# Terminal 1 – backend
cd src/LolStats
dotnet run

# Terminal 2 – frontend
cd frontend
npm run dev
```

Open `http://localhost:5173`. The dev server does not check types – run `npm run build` (or `npm run lint`) to find TypeScript and lint errors before pushing.

### Running the tests

From the repository root:

```bash
dotnet test
```

No Riot API key or local database is needed – the tests replace the Riot API with a fake and use their own temporary databases.

Frontend checks (from the `frontend` folder):

```bash
npm run lint    # ESLint
npm run build   # TypeScript type check + production build
```

---

## Project Structure

```
├── Dockerfile          Multi-stage Docker build (frontend, backend, runtime)
├── .dockerignore
├── .github/workflows/  CI pipeline
├── frontend/           React + TypeScript app (Vite)
│   ├── src/
│   │   ├── pages/      SearchPage, DashboardPage
│   │   ├── components/ StatCard, ChampionTable, MatchList, Filters
│   │   ├── types.ts    TypeScript types for the API responses
│   │   ├── App.tsx     Layout and routes
│   │   └── main.tsx    Entry point
│   └── vite.config.ts  Dev server proxy and build output (wwwroot)
├── tests/LolStats.Tests/
│   ├── Clients/        RiotApiClient tests with a fake HttpMessageHandler
│   ├── Services/       StatsCalculator, MatchService and PlayerStatsService tests
│   ├── Integration/    API tests with WebApplicationFactory
│   └── Fakes/          FakeRiotApiClient (test double for IRiotApiClient)
└── src/LolStats/
    ├── Clients/        IRiotApiClient + RiotApiClient – communication with the Riot API
    ├── Controllers/    REST endpoints
    ├── Data/           LolStatsDbContext
    ├── Dtos/           Data Transfer Objects (Riot JSON and API responses)
    ├── Migrations/     EF Core database migrations
    ├── Models/         Entities (database tables)
    ├── Services/       MatchService (caching), PlayerStatsService (statistics)
    ├── wwwroot/        Generated frontend build (not in Git)
    ├── Program.cs      App configuration and dependency injection
    └── LolStats.http   Example HTTP requests
```

---

## Roadmap

| Status | Stage | Description |
|:---:|---|---|
| ✅ | **Stage 1** | Project setup, Riot account lookup |
| ✅ | **Stage 2a** | Fetch match IDs |
| ✅ | **Stage 2b** | Fetch match details |
| ✅ | **Stage 2c** | Cache matches in the database (EF Core + SQLite) |
| ✅ | **Stage 3a** | Personal match history (KDA, CS/min per game) |
| ✅ | **Stage 3b** | Overall statistics (winrate, averages, KDA, CS/min) |
| ✅ | **Stage 3c** | Statistics per champion |
| ✅ | **Stage 3d** | Filter by queue (Solo/Duo, Flex, ARAM) |
| ✅ | **Stage 4a** | Search page |
| ✅ | **Stage 4b** | Dashboard with stat cards and champion table |
| ✅ | **Stage 4c** | Recent match list |
| ✅ | **Stage 4d** | Filters for game mode and number of games |
| ✅ | **Stage 5a** | Docker image (multi-stage build) |
| ✅ | **Stage 5b** | Unit tests (xUnit, test doubles, in-memory SQLite) |
| ✅ | **Stage 5c** | Integration tests for all API endpoints (WebApplicationFactory) |
| ✅ | **Stage 6a** | Migrate the frontend to React + TypeScript |
| 🚧 | **Stage 6b** | Ranked info: tier, division, LP, season wins/losses and winrate |
| ⬜ | **Stage 7a** | Better error handling (expired API key, rate limits) |
| ⬜ | **Stage 7b** | Charts and matchup statistics |
| ⬜ | **Stage 7c** | Deployment / CD |

✅ done · 🚧 in progress · ⬜ planned

---

## Known Limitations

- Riot development API keys expire every 24 hours and have strict rate limits, so the app is meant to run locally rather than as a public website.
- An invalid or expired API key currently results in a generic server error instead of a clear message.
- In Docker, the database is not persisted between container runs (no volume yet).

---

## Legal

LoL Stats Dashboard isn't endorsed by Riot Games and doesn't reflect the views or opinions of Riot Games or anyone officially involved in producing or managing Riot Games properties. Riot Games, and all associated properties are trademarks or registered trademarks of Riot Games, Inc.

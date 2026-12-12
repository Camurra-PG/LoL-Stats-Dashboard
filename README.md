# LoL Stats Dashboard

![CI](https://github.com/Camurra-PG/LoL-Stats-Dashboard/actions/workflows/ci.yml/badge.svg)

A web application that fetches League of Legends match data from the official Riot Games API, caches it in a local database and turns it into personal statistics such as winrate, KDA, CS per minute and performance per champion.

This is a learning project built to practice **C# / ASP.NET Core**, **object-oriented design**, **REST APIs**, **Entity Framework Core** and, next, **HTML, CSS and JavaScript**.

> 🚧 **Work in progress.** The backend is functional; the frontend is next. See the [Roadmap](#roadmap).

---

## Features

**Implemented**
- Look up a player by Riot ID (`Name#Tag`) and resolve their PUUID
- Fetch a player's most recent match IDs and match details
- Cache matches in a SQLite database – only new matches are requested from Riot
- Personal match history: champion, role, K/D/A, win/loss, CS, CS per minute and KDA per game
- Overall statistics: games, wins, losses, winrate, average K/D/A, KDA and CS per minute
- Statistics per champion, sorted by games played
- Filter history and statistics by queue (e.g. Ranked Solo/Duo, Ranked Flex)
- Interactive API documentation with Swagger UI
- CI pipeline with GitHub Actions (build + vulnerable-package check)

**Planned**
- Frontend dashboard (HTML, CSS, JavaScript)
- Charts, matchup statistics, rate-limit handling, unit tests, deployment

---

## Tech Stack

| Area | Technology |
|---|---|
| Backend | C#, ASP.NET Core Web API (.NET 10) |
| Database | SQLite with Entity Framework Core 10 |
| External API | [Riot Games API](https://developer.riotgames.com/) (account-v1, match-v5) |
| API documentation | OpenAPI + Swagger UI |
| CI | GitHub Actions |
| Frontend *(next)* | HTML, CSS, JavaScript |
| Tools | JetBrains Rider, Git, Postman |

---

## Architecture

```
Frontend (HTML/CSS/JS)                    ← next
        │  HTTP / JSON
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

- **Controllers** handle incoming HTTP requests and return HTTP responses.
- **PlayerStatsService** extracts the requested player from each match and aggregates the statistics (overall and per champion).
- **MatchService** implements the caching: it asks Riot for the latest match IDs, checks which ones are already stored and only fetches the missing ones.
- **RiotApiClient** encapsulates all communication with the Riot API (base URL, API key, endpoints).
- **DTOs** describe the JSON structure returned by Riot and by this API.
- **Entities** (`Models`) describe the database tables.
- **LolStatsDbContext** is the entry point to the database.

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/players/{gameName}/{tagLine}` | Account (PUUID, name, tag) |
| `GET` | `/api/players/{gameName}/{tagLine}/matches?count=20` | Most recent match IDs |
| `GET` | `/api/players/{gameName}/{tagLine}/history?count=5&queueId=420` | Personal match history with KDA and CS/min |
| `GET` | `/api/players/{gameName}/{tagLine}/stats?count=20&queueId=420` | Overall and per-champion statistics |
| `GET` | `/api/matches/{matchId}` | Details of a single match |

**Query parameters**
- `count` – number of matches to include
- `queueId` *(optional)* – filter by queue, e.g. `420` = Ranked Solo/Duo, `440` = Ranked Flex. Omit for all queues.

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

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- EF Core CLI tool (version 10):
  ```bash
  dotnet tool install --global dotnet-ef --version 10.0.*
  ```
- A Riot Games **development API key** from the [Riot Developer Portal](https://developer.riotgames.com/)
  (development keys expire every 24 hours)

### Setup

```bash
# 1. Clone the repository
git clone https://github.com/Camurra-PG/LoL-Stats-Dashboard.git
cd LoL-Stats-Dashboard/src/LolStats

# 2. Store your Riot API key (never commit it!)
dotnet user-secrets set "Riot:ApiKey" "RGAPI-your-key-here"

# 3. Create the local database
dotnet ef database update

# 4. Run the application
dotnet run
```

The API is now available at `http://localhost:5248`.

- **Swagger UI:** `http://localhost:5248/swagger` – browse and try out all endpoints
- **Example requests:** `src/LolStats/LolStats.http`

---

## Project Structure

```
src/LolStats/
├── Clients/        RiotApiClient – communication with the Riot API
├── Controllers/    REST endpoints
├── Data/           LolStatsDbContext
├── Dtos/           Data Transfer Objects (Riot JSON and API responses)
├── Migrations/     EF Core database migrations
├── Models/         Entities (database tables)
├── Services/       MatchService (caching), PlayerStatsService (statistics)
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
| ✅ | **Stage 3d** | Filter by queue (Solo/Duo, Flex, …) |
| ⬜ | **Stage 4** | Frontend dashboard (HTML, CSS, JavaScript) |
| ⬜ | **Stage 5** | Charts, matchup statistics, rate-limit handling, unit tests, deployment |

✅ done · 🚧 in progress · ⬜ planned

---

## Legal

LoL Stats Dashboard isn't endorsed by Riot Games and doesn't reflect the views or opinions of Riot Games or anyone officially involved in producing or managing Riot Games properties. Riot Games, and all associated properties are trademarks or registered trademarks of Riot Games, Inc.

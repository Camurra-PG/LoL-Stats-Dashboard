# LoL Stats Dashboard

A web application that fetches League of Legends match data from the official Riot Games API, caches it in a local database and turns it into personal statistics such as winrate, KDA and performance per champion.

This is a learning project built to practice **C# / ASP.NET Core**, **object-oriented design**, **REST APIs**, **Entity Framework Core** and, later on, **HTML, CSS and JavaScript**.

> 🚧 **Work in progress.** See the [Roadmap](#roadmap) for the current status.

---

## Features

**Implemented**
- Look up a player by Riot ID (`Name#Tag`) and resolve their PUUID
- Fetch a player's most recent match IDs
- Fetch the details of a single match, reduced to the relevant fields
- Database schema for matches and participants (EF Core + SQLite)
- Cache matches in the database and only request new ones from Riot

**Planned**
- Statistics: winrate, KDA, CS per minute, performance per champion and role
- Frontend dashboard with charts

---

## Tech Stack

| Area | Technology |
|---|---|
| Backend | C#, ASP.NET Core Web API (.NET 10) |
| Database | SQLite with Entity Framework Core 10 |
| External API | [Riot Games API](https://developer.riotgames.com/) (account-v1, match-v5) |
| Frontend *(planned)* | HTML, CSS, JavaScript |
| Tools | JetBrains Rider, Git |

---

## Architecture

```
Frontend (HTML/CSS/JS)            ← planned
        │  HTTP / JSON
        ▼
Controllers   (PlayersController, MatchesController)
        │
        ▼
Services      (MatchService)      ← in progress
        │
        ├──► RiotApiClient  ──►  Riot Games API
        │
        └──► LolStatsDbContext ──► SQLite (lolstats.db)
```

- **Controllers** handle incoming HTTP requests and return HTTP responses.
- **RiotApiClient** encapsulates all communication with the Riot API (base URL, API key, endpoints).
- **DTOs** describe the JSON structure returned by Riot.
- **Entities** (`Models`) describe the database tables.
- **LolStatsDbContext** is the entry point to the database.

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/players/{gameName}/{tagLine}` | Returns the account (PUUID, name, tag) |
| `GET` | `/api/players/{gameName}/{tagLine}/matches?count=20` | Returns the most recent match IDs |
| `GET` | `/api/matches/{matchId}` | Returns the details of a single match |

Example:

```http
GET http://localhost:5248/api/players/Camurra/EUW/matches?count=5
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
Example requests can be found in `src/LolStats/LolStats.http`.

---

## Project Structure

```
src/LolStats/
├── Clients/        RiotApiClient – communication with the Riot API
├── Controllers/    REST endpoints
├── Data/           LolStatsDbContext
├── Dtos/           Data Transfer Objects (Riot JSON structure)
├── Migrations/     EF Core database migrations
├── Models/         Entities (database tables)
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
| ✅ | **Stage 2c** | Cache matches in the database *(schema done, service in progress)* |
| 🚧 | **Stage 3** | Statistics service (winrate, KDA, CS/min, per champion) |
| ⬜ | **Stage 4** | Frontend dashboard (HTML, CSS, JavaScript) |
| ⬜ | **Stage 5** | Charts, matchup statistics, rate-limit handling, unit tests |

✅ done · 🚧 in progress · ⬜ planned

---

## Legal

LoL Stats Dashboard isn't endorsed by Riot Games and doesn't reflect the views or opinions of Riot Games or anyone officially involved in producing or managing Riot Games properties. Riot Games, and all associated properties are trademarks or registered trademarks of Riot Games, Inc.

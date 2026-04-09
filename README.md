# Darts Score App

A desktop-first X01 darts scorer built with Blazor Server and SQLite. Click the SVG dartboard to register throws — the app handles scoring, bust detection, checkouts, and match history.

## Features

- **Match play** — X01 legs (301 / 501 / 701) with Straight Out or Double Out rules
- **SVG dartboard** — click any segment to register a throw; undo last throw or full turn
- **Checkout suggestions** — shows the optimal route to finish (e.g. T20, T19, D16) when in range
- **Live statistics** — 3-dart average, best turn, darts thrown, checkout %
- **Match history** — browse and delete completed matches with per-match detail view
- **Player management** — create and delete reusable player profiles
- **Data reset** — wipe all players and match history in one step

## Tech Stack

| Layer | Technology |
|---|---|
| UI | Blazor Server (.NET 8) |
| Persistence | SQLite via Dapper |
| Logging | Serilog |
| Tests | xUnit |

## Getting Started

**Prerequisites:** .NET 8 SDK

```bash
# Run the app
dotnet run --project src/Darts.Web

# Run the tests
dotnet test
```

The app starts at `https://localhost:5001` (or the port shown in the console). The SQLite database is created automatically at `src/Darts.Web/App_Data/darts-mvp.db` on first run.

## Project Structure

```
src/
  Darts.Domain          # Rules engine — throws, turns, bust logic, win detection
  Darts.Application     # Use cases and repository interfaces
  Darts.Infrastructure  # SQLite + Dapper repositories
  Darts.Web             # Blazor Server UI, SVG dartboard component

tests/
  Darts.Domain.Tests    # Domain rule tests (bust, double out, undo, ...)
  Darts.Application.Tests  # Use case tests with in-memory repositories
```

Dependencies only point inward: `Web` → `Application` / `Infrastructure` → `Domain`.

## Pages

| Route | Description |
|---|---|
| `/` | Dashboard — resume active match or start a new one |
| `/match-setup` | Configure and start a new match |
| `/match` | Active match — dartboard input, scoreboard, turn panel |
| `/history` | Completed match history |
| `/players` | Player profile management + data reset |
| `/settings` | Default starting score and out rule |

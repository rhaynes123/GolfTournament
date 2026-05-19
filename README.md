# GolfTourney

A .NET 10 + Microsoft Orleans + Blazor Server demo built to teach the **virtual actor model** through a real-time golf tournament scoring system.

> **Audience:** Experienced developers (data architects, backend engineers) who understand distributed data but haven't worked with Orleans.

---

## What this project demonstrates

| Orleans concept | Where you see it |
|---|---|
| **String-keyed grains** | `GolferGrain("RoryMcIlroy")`, `LeaderboardGrain("Pebble Beach Pro-Am")` |
| **Integer-keyed grains** | `HoleGrain(7)` — hole number is the key, no string parsing |
| **Grain-to-grain calls** | `GolferGrain` calls `LeaderboardGrain` AND `HoleGrain` directly |
| **Push-based consistency** | Leaderboard is updated on every score write — no polling, no batch jobs |
| **Grain state** | Each grain owns its state; Orleans persists it automatically |
| **Single-call API** | The REST endpoint calls one grain; Orleans coordinates the rest |

---

## Architecture

```
Browser (Blazor Server)
        │  HTTP
        ▼
GolfTourney.Api          ← REST API (one endpoint calls one grain)
        │  Orleans grain call
        ▼
GolferGrain("RoryMcIlroy")   ← updates own scorecard
        │
        ├──► LeaderboardGrain("Pebble Beach Pro-Am")   ← push standings update
        │
        └──► HoleGrain(7)                              ← push hole stats update
```

**The key insight:** The API makes **one call**. The grains coordinate the rest. This is the actor model — each grain is a small, stateful unit that knows exactly what other grains to notify.

Compare this to a traditional approach where the service layer would:
1. Write to a `scores` table
2. Run a query to recompute the leaderboard
3. Aggregate stats per hole
4. All within a transaction (or hope for eventual consistency)

With Orleans, each grain is a single-writer, in-memory actor. No locking, no transactions, no cache invalidation.

---

## Project structure

```
GolfTourney/
├── GolfTourney.AppHost/        # .NET Aspire orchestrator
├── GolfTourney.ServiceDefaults/ # Shared Aspire config (OTEL, health)
├── GolfTourney.Contracts/      # Grain interfaces + shared models
│   ├── Grains/
│   │   ├── IGolferGrain.cs     # string key — golfer name
│   │   ├── ILeaderboardGrain.cs # string key — tournament name
│   │   └── IHoleGrain.cs       # INTEGER key — hole number (1-18)
│   └── Models/
│       └── CourseData.cs       # Pebble Beach par values, static lookup
├── GolfTourney.Grains/         # Grain implementations
│   ├── GolferGrain.cs          # *** READ THIS FIRST — grain-to-grain calls
│   ├── LeaderboardGrain.cs     # Push-based standings (no polling)
│   └── HoleGrain.cs            # Integer-keyed grain, scoring distribution
├── GolfTourney.Silo/           # Orleans silo host
├── GolfTourney.Api/            # ASP.NET Core minimal API
│   └── Endpoints/
│       ├── ScoreEndpoints.cs   # POST /scores, POST /scores/simulate-round
│       └── StatsEndpoints.cs   # GET /leaderboard, /scorecard, /holes
└── GolfTourney.Dashboard/      # Blazor Server frontend
    └── Components/Pages/
        ├── Home.razor          # Live leaderboard (auto-refresh 5s)
        ├── Scorecard.razor     # Traditional front/back nine scorecard
        ├── Holes.razor         # Per-hole stats + distribution
        └── Score.razor         # Score entry + call-chain diagram
```

---

## Start the project

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (for the Aspire dashboard)

### 1 — Start the Aspire dashboard (Docker)

```bash
docker run -d \
  -p 18888:18888 \
  -p 18890:18890 \
  -e DOTNET_DASHBOARD_UNSECURED_ALLOW_ANONYMOUS=true \
  --name golf-dashboard \
  mcr.microsoft.com/dotnet/aspire-dashboard:latest
```

### 2 — Run the AppHost

```bash
cd GolfTourney.AppHost
dotnet run
```

| Service | URL |
|---|---|
| Blazor Dashboard | http://localhost:7200 |
| REST API | http://localhost:5200 |
| Aspire Dashboard | http://localhost:18888 |

---

## REST API quick reference

```http
### Simulate a full 18-hole round for all 8 golfers
POST http://localhost:5200/scores/simulate-round

### View live leaderboard
GET http://localhost:5200/leaderboard/Pebble%20Beach%20Pro-Am

### Record a single score (calls ONE grain — grain does the rest)
POST http://localhost:5200/scores
Content-Type: application/json
{ "golferName": "RoryMcIlroy", "tournament": "Pebble Beach Pro-Am", "hole": 1, "strokes": 3 }

### Golfer scorecard
GET http://localhost:5200/golfers/RoryMcIlroy/scorecard?tournament=Pebble%20Beach%20Pro-Am

### Hole statistics
GET http://localhost:5200/holes/7/stats

### Reset leaderboard
POST http://localhost:5200/leaderboard/Pebble%20Beach%20Pro-Am/reset
```

---

## The grain-to-grain pattern (start here)

Open `GolfTourney.Grains/GolferGrain.cs`. The `RecordScoreAsync` method is the core teaching example:

```csharp
public async Task RecordScoreAsync(string tournament, int hole, int strokes)
{
    // 1. Update own state (like an UPDATE on a single row)
    State.TournamentScores[tournament][hole] = strokes;
    await WriteStateAsync();

    // 2. Push to leaderboard — grain-to-grain call, string key
    await GrainFactory.GetGrain<ILeaderboardGrain>(tournament)
        .UpdateStandingAsync(this.GetPrimaryKeyString(), scoreToPar, scores.Count, totalStrokes);

    // 3. Push to hole stats — grain-to-grain call, INTEGER key
    await GrainFactory.GetGrain<IHoleGrain>((long)hole)
        .RecordScoreAsync(this.GetPrimaryKeyString(), strokes);
}
```

### Why integer keys matter

`HoleGrain` uses `IGrainWithIntegerKey`. The hole number (1–18) **is** the key — no string conversion, no parsing, no lookup table.

```csharp
// Caller (GolferGrain)
GrainFactory.GetGrain<IHoleGrain>((long)7);  // Hole 7, directly

// Inside HoleGrain
var holeNumber = (int)this.GetPrimaryKeyLong();  // → 7
```

In a database analogy: the hole number is both the primary key and the partition key. Orleans routes calls to the right grain instance automatically.

---

## Golfers in this demo

| Golfer | Key (grain identity) |
|---|---|
| Rory McIlroy | `RoryMcIlroy` |
| Scottie Scheffler | `ScottieScheffler` |
| Tiger Woods | `TigerWoods` |
| Jon Rahm | `JonRahm` |
| Justin Thomas | `JustinThomas` |
| Brooks Koepka | `BrooksKoepka` |
| Dustin Johnson | `DustinJohnson` |
| Collin Morikawa | `CollinMorikawa` |

---

## Related project

[WatcherNet](https://github.com/rhaynes123/WatcherNet) — a Buffy the Vampire Slayer-themed Orleans demo that covers grain activation, fan-out calls (`Task.WhenAll`), and singleton grains.

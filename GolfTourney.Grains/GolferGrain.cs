using GolfTourney.Contracts.Grains;
using GolfTourney.Contracts.Models;

namespace GolfTourney.Grains;

// ════════════════════════════════════════════════════════════════════════════════
// THE KEY NEW CONCEPT: GRAIN-TO-GRAIN CALLS
//
// In WatcherNet the API coordinated everything — it called multiple grains in
// parallel and each grain only knew about itself. Here, GolferGrain takes on
// coordination responsibility: after updating its own scorecard it directly
// calls ILeaderboardGrain and IHoleGrain.
//
// Why this matters for a data architect:
//   - No central orchestrator is needed. Grains are autonomous agents.
//   - The leaderboard is consistent immediately after every score — no batch job,
//     no change-data-capture pipeline, no polling interval.
//   - GrainFactory is available on every grain via the base class. Calling
//     another grain from within a grain is syntactically identical to calling
//     it from an HTTP endpoint — same interface, same routing, same guarantees.
// ════════════════════════════════════════════════════════════════════════════════
public class GolferGrain : Grain<GolferState>, IGolferGrain
{
    public async Task RecordScoreAsync(string tournament, int hole, int strokes)
    {
        // 1. Update this grain's own scorecard
        if (!State.TournamentScores.TryGetValue(tournament, out var scores))
        {
            scores = new Dictionary<int, int>();
            State.TournamentScores[tournament] = scores;
        }

        scores[hole] = strokes;
        await WriteStateAsync();

        // ── GRAIN-TO-GRAIN CALLS ────────────────────────────────────────────
        // 2. Push the updated standing to the Leaderboard grain.
        //    GrainFactory is injected into the base Grain class — no DI wiring needed.
        //    The leaderboard grain is addressed by tournament name (string key).
        var scoreToPar   = scores.Sum(kv => kv.Value - CourseData.Par[kv.Key]);
        var totalStrokes = scores.Values.Sum();

        await GrainFactory
            .GetGrain<ILeaderboardGrain>(tournament)
            .UpdateStandingAsync(this.GetPrimaryKeyString(), scoreToPar, scores.Count, totalStrokes);

        // 3. Push the score to the Hole grain.
        //    IHoleGrain uses IGrainWithIntegerKey — addressed by the hole number (long).
        //    The API only posts one score; the golfer grain fans out to both dependents.
        await GrainFactory
            .GetGrain<IHoleGrain>((long)hole)
            .RecordScoreAsync(this.GetPrimaryKeyString(), strokes);
        // ───────────────────────────────────────────────────────────────────
    }

    public Task<GolferScorecard> GetScorecardAsync(string tournament)
    {
        var scores = State.TournamentScores.GetValueOrDefault(tournament, []);
        var scoreVsPar = scores.ToDictionary(kv => kv.Key, kv => kv.Value - CourseData.Par[kv.Key]);

        return Task.FromResult(new GolferScorecard(
            this.GetPrimaryKeyString(),
            tournament,
            new Dictionary<int, int>(scores),
            scoreVsPar,
            scores.Values.Sum(),
            scoreVsPar.Values.Sum(),
            scores.Count
        ));
    }
}

[GenerateSerializer]
public class GolferState
{
    // One grain, multiple tournaments. State is a nested dictionary —
    // serialised by Orleans as a single opaque blob in the storage provider.
    [Id(0)] public Dictionary<string, Dictionary<int, int>> TournamentScores { get; set; } = new();
}

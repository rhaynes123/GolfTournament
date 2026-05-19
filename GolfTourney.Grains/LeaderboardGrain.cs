using GolfTourney.Contracts.Grains;
using GolfTourney.Contracts.Models;

namespace GolfTourney.Grains;

// The Leaderboard grain is updated exclusively by GolferGrain (grain-to-grain).
// The API never writes to it directly — it only reads.
//
// This is a push-based consistency model: the golfer pushes its current standing
// every time a score is recorded. Compare to a pull-based model where the leaderboard
// would query all golfer grains on read — that would fan out across N grains per request.
// Push-based keeps reads O(1) regardless of field size.
public class LeaderboardGrain : Grain<LeaderboardState>, ILeaderboardGrain
{
    public async Task UpdateStandingAsync(string golferName, int scoreToPar, int holesCompleted, int totalStrokes)
    {
        State.Standings[golferName] = new StandingEntry
        {
            ScoreToPar       = scoreToPar,
            HolesCompleted   = holesCompleted,
            TotalStrokes     = totalStrokes
        };
        await WriteStateAsync();
    }

    public Task<List<LeaderboardEntry>> GetStandingsAsync()
    {
        // Sort: lowest score-to-par first; ties broken by most holes completed
        var sorted = State.Standings
            .OrderBy(kv => kv.Value.ScoreToPar)
            .ThenByDescending(kv => kv.Value.HolesCompleted)
            .ToList();

        var entries = new List<LeaderboardEntry>(sorted.Count);
        for (int i = 0; i < sorted.Count; i++)
        {
            // Tied positions: if same score-to-par as the previous, reuse that position
            int pos = (i > 0 && sorted[i].Value.ScoreToPar == sorted[i - 1].Value.ScoreToPar)
                ? entries[i - 1].Position
                : i + 1;

            var s = sorted[i].Value;
            entries.Add(new LeaderboardEntry(
                Position:       pos,
                GolferName:     sorted[i].Key,
                TotalStrokes:   s.TotalStrokes,
                ScoreToPar:     s.ScoreToPar,
                HolesCompleted: s.HolesCompleted,
                ScoreDisplay:   CourseData.FormatScore(s.ScoreToPar)
            ));
        }

        return Task.FromResult(entries);
    }

    public async Task ResetAsync()
    {
        State.Standings.Clear();
        await WriteStateAsync();
    }
}

[GenerateSerializer]
public class LeaderboardState
{
    [Id(0)] public Dictionary<string, StandingEntry> Standings { get; set; } = new();
}

[GenerateSerializer]
public class StandingEntry
{
    [Id(0)] public int ScoreToPar       { get; set; }
    [Id(1)] public int HolesCompleted   { get; set; }
    [Id(2)] public int TotalStrokes     { get; set; }
}

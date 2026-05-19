using GolfTourney.Contracts.Grains;
using GolfTourney.Contracts.Models;

namespace GolfTourney.Api.Endpoints;

public static class ScoreEndpoints
{
    public static void MapScoreEndpoints(this WebApplication app)
    {
        app.MapPost("/scores", RecordScore)
            .WithName("RecordScore")
            .WithSummary("Record a score for a golfer on a specific hole");

        app.MapPost("/scores/simulate-round", SimulateRound)
            .WithName("SimulateRound")
            .WithSummary("Simulate a full 18-hole round for all golfers with realistic PGA-tour scoring");

        app.MapPost("/leaderboard/{tournament}/reset", ResetLeaderboard)
            .WithName("ResetLeaderboard")
            .WithSummary("Clear all standings for a tournament");
    }

    // Single score submission.
    // Notice: the API only calls ONE grain (GolferGrain).
    // GolferGrain handles grain-to-grain coordination — it pushes to
    // LeaderboardGrain and HoleGrain internally. The API is decoupled
    // from that coordination entirely.
    private static async Task<IResult> RecordScore(ScoreEntry entry, IGrainFactory grains)
    {
        if (entry.Hole < 1 || entry.Hole > 18)
            return Results.BadRequest("Hole must be between 1 and 18.");
        if (entry.Strokes < 1)
            return Results.BadRequest("Strokes must be at least 1.");

        var golfer = grains.GetGrain<IGolferGrain>(entry.GolferName);
        await golfer.RecordScoreAsync(entry.Tournament, entry.Hole, entry.Strokes);

        return Results.Ok(new { message = "Score recorded.", entry });
    }

    private static async Task<IResult> SimulateRound(
        string? tournament,
        IGrainFactory grains)
    {
        var tourney = tournament ?? CourseData.DefaultTournament;

        // PGA Tour field: (grain key, display name, skill tier)
        // Skill 0 = elite (~−5 to −7), 1 = very good (~−3 to −5), 2 = good (~−1 to −3)
        var field = new (string Key, int Skill)[]
        {
            ("RoryMcIlroy",       0),
            ("ScottieScheffler",  0),
            ("TigerWoods",        0),
            ("JonRahm",           1),
            ("JustinThomas",      1),
            ("BrooksKoepka",      1),
            ("DustinJohnson",     2),
            ("CollinMorikawa",    2),
        };

        // Probability weights per skill tier: [albatross, eagle, birdie, par, bogey, double, triple]
        int[][] skillWeights =
        [
            [1, 4, 32, 45, 14, 3, 1],  // elite
            [0, 2, 24, 50, 18, 5, 1],  // very good
            [0, 1, 16, 52, 22, 7, 2],  // good
        ];

        var random = new Random();

        foreach (var (key, skill) in field)
        {
            var golfer = grains.GetGrain<IGolferGrain>(key);
            for (int hole = 1; hole <= 18; hole++)
            {
                var par     = CourseData.Par[hole];
                var strokes = SimulateStrokes(random, par, skillWeights[skill]);
                await golfer.RecordScoreAsync(tourney, hole, strokes);
            }
        }

        return Results.Ok(new
        {
            message    = $"Round simulated for {field.Length} golfers on {CourseData.CourseName}.",
            tournament = tourney,
            golfers    = field.Select(f => f.Key).ToArray()
        });
    }

    private static async Task<IResult> ResetLeaderboard(string tournament, IGrainFactory grains)
    {
        await grains.GetGrain<ILeaderboardGrain>(tournament).ResetAsync();
        return Results.Ok(new { message = $"Leaderboard reset for {tournament}." });
    }

    private static int SimulateStrokes(Random random, int par, int[] weights)
    {
        int[] offsets = [-3, -2, -1, 0, 1, 2, 3];
        var total = weights.Sum();
        var r = random.Next(total);
        int cumulative = 0;
        for (int i = 0; i < weights.Length; i++)
        {
            cumulative += weights[i];
            if (r < cumulative)
                return Math.Max(1, par + offsets[i]);
        }
        return par;
    }
}

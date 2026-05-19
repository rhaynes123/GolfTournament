using GolfTourney.Contracts.Grains;
using GolfTourney.Contracts.Models;

namespace GolfTourney.Grains;

// ── INTEGER-KEYED GRAIN ───────────────────────────────────────────────────────
// Addressed by hole number (1–18). GetPrimaryKeyLong() retrieves the key.
// No string parsing, no lookup table — the key IS the hole number.
//
// Note: IGrainWithIntegerKey uses long internally. (int)this.GetPrimaryKeyLong()
// is safe here because hole numbers will never exceed int range.
// ─────────────────────────────────────────────────────────────────────────────
public class HoleGrain : Grain<HoleState>, IHoleGrain
{
    public async Task RecordScoreAsync(string golferName, int strokes)
    {
        State.GolferScores[golferName] = strokes;
        await WriteStateAsync();
    }

    public Task<HoleStats> GetStatsAsync()
    {
        var holeNumber = (int)this.GetPrimaryKeyLong();
        var par        = CourseData.Par[holeNumber];
        var allScores  = State.GolferScores.Values.ToList();

        if (allScores.Count == 0)
            return Task.FromResult(new HoleStats(holeNumber, par, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0));

        return Task.FromResult(new HoleStats(
            HoleNumber:      holeNumber,
            Par:             par,
            TimesPlayed:     allScores.Count,
            ScoringAverage:  Math.Round(allScores.Average(), 2),
            BestScore:       allScores.Min(),
            WorstScore:      allScores.Max(),
            Albatrosses:     allScores.Count(s => s - par <= -3),
            Eagles:          allScores.Count(s => s - par == -2),
            Birdies:         allScores.Count(s => s - par == -1),
            Pars:            allScores.Count(s => s - par == 0),
            Bogeys:          allScores.Count(s => s - par == 1),
            DoubleBogeys:    allScores.Count(s => s - par == 2),
            Worse:           allScores.Count(s => s - par >= 3)
        ));
    }
}

[GenerateSerializer]
public class HoleState
{
    // golfer name → strokes on this hole
    // Each score is the most recent one recorded for that golfer.
    [Id(0)] public Dictionary<string, int> GolferScores { get; set; } = new();
}

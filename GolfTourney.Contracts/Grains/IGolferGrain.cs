using GolfTourney.Contracts.Models;

namespace GolfTourney.Contracts.Grains;

// Partitioned by golfer name — "RoryMcIlroy", "TigerWoods", etc.
// Each golfer is an independent, isolated unit of state.
// Scoring Rory does not touch Tiger's grain — no shared lock, no contention.
public interface IGolferGrain : IGrainWithStringKey
{
    Task RecordScoreAsync(string tournament, int hole, int strokes);
    Task<GolferScorecard> GetScorecardAsync(string tournament);
}

using GolfTourney.Contracts.Models;

namespace GolfTourney.Contracts.Grains;

// Keyed by tournament name — one leaderboard per tournament.
// This grain is updated by GolferGrain directly (grain-to-grain call),
// not by the API. The leaderboard is always current because golfer grains
// push their standing after every score — no polling, no scheduled refresh.
public interface ILeaderboardGrain : IGrainWithStringKey
{
    Task UpdateStandingAsync(string golferName, int scoreToPar, int holesCompleted, int totalStrokes);
    Task<List<LeaderboardEntry>> GetStandingsAsync();
    Task ResetAsync();
}

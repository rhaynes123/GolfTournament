using GolfTourney.Contracts.Models;

namespace GolfTourney.Contracts.Grains;

// ── INTEGER KEY — a different grain key type ──────────────────────────────────
// IGrainWithIntegerKey uses a long as the partition key rather than a string.
// GetGrain<IHoleGrain>(7L) addresses hole 7 directly.
//
// This is natural for ordered data: holes 1-18 map directly to integer keys.
// No need to encode "hole-7" as a string — Orleans supports typed keys natively.
// ─────────────────────────────────────────────────────────────────────────────
public interface IHoleGrain : IGrainWithIntegerKey
{
    Task RecordScoreAsync(string golferName, int strokes);
    Task<HoleStats> GetStatsAsync();
}

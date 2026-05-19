namespace GolfTourney.Contracts.Models;

[GenerateSerializer]
public record LeaderboardEntry(
    [property: Id(0)] int Position,
    [property: Id(1)] string GolferName,
    [property: Id(2)] int TotalStrokes,
    [property: Id(3)] int ScoreToPar,       // negative = under par (good)
    [property: Id(4)] int HolesCompleted,
    [property: Id(5)] string ScoreDisplay   // "−5", "E", "+2"
);

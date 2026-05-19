namespace GolfTourney.Contracts.Models;

[GenerateSerializer]
public record GolferScorecard(
    [property: Id(0)] string GolferName,
    [property: Id(1)] string Tournament,
    [property: Id(2)] Dictionary<int, int> Scores,       // hole → strokes
    [property: Id(3)] Dictionary<int, int> ScoreVsPar,   // hole → strokes relative to par (−1 = birdie)
    [property: Id(4)] int TotalStrokes,
    [property: Id(5)] int TotalScoreToPar,
    [property: Id(6)] int HolesCompleted
);

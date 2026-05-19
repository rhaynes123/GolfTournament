namespace GolfTourney.Contracts.Models;

[GenerateSerializer]
public record ScoreEntry(
    [property: Id(0)] string GolferName,   // e.g. "RoryMcIlroy"
    [property: Id(1)] string Tournament,   // e.g. "Pebble Beach Pro-Am"
    [property: Id(2)] int Hole,            // 1–18
    [property: Id(3)] int Strokes          // actual strokes taken
);

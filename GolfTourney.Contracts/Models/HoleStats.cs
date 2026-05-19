namespace GolfTourney.Contracts.Models;

[GenerateSerializer]
public record HoleStats(
    [property: Id(0)]  int HoleNumber,
    [property: Id(1)]  int Par,
    [property: Id(2)]  int TimesPlayed,
    [property: Id(3)]  double ScoringAverage,
    [property: Id(4)]  int BestScore,
    [property: Id(5)]  int WorstScore,
    [property: Id(6)]  int Albatrosses,    // −3 or better
    [property: Id(7)]  int Eagles,         // −2
    [property: Id(8)]  int Birdies,        // −1
    [property: Id(9)]  int Pars,           // 0
    [property: Id(10)] int Bogeys,         // +1
    [property: Id(11)] int DoubleBogeys,   // +2
    [property: Id(12)] int Worse           // +3 or more
);

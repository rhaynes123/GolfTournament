namespace GolfTourney.Dashboard.Models;

public record LeaderboardEntry(
    int Position, string GolferName, int TotalStrokes,
    int ScoreToPar, int HolesCompleted, string ScoreDisplay);

public record GolferScorecard(
    string GolferName, string Tournament,
    Dictionary<int, int> Scores, Dictionary<int, int> ScoreVsPar,
    int TotalStrokes, int TotalScoreToPar, int HolesCompleted);

public record HoleStats(
    int HoleNumber, int Par, int TimesPlayed, double ScoringAverage,
    int BestScore, int WorstScore,
    int Albatrosses, int Eagles, int Birdies, int Pars,
    int Bogeys, int DoubleBogeys, int Worse);

public record ScoreRequest(string GolferName, string Tournament, int Hole, int Strokes);

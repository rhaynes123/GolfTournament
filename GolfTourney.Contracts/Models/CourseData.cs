namespace GolfTourney.Contracts.Models;

// CourseData is a static definition — not a grain, not serialized, not persisted.
// It lives in Contracts so both the Grains and the Dashboard can reference the same par values.
// Think of it as a static lookup table / dimension table that never changes.
public static class CourseData
{
    public const string CourseName = "Pebble Beach Golf Links";
    public const string DefaultTournament = "Pebble Beach Pro-Am";

    // Par values for all 18 holes — total par 72
    public static readonly IReadOnlyDictionary<int, int> Par = new Dictionary<int, int>
    {
        [1]  = 4, [2]  = 5, [3]  = 4, [4]  = 4, [5]  = 3,
        [6]  = 5, [7]  = 3, [8]  = 4, [9]  = 4, [10] = 4,
        [11] = 4, [12] = 3, [13] = 4, [14] = 5, [15] = 4,
        [16] = 4, [17] = 3, [18] = 5
    };

    public static int TotalPar => Par.Values.Sum(); // 72

    // Golf scoring terminology relative to par
    public static string ScoreLabel(int relativeToPar) => relativeToPar switch
    {
        <= -3 => "Albatross",
        -2    => "Eagle",
        -1    => "Birdie",
        0     => "Par",
        1     => "Bogey",
        2     => "Double Bogey",
        3     => "Triple Bogey",
        _     => $"+{relativeToPar}"
    };

    // Leaderboard display: -5 → "-5", 0 → "E", +3 → "+3"
    public static string FormatScore(int scoreToPar) => scoreToPar switch
    {
        0   => "E",
        > 0 => $"+{scoreToPar}",
        _   => $"{scoreToPar}"
    };

    public static readonly string[] FrontNine = ["1", "2", "3", "4", "5", "6", "7", "8", "9"];
    public static readonly string[] BackNine  = ["10", "11", "12", "13", "14", "15", "16", "17", "18"];
}

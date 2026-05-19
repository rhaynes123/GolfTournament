using GolfTourney.Contracts.Grains;
using GolfTourney.Contracts.Models;

namespace GolfTourney.Api.Endpoints;

public static class StatsEndpoints
{
    public static void MapStatsEndpoints(this WebApplication app)
    {
        app.MapGet("/golfers/{name}/scorecard", GetScorecard)
            .WithName("GetScorecard")
            .WithSummary("Get a golfer's hole-by-hole scorecard for a tournament");

        app.MapGet("/holes/{number}/stats", GetHoleStats)
            .WithName("GetHoleStats")
            .WithSummary("Get scoring statistics for a specific hole (1-18)");

        app.MapGet("/leaderboard/{tournament}", GetLeaderboard)
            .WithName("GetLeaderboard")
            .WithSummary("Get live tournament standings");
    }

    private static async Task<IResult> GetScorecard(
        string name, string? tournament, IGrainFactory grains)
    {
        var tourney = tournament ?? CourseData.DefaultTournament;
        var grain   = grains.GetGrain<IGolferGrain>(name);
        return Results.Ok(await grain.GetScorecardAsync(tourney));
    }

    private static async Task<IResult> GetHoleStats(int number, IGrainFactory grains)
    {
        if (number < 1 || number > 18)
            return Results.BadRequest("Hole number must be between 1 and 18.");
        var grain = grains.GetGrain<IHoleGrain>((long)number);
        return Results.Ok(await grain.GetStatsAsync());
    }

    private static async Task<IResult> GetLeaderboard(string tournament, IGrainFactory grains)
    {
        var grain = grains.GetGrain<ILeaderboardGrain>(tournament);
        return Results.Ok(await grain.GetStandingsAsync());
    }
}

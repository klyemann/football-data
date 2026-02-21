namespace football_data.Models.Entities;

public sealed class LeagueSeasonSync
{
    public int Id { get; set; }
    public int LeagueId { get; set; }
    public int Season { get; set; }
    public DateTimeOffset? LastStandingsSyncUtc { get; set; }
    public DateTimeOffset? LastFixturesSyncUtc { get; set; }

    public League League { get; set; } = null!;
}


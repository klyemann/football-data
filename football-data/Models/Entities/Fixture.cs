namespace football_data.Models.Entities;

public sealed class Fixture
{
    public int Id { get; set; }
    public int ApiFixtureId { get; set; }
    public int LeagueId { get; set; }
    public int Season { get; set; }
    public DateTimeOffset DateUtc { get; set; }
    public long? Timestamp { get; set; }
    public string? Referee { get; set; }
    public string? Timezone { get; set; }
    public string? VenueName { get; set; }
    public string? VenueCity { get; set; }
    public string? StatusLong { get; set; }
    public string? StatusShort { get; set; }
    public int? ElapsedMinutes { get; set; }
    public string? Round { get; set; }
    public int HomeTeamId { get; set; }
    public string HomeTeamName { get; set; } = string.Empty;
    public string? HomeTeamLogoUrl { get; set; }
    public int AwayTeamId { get; set; }
    public string AwayTeamName { get; set; } = string.Empty;
    public string? AwayTeamLogoUrl { get; set; }
    public int? GoalsHome { get; set; }
    public int? GoalsAway { get; set; }
    public int? HalftimeHome { get; set; }
    public int? HalftimeAway { get; set; }
    public int? FulltimeHome { get; set; }
    public int? FulltimeAway { get; set; }
    public int? ExtraTimeHome { get; set; }
    public int? ExtraTimeAway { get; set; }
    public int? PenaltyHome { get; set; }
    public int? PenaltyAway { get; set; }

    public League League { get; set; } = null!;
}

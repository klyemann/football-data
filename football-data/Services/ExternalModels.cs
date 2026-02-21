namespace football_data.Services;

public sealed record ExternalLeague(
    int LeagueId,
    string Name,
    string? Type,
    string? LogoUrl,
    string? CountryName,
    string? CountryCode,
    string? CountryFlagUrl);

public sealed record ExternalStanding(
    int TeamId,
    string TeamName,
    string? TeamLogoUrl,
    int Rank,
    int Points,
    int GoalsDiff,
    string? GroupName,
    string? Form,
    string? Status,
    string? Description,
    int Played,
    int Win,
    int Draw,
    int Lose,
    int GoalsFor,
    int GoalsAgainst,
    DateTimeOffset? UpdatedAtApiUtc);

public sealed record ExternalFixture(
    int FixtureId,
    DateTimeOffset DateUtc,
    long? Timestamp,
    string? Referee,
    string? Timezone,
    string? VenueName,
    string? VenueCity,
    string? StatusLong,
    string? StatusShort,
    int? ElapsedMinutes,
    string? Round,
    int HomeTeamId,
    string HomeTeamName,
    string? HomeTeamLogoUrl,
    int AwayTeamId,
    string AwayTeamName,
    string? AwayTeamLogoUrl,
    int? GoalsHome,
    int? GoalsAway,
    int? HalftimeHome,
    int? HalftimeAway,
    int? FulltimeHome,
    int? FulltimeAway,
    int? ExtraTimeHome,
    int? ExtraTimeAway,
    int? PenaltyHome,
    int? PenaltyAway);

public sealed record SyncResult(int Inserted, int Updated);


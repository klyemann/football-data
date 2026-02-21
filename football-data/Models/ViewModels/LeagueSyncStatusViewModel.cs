namespace football_data.Models.ViewModels;

public sealed record LeagueSyncStatusViewModel(
    int ApiLeagueId,
    string LeagueName,
    int Season,
    DateTimeOffset? LastStandingsSyncUtc,
    DateTimeOffset? LastFixturesSyncUtc);


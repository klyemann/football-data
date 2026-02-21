using football_data.Data;
using football_data.Models.Entities;
using football_data.Options;
using Microsoft.EntityFrameworkCore;

namespace football_data.Services;

public sealed class DataSyncService(
    ApplicationDbContext dbContext,
    IApiFootballClient apiClient,
    ILogger<DataSyncService> logger) : IDataSyncService
{
    public async Task<SyncResult> SyncLeaguesAsync(CancellationToken cancellationToken)
    {
        var bySeason = new Dictionary<int, IReadOnlyCollection<ExternalLeague>>();
        foreach (var season in SeasonCatalog.Supported.Keys)
        {
            bySeason[season] = await apiClient.GetLeaguesAsync(season, cancellationToken);
        }

        var merged = bySeason
            .SelectMany(x => x.Value.Select(league => (x.Key, League: league)))
            .GroupBy(x => x.League.LeagueId);

        var existing = await dbContext.Leagues
            .ToDictionaryAsync(x => x.ApiLeagueId, cancellationToken);

        var inserted = 0;
        var updated = 0;

        foreach (var group in merged)
        {
            var sample = group.First().League;
            var available2024 = group.Any(x => x.Key == 2024);
            var available2025 = group.Any(x => x.Key == 2025);

            if (!existing.TryGetValue(sample.LeagueId, out var entity))
            {
                entity = new League
                {
                    ApiLeagueId = sample.LeagueId,
                };
                dbContext.Leagues.Add(entity);
                inserted++;
            }
            else
            {
                updated++;
            }

            entity.Name = sample.Name;
            entity.Type = sample.Type;
            entity.LogoUrl = sample.LogoUrl;
            entity.CountryName = sample.CountryName;
            entity.CountryCode = sample.CountryCode;
            entity.CountryFlagUrl = sample.CountryFlagUrl;
            entity.IsSeason2024Available = available2024;
            entity.IsSeason2025Available = available2025;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("League sync completed. Inserted: {Inserted}, Updated: {Updated}", inserted, updated);
        return new SyncResult(inserted, updated);
    }

    public async Task<SyncResult> SyncStandingsAsync(int leagueApiId, int season, CancellationToken cancellationToken)
    {
        if (!SeasonCatalog.IsSupported(season))
        {
            throw new ArgumentOutOfRangeException(nameof(season), "Unsupported season.");
        }

        var league = await dbContext.Leagues.SingleOrDefaultAsync(x => x.ApiLeagueId == leagueApiId, cancellationToken)
            ?? throw new InvalidOperationException($"League with API id {leagueApiId} not found locally.");

        var incoming = await apiClient.GetStandingsAsync(leagueApiId, season, cancellationToken);
        var existing = await dbContext.Standings
            .Where(x => x.LeagueId == league.Id && x.Season == season)
            .ToDictionaryAsync(x => x.TeamId, cancellationToken);

        var inserted = 0;
        var updated = 0;
        foreach (var item in incoming)
        {
            if (!existing.TryGetValue(item.TeamId, out var entity))
            {
                entity = new Standing
                {
                    LeagueId = league.Id,
                    Season = season,
                    TeamId = item.TeamId,
                };
                dbContext.Standings.Add(entity);
                inserted++;
            }
            else
            {
                updated++;
            }

            entity.TeamName = item.TeamName;
            entity.TeamLogoUrl = item.TeamLogoUrl;
            entity.Rank = item.Rank;
            entity.Points = item.Points;
            entity.GoalsDiff = item.GoalsDiff;
            entity.GroupName = item.GroupName;
            entity.Form = item.Form;
            entity.Status = item.Status;
            entity.Description = item.Description;
            entity.Played = item.Played;
            entity.Win = item.Win;
            entity.Draw = item.Draw;
            entity.Lose = item.Lose;
            entity.GoalsFor = item.GoalsFor;
            entity.GoalsAgainst = item.GoalsAgainst;
            entity.UpdatedAtApiUtc = item.UpdatedAtApiUtc;
        }

        var sync = await EnsureSyncMetadataAsync(league.Id, season, cancellationToken);
        sync.LastStandingsSyncUtc = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation(
            "Standings sync completed for league {LeagueApiId}, season {Season}. Inserted: {Inserted}, Updated: {Updated}",
            leagueApiId,
            season,
            inserted,
            updated);
        return new SyncResult(inserted, updated);
    }

    public async Task<SyncResult> SyncFixturesAsync(int leagueApiId, int season, CancellationToken cancellationToken)
    {
        if (!SeasonCatalog.IsSupported(season))
        {
            throw new ArgumentOutOfRangeException(nameof(season), "Unsupported season.");
        }

        var league = await dbContext.Leagues.SingleOrDefaultAsync(x => x.ApiLeagueId == leagueApiId, cancellationToken)
            ?? throw new InvalidOperationException($"League with API id {leagueApiId} not found locally.");

        var incoming = await apiClient.GetFixturesAsync(leagueApiId, season, cancellationToken);
        var existing = await dbContext.Fixtures
            .Where(x => x.LeagueId == league.Id && x.Season == season)
            .ToDictionaryAsync(x => x.ApiFixtureId, cancellationToken);

        var inserted = 0;
        var updated = 0;
        foreach (var item in incoming)
        {
            if (!existing.TryGetValue(item.FixtureId, out var entity))
            {
                entity = new Fixture
                {
                    LeagueId = league.Id,
                    Season = season,
                    ApiFixtureId = item.FixtureId,
                };
                dbContext.Fixtures.Add(entity);
                inserted++;
            }
            else
            {
                updated++;
            }

            entity.DateUtc = item.DateUtc;
            entity.Timestamp = item.Timestamp;
            entity.Referee = item.Referee;
            entity.Timezone = item.Timezone;
            entity.VenueName = item.VenueName;
            entity.VenueCity = item.VenueCity;
            entity.StatusLong = item.StatusLong;
            entity.StatusShort = item.StatusShort;
            entity.ElapsedMinutes = item.ElapsedMinutes;
            entity.Round = item.Round;
            entity.HomeTeamId = item.HomeTeamId;
            entity.HomeTeamName = item.HomeTeamName;
            entity.HomeTeamLogoUrl = item.HomeTeamLogoUrl;
            entity.AwayTeamId = item.AwayTeamId;
            entity.AwayTeamName = item.AwayTeamName;
            entity.AwayTeamLogoUrl = item.AwayTeamLogoUrl;
            entity.GoalsHome = item.GoalsHome;
            entity.GoalsAway = item.GoalsAway;
            entity.HalftimeHome = item.HalftimeHome;
            entity.HalftimeAway = item.HalftimeAway;
            entity.FulltimeHome = item.FulltimeHome;
            entity.FulltimeAway = item.FulltimeAway;
            entity.ExtraTimeHome = item.ExtraTimeHome;
            entity.ExtraTimeAway = item.ExtraTimeAway;
            entity.PenaltyHome = item.PenaltyHome;
            entity.PenaltyAway = item.PenaltyAway;
        }

        var sync = await EnsureSyncMetadataAsync(league.Id, season, cancellationToken);
        sync.LastFixturesSyncUtc = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation(
            "Fixtures sync completed for league {LeagueApiId}, season {Season}. Inserted: {Inserted}, Updated: {Updated}",
            leagueApiId,
            season,
            inserted,
            updated);
        return new SyncResult(inserted, updated);
    }

    private async Task<LeagueSeasonSync> EnsureSyncMetadataAsync(int leagueId, int season, CancellationToken cancellationToken)
    {
        var sync = await dbContext.LeagueSeasonSyncs.SingleOrDefaultAsync(
            x => x.LeagueId == leagueId && x.Season == season,
            cancellationToken);

        if (sync is not null)
        {
            return sync;
        }

        sync = new LeagueSeasonSync
        {
            LeagueId = leagueId,
            Season = season,
        };

        dbContext.LeagueSeasonSyncs.Add(sync);
        return sync;
    }
}

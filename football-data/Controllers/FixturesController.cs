using football_data.Data;
using football_data.Models.ViewModels;
using football_data.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace football_data.Controllers;

public sealed class FixturesController(ApplicationDbContext dbContext) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int season = 2025, int? leagueApiId = null, CancellationToken cancellationToken = default)
    {
        if (!SeasonCatalog.IsSupported(season))
        {
            season = 2025;
        }

        var syncedLeagueIds = await dbContext.LeagueSeasonSyncs
            .Where(sync => sync.LastFixturesSyncUtc != null)
            .Select(sync => sync.LeagueId)
            .ToListAsync(cancellationToken);

        if (syncedLeagueIds.Count == 0)
        {
            syncedLeagueIds = await dbContext.Fixtures
                .Select(fixture => fixture.LeagueId)
                .Distinct()
                .ToListAsync(cancellationToken);
        }

        var leagues = await dbContext.Leagues
            .Where(league => syncedLeagueIds.Contains(league.Id))
            .OrderBy(league => league.Name)
            .Select(league => new LeagueOptionViewModel(
                league.ApiLeagueId,
                $"{league.Name} ({league.CountryName ?? "N/A"})"))
            .ToListAsync(cancellationToken);

        if (leagueApiId is null && leagues.Count > 0)
        {
            leagueApiId = leagues[0].ApiLeagueId;
        }

        var isSyncedForSeason = leagueApiId.HasValue && await dbContext.LeagueSeasonSyncs
            .AnyAsync(
                sync => sync.League.ApiLeagueId == leagueApiId &&
                        sync.Season == season &&
                        sync.LastFixturesSyncUtc != null,
                cancellationToken);

        var hasRowsForSeason = leagueApiId.HasValue && await dbContext.Fixtures
            .AnyAsync(
                fixture => fixture.Season == season && fixture.League.ApiLeagueId == leagueApiId,
                cancellationToken);

        var isLoaded = isSyncedForSeason || hasRowsForSeason;

        var fixtures = await dbContext.Fixtures
            .Where(fixture =>
                fixture.Season == season &&
                fixture.League.ApiLeagueId == leagueApiId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        fixtures = fixtures
            .OrderBy(fixture => fixture.DateUtc)
            .ToList();

        var statusMessage = leagueApiId.HasValue && !isLoaded
            ? "Not loaded for the selected league and season. Please run fixtures synchronization first."
            : null;

        return View(new FixturesIndexViewModel
        {
            Season = season,
            LeagueApiId = leagueApiId,
            Leagues = leagues,
            Fixtures = fixtures,
            StatusMessage = statusMessage,
        });
    }
}

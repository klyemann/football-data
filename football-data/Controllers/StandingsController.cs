using football_data.Data;
using football_data.Models.ViewModels;
using football_data.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace football_data.Controllers;

public sealed class StandingsController(ApplicationDbContext dbContext) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int season = 2025, int? leagueApiId = null, CancellationToken cancellationToken = default)
    {
        if (!SeasonCatalog.IsSupported(season))
        {
            season = 2025;
        }

        var syncedLeagueIds = await dbContext.LeagueSeasonSyncs
            .Where(sync => sync.LastStandingsSyncUtc != null)
            .Select(sync => sync.LeagueId)
            .ToListAsync(cancellationToken);

        if (syncedLeagueIds.Count == 0)
        {
            syncedLeagueIds = await dbContext.Standings
                .Select(standing => standing.LeagueId)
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
                        sync.LastStandingsSyncUtc != null,
                cancellationToken);

        var hasRowsForSeason = leagueApiId.HasValue && await dbContext.Standings
            .AnyAsync(
                standing => standing.Season == season && standing.League.ApiLeagueId == leagueApiId,
                cancellationToken);

        var isLoaded = isSyncedForSeason || hasRowsForSeason;

        var standings = await dbContext.Standings
            .Where(standing =>
                standing.Season == season &&
                standing.League.ApiLeagueId == leagueApiId)
            .OrderBy(standing => standing.Rank)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var statusMessage = leagueApiId.HasValue && !isLoaded
            ? "Not loaded for the selected league and season. Please run standings synchronization first."
            : null;

        return View(new StandingsIndexViewModel
        {
            Season = season,
            LeagueApiId = leagueApiId,
            Leagues = leagues,
            Standings = standings,
            StatusMessage = statusMessage,
        });
    }
}

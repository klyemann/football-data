using football_data.Data;
using football_data.Models.ViewModels;
using football_data.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace football_data.Controllers;

public sealed class SyncController(ApplicationDbContext dbContext, IDataSyncService dataSyncService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var leagues = await dbContext.Leagues
            .OrderBy(x => x.Name)
            .Select(x => new LeagueOptionViewModel(x.ApiLeagueId, $"{x.Name} ({x.CountryName ?? "N/A"})"))
            .ToListAsync(cancellationToken);

        var syncStatuses = await dbContext.LeagueSeasonSyncs
            .OrderBy(x => x.League.Name)
            .ThenBy(x => x.Season)
            .Select(x => new LeagueSyncStatusViewModel(
                x.League.ApiLeagueId,
                x.League.Name,
                x.Season,
                x.LastStandingsSyncUtc,
                x.LastFixturesSyncUtc))
            .ToListAsync(cancellationToken);

        var model = new SyncIndexViewModel
        {
            Leagues = leagues,
            SyncStatuses = syncStatuses,
            Message = TempData["Message"] as string,
            IsError = (TempData["IsError"] as string) == "true",
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncLeagues(CancellationToken cancellationToken)
    {
        try
        {
            var result = await dataSyncService.SyncLeaguesAsync(cancellationToken);
            TempData["Message"] = $"Leagues synchronized. Inserted: {result.Inserted}, Updated: {result.Updated}.";
            TempData["IsError"] = "false";
        }
        catch (Exception ex)
        {
            TempData["Message"] = $"Leagues sync failed: {ex.Message}";
            TempData["IsError"] = "true";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncStandings(int leagueApiId, int season, CancellationToken cancellationToken)
    {
        try
        {
            var result = await dataSyncService.SyncStandingsAsync(leagueApiId, season, cancellationToken);
            TempData["Message"] = $"Standings synchronized. Inserted: {result.Inserted}, Updated: {result.Updated}.";
            TempData["IsError"] = "false";
        }
        catch (Exception ex)
        {
            TempData["Message"] = $"Standings sync failed: {ex.Message}";
            TempData["IsError"] = "true";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncFixtures(int leagueApiId, int season, CancellationToken cancellationToken)
    {
        try
        {
            var result = await dataSyncService.SyncFixturesAsync(leagueApiId, season, cancellationToken);
            TempData["Message"] = $"Fixtures synchronized. Inserted: {result.Inserted}, Updated: {result.Updated}.";
            TempData["IsError"] = "false";
        }
        catch (Exception ex)
        {
            TempData["Message"] = $"Fixtures sync failed: {ex.Message}";
            TempData["IsError"] = "true";
        }

        return RedirectToAction(nameof(Index));
    }
}

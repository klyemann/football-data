using football_data.Data;
using football_data.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace football_data.Controllers.Api;

[ApiController]
[Route("api/standings")]
public sealed class StandingsController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int league, [FromQuery] int season, CancellationToken cancellationToken)
    {
        if (!SeasonCatalog.IsSupported(season))
        {
            return BadRequest(new { error = "Season must be 2024 or 2025." });
        }

        var rows = await dbContext.Standings
            .Where(x => x.Season == season && x.League.ApiLeagueId == league)
            .OrderBy(x => x.Rank)
            .Select(x => new
            {
                league = x.League.ApiLeagueId,
                x.Season,
                x.TeamId,
                x.TeamName,
                x.Rank,
                x.Points,
                x.GoalsDiff,
                x.Played,
                x.Win,
                x.Draw,
                x.Lose,
                x.GoalsFor,
                x.GoalsAgainst,
                x.Form,
                x.Status,
                x.Description,
                x.UpdatedAtApiUtc,
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (rows.Count == 0)
        {
            return NotFound(new { error = "No standings found for the provided league and season." });
        }

        return Ok(rows);
    }
}


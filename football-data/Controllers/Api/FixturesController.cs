using football_data.Data;
using football_data.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace football_data.Controllers.Api;

[ApiController]
[Route("api/fixtures")]
public sealed class FixturesController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int league, [FromQuery] int season, CancellationToken cancellationToken)
    {
        if (!SeasonCatalog.IsSupported(season))
        {
            return BadRequest(new { error = "Season must be 2024 or 2025." });
        }

        var rows = await dbContext.Fixtures
            .Where(x => x.Season == season && x.League.ApiLeagueId == league)
            .Select(x => new
            {
                league = x.League.ApiLeagueId,
                x.Season,
                x.ApiFixtureId,
                x.DateUtc,
                x.Round,
                x.StatusLong,
                x.StatusShort,
                x.HomeTeamId,
                x.HomeTeamName,
                x.AwayTeamId,
                x.AwayTeamName,
                x.GoalsHome,
                x.GoalsAway,
                x.HalftimeHome,
                x.HalftimeAway,
                x.FulltimeHome,
                x.FulltimeAway,
                x.ExtraTimeHome,
                x.ExtraTimeAway,
                x.PenaltyHome,
                x.PenaltyAway,
                x.Referee,
                x.VenueName,
                x.VenueCity,
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        rows = rows
            .OrderBy(x => x.DateUtc)
            .ToList();

        if (rows.Count == 0)
        {
            return NotFound(new { error = "No fixtures found for the provided league and season." });
        }

        return Ok(rows);
    }
}

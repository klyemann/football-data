namespace football_data.Services;

public interface IApiFootballClient
{
    Task<IReadOnlyCollection<ExternalLeague>> GetLeaguesAsync(int season, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<ExternalStanding>> GetStandingsAsync(int leagueId, int season, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<ExternalFixture>> GetFixturesAsync(int leagueId, int season, CancellationToken cancellationToken);
}


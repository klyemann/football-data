namespace football_data.Services;

public interface IDataSyncService
{
    Task<SyncResult> SyncLeaguesAsync(CancellationToken cancellationToken);
    Task<SyncResult> SyncStandingsAsync(int leagueApiId, int season, CancellationToken cancellationToken);
    Task<SyncResult> SyncFixturesAsync(int leagueApiId, int season, CancellationToken cancellationToken);
}


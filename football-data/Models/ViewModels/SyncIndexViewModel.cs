using football_data.Options;

namespace football_data.Models.ViewModels;

public sealed class SyncIndexViewModel
{
    public IReadOnlyCollection<LeagueOptionViewModel> Leagues { get; init; } = [];
    public IReadOnlyCollection<LeagueSyncStatusViewModel> SyncStatuses { get; init; } = [];
    public IReadOnlyDictionary<int, string> Seasons { get; init; } = SeasonCatalog.Supported;
    public string? Message { get; init; }
    public bool IsError { get; init; }
}

using football_data.Models.Entities;
using football_data.Options;

namespace football_data.Models.ViewModels;

public sealed class StandingsIndexViewModel
{
    public int Season { get; init; } = 2025;
    public int? LeagueApiId { get; init; }
    public IReadOnlyDictionary<int, string> Seasons { get; init; } = SeasonCatalog.Supported;
    public IReadOnlyCollection<LeagueOptionViewModel> Leagues { get; init; } = [];
    public IReadOnlyCollection<Standing> Standings { get; init; } = [];
    public string? StatusMessage { get; init; }
}

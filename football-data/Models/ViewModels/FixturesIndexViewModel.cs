using football_data.Models.Entities;
using football_data.Options;

namespace football_data.Models.ViewModels;

public sealed class FixturesIndexViewModel
{
    public int Season { get; init; } = 2025;
    public int? LeagueApiId { get; init; }
    public IReadOnlyDictionary<int, string> Seasons { get; init; } = SeasonCatalog.Supported;
    public IReadOnlyCollection<LeagueOptionViewModel> Leagues { get; init; } = [];
    public IReadOnlyCollection<Fixture> Fixtures { get; init; } = [];
    public string? StatusMessage { get; init; }
}

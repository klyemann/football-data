namespace football_data.Models.Entities;

public sealed class League
{
    public int Id { get; set; }
    public int ApiLeagueId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Type { get; set; }
    public string? LogoUrl { get; set; }
    public string? CountryName { get; set; }
    public string? CountryCode { get; set; }
    public string? CountryFlagUrl { get; set; }
    public bool IsSeason2024Available { get; set; }
    public bool IsSeason2025Available { get; set; }

    public ICollection<LeagueSeasonSync> SeasonSyncs { get; set; } = new List<LeagueSeasonSync>();
    public ICollection<Standing> Standings { get; set; } = new List<Standing>();
    public ICollection<Fixture> Fixtures { get; set; } = new List<Fixture>();
}


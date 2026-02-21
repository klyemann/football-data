using System.ComponentModel.DataAnnotations;

namespace football_data.Options;

public sealed class ApiFootballOptions
{
    public const string SectionName = "ApiFootball";

    [Required]
    public string BaseUrl { get; set; } = "https://v3.football.api-sports.io/";

    [Required]
    public string ApiKey { get; set; } = string.Empty;

    [Range(5, 120)]
    public int TimeoutSeconds { get; set; } = 30;
}


namespace football_data.Options;

public static class SeasonCatalog
{
    public static readonly IReadOnlyDictionary<int, string> Supported = new Dictionary<int, string>
    {
        [2024] = "2024/2025",
        [2025] = "2025/2026",
    };

    public static bool IsSupported(int season) => Supported.ContainsKey(season);
}


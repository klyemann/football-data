using System.Text.Json;

namespace football_data.Services;

public sealed class ApiFootballClient(HttpClient httpClient) : IApiFootballClient
{
    public async Task<IReadOnlyCollection<ExternalLeague>> GetLeaguesAsync(
        int season,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync($"leagues?season={season}", cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var responseNode = document.RootElement.GetProperty("response");

        var leagues = new List<ExternalLeague>();
        foreach (var item in responseNode.EnumerateArray())
        {
            var league = item.GetProperty("league");
            var country = item.GetProperty("country");

            leagues.Add(new ExternalLeague(
                league.GetProperty("id").GetInt32(),
                league.GetProperty("name").GetString() ?? string.Empty,
                league.TryGetProperty("type", out var typeNode) ? typeNode.GetString() : null,
                league.TryGetProperty("logo", out var logoNode) ? logoNode.GetString() : null,
                country.TryGetProperty("name", out var countryNameNode) ? countryNameNode.GetString() : null,
                country.TryGetProperty("code", out var countryCodeNode) ? countryCodeNode.GetString() : null,
                country.TryGetProperty("flag", out var countryFlagNode) ? countryFlagNode.GetString() : null));
        }

        return leagues;
    }

    public async Task<IReadOnlyCollection<ExternalStanding>> GetStandingsAsync(
        int leagueId,
        int season,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(
            $"standings?league={leagueId}&season={season}",
            cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var responseNode = document.RootElement.GetProperty("response");

        var standings = new List<ExternalStanding>();

        foreach (var leagueItem in responseNode.EnumerateArray())
        {
            if (!leagueItem.TryGetProperty("league", out var leagueNode) ||
                !leagueNode.TryGetProperty("standings", out var standingsNode))
            {
                continue;
            }

            foreach (var group in standingsNode.EnumerateArray())
            {
                foreach (var row in group.EnumerateArray())
                {
                    var teamNode = row.GetProperty("team");
                    var allNode = row.GetProperty("all");
                    var goalsNode = allNode.GetProperty("goals");

                    DateTimeOffset? updatedAt = null;
                    if (row.TryGetProperty("update", out var updateNode) &&
                        DateTimeOffset.TryParse(updateNode.GetString(), out var parsedUpdatedAt))
                    {
                        updatedAt = parsedUpdatedAt;
                    }

                    standings.Add(new ExternalStanding(
                        teamNode.GetProperty("id").GetInt32(),
                        teamNode.GetProperty("name").GetString() ?? string.Empty,
                        teamNode.TryGetProperty("logo", out var teamLogoNode) ? teamLogoNode.GetString() : null,
                        row.TryGetProperty("rank", out var rankNode) ? rankNode.GetInt32() : 0,
                        row.TryGetProperty("points", out var pointsNode) ? pointsNode.GetInt32() : 0,
                        row.TryGetProperty("goalsDiff", out var goalsDiffNode) ? goalsDiffNode.GetInt32() : 0,
                        row.TryGetProperty("group", out var groupNode) ? groupNode.GetString() : null,
                        row.TryGetProperty("form", out var formNode) ? formNode.GetString() : null,
                        row.TryGetProperty("status", out var statusNode) ? statusNode.GetString() : null,
                        row.TryGetProperty("description", out var descriptionNode) ? descriptionNode.GetString() : null,
                        allNode.TryGetProperty("played", out var playedNode) ? playedNode.GetInt32() : 0,
                        allNode.TryGetProperty("win", out var winNode) ? winNode.GetInt32() : 0,
                        allNode.TryGetProperty("draw", out var drawNode) ? drawNode.GetInt32() : 0,
                        allNode.TryGetProperty("lose", out var loseNode) ? loseNode.GetInt32() : 0,
                        goalsNode.TryGetProperty("for", out var goalsForNode) ? goalsForNode.GetInt32() : 0,
                        goalsNode.TryGetProperty("against", out var goalsAgainstNode) ? goalsAgainstNode.GetInt32() : 0,
                        updatedAt));
                }
            }
        }

        return standings;
    }

    public async Task<IReadOnlyCollection<ExternalFixture>> GetFixturesAsync(
        int leagueId,
        int season,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(
            $"fixtures?league={leagueId}&season={season}",
            cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var responseNode = document.RootElement.GetProperty("response");

        var fixtures = new List<ExternalFixture>();
        foreach (var item in responseNode.EnumerateArray())
        {
            var fixtureNode = item.GetProperty("fixture");
            var leagueNode = item.GetProperty("league");
            var teamsNode = item.GetProperty("teams");
            var goalsNode = item.GetProperty("goals");
            var scoreNode = item.GetProperty("score");

            var homeNode = teamsNode.GetProperty("home");
            var awayNode = teamsNode.GetProperty("away");
            var venueNode = fixtureNode.TryGetProperty("venue", out var venue) ? venue : default;
            var statusNode = fixtureNode.TryGetProperty("status", out var status) ? status : default;
            var halftimeNode = scoreNode.TryGetProperty("halftime", out var halftime) ? halftime : default;
            var fulltimeNode = scoreNode.TryGetProperty("fulltime", out var fulltime) ? fulltime : default;
            var extraTimeNode = scoreNode.TryGetProperty("extratime", out var extraTime) ? extraTime : default;
            var penaltyNode = scoreNode.TryGetProperty("penalty", out var penalty) ? penalty : default;

            fixtures.Add(new ExternalFixture(
                fixtureNode.GetProperty("id").GetInt32(),
                DateTimeOffset.Parse(fixtureNode.GetProperty("date").GetString() ?? DateTimeOffset.UtcNow.ToString("O")),
                fixtureNode.TryGetProperty("timestamp", out var timestampNode) ? timestampNode.GetInt64() : null,
                fixtureNode.TryGetProperty("referee", out var refereeNode) ? refereeNode.GetString() : null,
                fixtureNode.TryGetProperty("timezone", out var timezoneNode) ? timezoneNode.GetString() : null,
                venueNode.TryGetProperty("name", out var venueNameNode) ? venueNameNode.GetString() : null,
                venueNode.TryGetProperty("city", out var venueCityNode) ? venueCityNode.GetString() : null,
                statusNode.TryGetProperty("long", out var statusLongNode) ? statusLongNode.GetString() : null,
                statusNode.TryGetProperty("short", out var statusShortNode) ? statusShortNode.GetString() : null,
                statusNode.TryGetProperty("elapsed", out var elapsedNode) && elapsedNode.ValueKind != JsonValueKind.Null
                    ? elapsedNode.GetInt32()
                    : null,
                leagueNode.TryGetProperty("round", out var roundNode) ? roundNode.GetString() : null,
                homeNode.TryGetProperty("id", out var homeIdNode) ? homeIdNode.GetInt32() : 0,
                homeNode.TryGetProperty("name", out var homeNameNode) ? homeNameNode.GetString() ?? string.Empty : string.Empty,
                homeNode.TryGetProperty("logo", out var homeLogoNode) ? homeLogoNode.GetString() : null,
                awayNode.TryGetProperty("id", out var awayIdNode) ? awayIdNode.GetInt32() : 0,
                awayNode.TryGetProperty("name", out var awayNameNode) ? awayNameNode.GetString() ?? string.Empty : string.Empty,
                awayNode.TryGetProperty("logo", out var awayLogoNode) ? awayLogoNode.GetString() : null,
                goalsNode.TryGetProperty("home", out var goalsHomeNode) && goalsHomeNode.ValueKind != JsonValueKind.Null
                    ? goalsHomeNode.GetInt32()
                    : null,
                goalsNode.TryGetProperty("away", out var goalsAwayNode) && goalsAwayNode.ValueKind != JsonValueKind.Null
                    ? goalsAwayNode.GetInt32()
                    : null,
                halftimeNode.TryGetProperty("home", out var halftimeHomeNode) && halftimeHomeNode.ValueKind != JsonValueKind.Null
                    ? halftimeHomeNode.GetInt32()
                    : null,
                halftimeNode.TryGetProperty("away", out var halftimeAwayNode) && halftimeAwayNode.ValueKind != JsonValueKind.Null
                    ? halftimeAwayNode.GetInt32()
                    : null,
                fulltimeNode.TryGetProperty("home", out var fulltimeHomeNode) && fulltimeHomeNode.ValueKind != JsonValueKind.Null
                    ? fulltimeHomeNode.GetInt32()
                    : null,
                fulltimeNode.TryGetProperty("away", out var fulltimeAwayNode) && fulltimeAwayNode.ValueKind != JsonValueKind.Null
                    ? fulltimeAwayNode.GetInt32()
                    : null,
                extraTimeNode.TryGetProperty("home", out var extraHomeNode) && extraHomeNode.ValueKind != JsonValueKind.Null
                    ? extraHomeNode.GetInt32()
                    : null,
                extraTimeNode.TryGetProperty("away", out var extraAwayNode) && extraAwayNode.ValueKind != JsonValueKind.Null
                    ? extraAwayNode.GetInt32()
                    : null,
                penaltyNode.TryGetProperty("home", out var penaltyHomeNode) && penaltyHomeNode.ValueKind != JsonValueKind.Null
                    ? penaltyHomeNode.GetInt32()
                    : null,
                penaltyNode.TryGetProperty("away", out var penaltyAwayNode) && penaltyAwayNode.ValueKind != JsonValueKind.Null
                    ? penaltyAwayNode.GetInt32()
                    : null));
        }

        return fixtures;
    }
}

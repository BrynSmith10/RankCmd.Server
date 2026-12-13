using System.Text.Json.Serialization;

namespace RankCmd.Server.Riot.LeagueOfLegends.Dtos;

/// <summary>
/// One ranked queue from Riot league-v4: GET lol/league/v4/entries/by-puuid/{encryptedPUUID}
/// Riot returns one entry per ranked queue the player has played this season, and none for unranked queues.
/// </summary>
public record LeagueEntryDto
{
    [JsonPropertyName("leagueId")]
    public string? LeagueId { get; init; }

    [JsonPropertyName("puuid")]
    public string? Puuid { get; init; }

    /// <summary>"RANKED_SOLO_5x5" or "RANKED_FLEX_SR".</summary>
    [JsonPropertyName("queueType")]
    public string QueueType { get; init; } = "";

    /// <summary>"IRON" through "CHALLENGER".</summary>
    [JsonPropertyName("tier")]
    public string Tier { get; init; } = "";

    /// <summary>Division within the tier: "I" to "IV". Master and above are always "I".</summary>
    [JsonPropertyName("rank")]
    public string Rank { get; init; } = "";

    [JsonPropertyName("leaguePoints")]
    public int LeaguePoints { get; init; }

    [JsonPropertyName("wins")]
    public int Wins { get; init; }

    [JsonPropertyName("losses")]
    public int Losses { get; init; }

    [JsonPropertyName("hotStreak")]
    public bool HotStreak { get; init; }

    [JsonPropertyName("veteran")]
    public bool Veteran { get; init; }

    [JsonPropertyName("freshBlood")]
    public bool FreshBlood { get; init; }

    [JsonPropertyName("inactive")]
    public bool Inactive { get; init; }

    /// <summary>Only present while the player is in a promotion series.</summary>
    [JsonPropertyName("miniSeries")]
    public MiniSeriesDto? MiniSeries { get; init; }

    /// <summary>
    /// "Gold II 45 LP". Master, Grandmaster and Challenger have no divisions, so they show as "Master 230 LP".
    /// </summary>
    public string ToDisplayString()
    {
        var tier = Tier.Length == 0 ? "" : char.ToUpperInvariant(Tier[0]) + Tier[1..].ToLowerInvariant();
        var hasDivisions = Tier is not ("MASTER" or "GRANDMASTER" or "CHALLENGER");
        return hasDivisions ? $"{tier} {Rank} {LeaguePoints} LP" : $"{tier} {LeaguePoints} LP";
    }
}

public record MiniSeriesDto
{
    [JsonPropertyName("losses")]
    public int Losses { get; init; }

    /// <summary>One character per game: "W", "L", or "N" (not played yet).</summary>
    [JsonPropertyName("progress")]
    public string? Progress { get; init; }

    [JsonPropertyName("target")]
    public int Target { get; init; }

    [JsonPropertyName("wins")]
    public int Wins { get; init; }
}

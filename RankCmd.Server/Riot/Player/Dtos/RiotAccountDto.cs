using System.Text.Json.Serialization;

namespace RankCmd.Server.Riot.Player.Dtos;

/// <summary>
/// Response from Riot account-v1: GET riot/account/v1/accounts/by-riot-id/{gameName}/{tagLine}
/// </summary>
public record RiotAccountDto
{
    /// <summary>
    /// Encrypted PUUID (78 characters). Every other Riot API looks players up by this.
    /// It's encrypted per API key, so don't store it long-term or send it to the site.
    /// </summary>
    [JsonPropertyName("puuid")]
    public required string Puuid { get; init; }

    /// <summary>Riot's spelling of the name. Riot can leave it out.</summary>
    [JsonPropertyName("gameName")]
    public string? GameName { get; init; }

    /// <summary>Riot's spelling of the tag. Riot can leave it out.</summary>
    [JsonPropertyName("tagLine")]
    public string? TagLine { get; init; }
}

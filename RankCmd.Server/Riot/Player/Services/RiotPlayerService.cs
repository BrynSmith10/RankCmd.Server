using System.Net;
using System.Text.Json;
using RankCmd.Server.Riot.Player.Dtos;

namespace RankCmd.Server.Riot.Player.Services;

public class RiotPlayerService(HttpClient httpClient, ILogger<RiotPlayerService> logger) : IRiotPlayerService
{
    public async Task<RiotAccountDto?> GetAccountAsync(
        string gameName, string tagLine, CancellationToken cancellationToken = default)
    {
        // Riot IDs can contain spaces and non-ASCII characters, so escape both parts.
        var path = "riot/account/v1/accounts/by-riot-id/" +
                   $"{Uri.EscapeDataString(gameName.Trim())}/{Uri.EscapeDataString(tagLine.Trim())}";

        using var response = await httpClient.GetAsync(path, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        if (!response.IsSuccessStatusCode)
        {
            // 401/403 almost always means the API key is missing or expired (dev keys last 24 hours).
            logger.LogWarning(
                "Riot returned {StatusCode} for Riot ID {GameName}#{TagLine}",
                (int)response.StatusCode, gameName, tagLine);
            response.EnsureSuccessStatusCode();
        }

        return await response.Content.ReadFromJsonAsync<RiotAccountDto>(cancellationToken)
               ?? throw new JsonException("Riot returned an empty account.");
    }
}

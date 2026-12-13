using RankCmd.Server.Riot.Player.Dtos;

namespace RankCmd.Server.Riot.Player.Services;

public interface IRiotPlayerService
{
    /// <summary>
    /// Looks up a Riot account by Riot ID (<paramref name="gameName"/>#<paramref name="tagLine"/>).
    /// Returns null if no such account exists. Other Riot features use this to get the player's PUUID.
    /// </summary>
    /// <exception cref="HttpRequestException">Riot returned an unexpected status or couldn't be reached.</exception>
    /// <exception cref="System.Text.Json.JsonException">Riot returned a body that isn't a valid account.</exception>
    Task<RiotAccountDto?> GetAccountAsync(string gameName, string tagLine, CancellationToken cancellationToken = default);
}

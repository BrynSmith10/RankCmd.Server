using RankCmd.Server.Riot.LeagueOfLegends.Dtos;

namespace RankCmd.Server.Riot.LeagueOfLegends.Services;

public interface ILeagueOfLegendsService
{
    /// <summary>
    /// Gets the <paramref name="queue"/> rank on <paramref name="region"/> for the Riot ID
    /// <paramref name="gameName"/>#<paramref name="tagLine"/>.
    /// </summary>
    /// <exception cref="HttpRequestException">Riot returned an unexpected status or couldn't be reached.</exception>
    /// <exception cref="System.Text.Json.JsonException">Riot returned a body that isn't valid JSON for the response.</exception>
    Task<LeagueRankResult> GetRankAsync(
        string gameName, string tagLine, LeagueRegion region, LeagueQueue queue,
        CancellationToken cancellationToken = default);
}

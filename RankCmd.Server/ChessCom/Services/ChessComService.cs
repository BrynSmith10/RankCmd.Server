using System.Net;
using RankCmd.Server.ChessCom.Dtos;

namespace RankCmd.Server.ChessCom.Services;

public class ChessComService(HttpClient httpClient, ILogger<ChessComService> logger) : IChessComService
{
    public async Task<bool> CheckPlayerAsync(string username, CancellationToken cancellationToken = default)
    {
        // GET player/{username}/stats: 200 -> exists, 404 -> doesn't exist, anything else -> log and throw.
        // Only the status code matters here, so don't wait for (or buffer) the body.
        using var response = await httpClient.GetAsync(
            StatsPath(username), HttpCompletionOption.ResponseHeadersRead, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;

        EnsureSuccess(response, username);
        return true;
    }

    public async Task<ChessComRankResult> GetRankAsync(
        string username, ChessRankType rankType, bool peak, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(rankType))
            throw new ArgumentOutOfRangeException(nameof(rankType), rankType, "Unknown rank type.");

        var stats = await GetPlayerStatsAsync(username, cancellationToken);
        if (stats is null)
            return new ChessComRankResult(ChessComRankStatus.PlayerNotFound);

        // Chess.com leaves out game types the player has never played, and can leave out "best" or "last"
        // inside one, so any of these can be missing. Never fall back from peak to current (or the other way):
        // answering "peak" with the current rating would be wrong, so report it as not rated instead.
        var gameStats = stats.For(rankType);
        var name = username.Trim();

        if (peak && gameStats?.Best is { } best)
        {
            return Found(new ChessComRankDto
            {
                Username = name,
                RankType = rankType,
                Peak = true,
                Rating = best.Rating,
                Date = best.DateUtc,
                Game = best.Game
            });
        }

        if (!peak && gameStats?.Last is { } last)
        {
            return Found(new ChessComRankDto
            {
                Username = name,
                RankType = rankType,
                Peak = false,
                Rating = last.Rating,
                Date = last.DateUtc
            });
        }

        return new ChessComRankResult(ChessComRankStatus.NotRated);

        static ChessComRankResult Found(ChessComRankDto rank) => new(ChessComRankStatus.Found, rank);
    }

    /// <summary>GET player/{username}/stats. Returns null if the player doesn't exist.</summary>
    private async Task<ChessComPlayerStatsDto?> GetPlayerStatsAsync(string username, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(StatsPath(username), cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        EnsureSuccess(response, username);

        // A literal "null" body would deserialize to null; treat it as "exists, but no ratings" rather than
        // "doesn't exist", since the 200 already told us the account is there.
        return await response.Content.ReadFromJsonAsync<ChessComPlayerStatsDto>(cancellationToken)
               ?? new ChessComPlayerStatsDto();
    }

    private static string StatsPath(string username) =>
        $"player/{Uri.EscapeDataString(username.Trim().ToLowerInvariant())}/stats";

    /// <summary>Logs and throws <see cref="HttpRequestException"/> for any non-success status (429, 5xx, ...).</summary>
    private void EnsureSuccess(HttpResponseMessage response, string username)
    {
        if (response.IsSuccessStatusCode)
            return;

        logger.LogWarning(
            "Chess.com returned {StatusCode} for player {Username}",
            (int)response.StatusCode, username);
        response.EnsureSuccessStatusCode();
    }
}

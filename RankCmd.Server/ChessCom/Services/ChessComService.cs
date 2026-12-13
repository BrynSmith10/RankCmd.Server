using System.Net;

namespace RankCmd.Server.ChessCom.Services;

public class ChessComService(HttpClient httpClient, ILogger<ChessComService> logger) : IChessComService
{
    public async Task<bool> CheckPlayerAsync(string username, CancellationToken cancellationToken = default)
    {
        // GET player/{username}/stats: 200 -> exists, 404 -> doesn't exist, anything else -> log and throw.
        // Only the status code matters here, so don't wait for (or buffer) the body.
        var path = $"player/{Uri.EscapeDataString(username.Trim().ToLowerInvariant())}/stats";
        using var response = await httpClient.GetAsync(path, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

        if (response.IsSuccessStatusCode)
            return true;

        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;

        logger.LogWarning(
            "Chess.com returned {StatusCode} when checking player {Username}",
            (int)response.StatusCode, username);
        response.EnsureSuccessStatusCode(); // throws HttpRequestException
        return false; // unreachable
    }
}

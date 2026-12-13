namespace RankCmd.Server.ChessCom.Services;

public class ChessComService(HttpClient httpClient, ILogger<ChessComService> logger) : IChessComService
{
    public Task<bool> CheckPlayerAsync(string username, CancellationToken cancellationToken = default)
    {
        // TODO: Call GET player/{username} on the Chess.com API.
        //       200 -> true, 404 -> false, anything else -> log and throw.
        logger.LogDebug("CheckPlayerAsync called for {Username} (placeholder, not calling Chess.com yet)", username);
        _ = httpClient;

        return Task.FromResult(true);
    }
}

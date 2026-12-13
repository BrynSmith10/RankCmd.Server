using RankCmd.Server.ChessCom.Dtos;

namespace RankCmd.Server.ChessCom.Services;

public interface IChessComService
{
    /// <summary>Returns true if a Chess.com account exists for <paramref name="username"/>.</summary>
    Task<bool> CheckPlayerAsync(string username, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the player's <paramref name="rankType"/> rating: their current rating, or their best-ever rating when
    /// <paramref name="peak"/> is true.
    /// </summary>
    /// <exception cref="HttpRequestException">Chess.com returned an unexpected status or couldn't be reached.</exception>
    /// <exception cref="System.Text.Json.JsonException">Chess.com returned a body that isn't valid stats JSON.</exception>
    Task<ChessComRankResult> GetRankAsync(
        string username, ChessRankType rankType, bool peak, CancellationToken cancellationToken = default);
}

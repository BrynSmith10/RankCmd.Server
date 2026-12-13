namespace RankCmd.Server.ChessCom.Services;

public interface IChessComService
{
    /// <summary>Returns true if a Chess.com account exists for <paramref name="username"/>.</summary>
    Task<bool> CheckPlayerAsync(string username, CancellationToken cancellationToken = default);
}

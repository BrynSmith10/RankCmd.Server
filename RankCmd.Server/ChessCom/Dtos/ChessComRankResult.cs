namespace RankCmd.Server.ChessCom.Dtos;

public enum ChessComRankStatus
{
    /// <summary>The rating was found; <see cref="ChessComRankResult.Rating"/> is set.</summary>
    Found,

    /// <summary>Chess.com has no account with that username.</summary>
    PlayerNotFound,

    /// <summary>The account exists but has no rating of the requested kind for that game type.</summary>
    NotRated
}

/// <summary>
/// Result of <c>IChessComService.GetRankAsync</c>. <see cref="Rating"/> is set only when <see cref="Status"/> is Found:
/// the player's current rating (Chess.com's <c>last</c>), or their best-ever rating (<c>best</c>) when peak was asked for.
/// </summary>
public record ChessComRankResult(ChessComRankStatus Status, int? Rating = null);

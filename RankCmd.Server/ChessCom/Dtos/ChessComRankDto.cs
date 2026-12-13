using System.Text.Json.Serialization;

namespace RankCmd.Server.ChessCom.Dtos;

/// <summary>
/// What our API returns for GET v1/chesscom/{username}/{rankType}.
/// Built from the matching <see cref="ChessComGameTypeStatsDto"/>: <c>last</c> for the current rating, <c>best</c> for the peak.
/// </summary>
public record ChessComRankDto
{
    public required string Username { get; init; }

    public required ChessRankType RankType { get; init; }

    /// <summary>True if <see cref="Rating"/> is the player's best-ever rating, false if it's their current one.</summary>
    public required bool Peak { get; init; }

    public required int Rating { get; init; }

    /// <summary>When the player last played (current) or reached this rating (peak).</summary>
    public required DateTimeOffset Date { get; init; }

    /// <summary>Peak only: URL of the game where the rating was reached. Left out of the JSON when null.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Game { get; init; }
}

public enum ChessComRankStatus
{
    /// <summary>The rating was found; <see cref="ChessComRankResult.Rank"/> is set.</summary>
    Found,

    /// <summary>Chess.com has no account with that username.</summary>
    PlayerNotFound,

    /// <summary>The account exists but has no rating of the requested kind for that game type.</summary>
    NotRated
}

/// <summary>Result of <c>IChessComService.GetRankAsync</c>. <see cref="Rank"/> is set only when <see cref="Status"/> is Found.</summary>
public record ChessComRankResult(ChessComRankStatus Status, ChessComRankDto? Rank = null);

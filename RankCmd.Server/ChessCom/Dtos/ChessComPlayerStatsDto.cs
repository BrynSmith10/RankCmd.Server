using System.Text.Json.Serialization;

namespace RankCmd.Server.ChessCom.Dtos;

/// <summary>
/// Response from the Chess.com public API: GET https://api.chess.com/pub/player/{username}/stats
/// Every section is optional: Chess.com leaves out game types the player has never played.
/// </summary>
public record ChessComPlayerStatsDto
{
    [JsonPropertyName("chess_daily")]
    public ChessComGameTypeStatsDto? ChessDaily { get; init; }

    [JsonPropertyName("chess_rapid")]
    public ChessComGameTypeStatsDto? ChessRapid { get; init; }

    [JsonPropertyName("chess_blitz")]
    public ChessComGameTypeStatsDto? ChessBlitz { get; init; }

    [JsonPropertyName("chess_bullet")]
    public ChessComGameTypeStatsDto? ChessBullet { get; init; }

    [JsonPropertyName("fide")]
    public int? Fide { get; init; }

    [JsonPropertyName("tactics")]
    public ChessComTacticsDto? Tactics { get; init; }

    [JsonPropertyName("puzzle_rush")]
    public ChessComPuzzleRushDto? PuzzleRush { get; init; }

    /// <summary>Picks the stats block that matches a <see cref="ChessRankType"/>.</summary>
    public ChessComGameTypeStatsDto? For(ChessRankType rankType) => rankType switch
    {
        ChessRankType.Rapid => ChessRapid,
        ChessRankType.Blitz => ChessBlitz,
        ChessRankType.Bullet => ChessBullet,
        ChessRankType.Daily => ChessDaily,
        _ => null
    };
}

public record ChessComGameTypeStatsDto
{
    [JsonPropertyName("last")]
    public ChessComLastRatingDto? Last { get; init; }

    [JsonPropertyName("best")]
    public ChessComBestRatingDto? Best { get; init; }

    [JsonPropertyName("record")]
    public ChessComRecordDto? Record { get; init; }
}

public record ChessComLastRatingDto
{
    [JsonPropertyName("rating")]
    public int Rating { get; init; }

    /// <summary>Unix timestamp in seconds.</summary>
    [JsonPropertyName("date")]
    public long Date { get; init; }

    /// <summary>Glicko rating deviation.</summary>
    [JsonPropertyName("rd")]
    public int Rd { get; init; }

    [JsonIgnore]
    public DateTimeOffset DateUtc => DateTimeOffset.FromUnixTimeSeconds(Date);
}

public record ChessComBestRatingDto
{
    [JsonPropertyName("rating")]
    public int Rating { get; init; }

    /// <summary>Unix timestamp in seconds.</summary>
    [JsonPropertyName("date")]
    public long Date { get; init; }

    /// <summary>URL of the game where this rating was reached.</summary>
    [JsonPropertyName("game")]
    public string? Game { get; init; }

    [JsonIgnore]
    public DateTimeOffset DateUtc => DateTimeOffset.FromUnixTimeSeconds(Date);
}

public record ChessComRecordDto
{
    [JsonPropertyName("win")]
    public int Win { get; init; }

    [JsonPropertyName("loss")]
    public int Loss { get; init; }

    [JsonPropertyName("draw")]
    public int Draw { get; init; }

    /// <summary>Daily only: average seconds per move.</summary>
    [JsonPropertyName("time_per_move")]
    public int? TimePerMove { get; init; }

    /// <summary>Daily only: percentage of games lost on time.</summary>
    [JsonPropertyName("timeout_percent")]
    public double? TimeoutPercent { get; init; }
}

public record ChessComTacticsDto
{
    [JsonPropertyName("highest")]
    public ChessComTimestampedRatingDto? Highest { get; init; }

    [JsonPropertyName("lowest")]
    public ChessComTimestampedRatingDto? Lowest { get; init; }
}

public record ChessComTimestampedRatingDto
{
    [JsonPropertyName("rating")]
    public int Rating { get; init; }

    /// <summary>Unix timestamp in seconds.</summary>
    [JsonPropertyName("date")]
    public long Date { get; init; }

    [JsonIgnore]
    public DateTimeOffset DateUtc => DateTimeOffset.FromUnixTimeSeconds(Date);
}

/// <summary>Empty (<c>{}</c>) when the player has never done Puzzle Rush.</summary>
public record ChessComPuzzleRushDto
{
    [JsonPropertyName("best")]
    public ChessComPuzzleRushScoreDto? Best { get; init; }
}

public record ChessComPuzzleRushScoreDto
{
    [JsonPropertyName("total_attempts")]
    public int TotalAttempts { get; init; }

    [JsonPropertyName("score")]
    public int Score { get; init; }
}

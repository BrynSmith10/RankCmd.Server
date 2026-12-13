using System.Text.Json.Serialization;

namespace RankCmd.Server.ChessCom.Dtos;

[JsonConverter(typeof(JsonStringEnumConverter<ChessRankType>))]
public enum ChessRankType
{
    Rapid,
    Blitz,
    Bullet,
    Daily
}

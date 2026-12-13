using System.Text.Json.Serialization;

namespace RankCmd.Server.Riot.LeagueOfLegends.Dtos;

[JsonConverter(typeof(JsonStringEnumConverter<LeagueQueue>))]
public enum LeagueQueue
{
    /// <summary>Ranked Solo/Duo (RANKED_SOLO_5x5).</summary>
    Solo,

    /// <summary>Ranked Flex (RANKED_FLEX_SR).</summary>
    Flex
}

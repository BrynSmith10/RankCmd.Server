using System.Text.Json.Serialization;

namespace RankCmd.Server.Riot.LeagueOfLegends.Dtos;

/// <summary>
/// The League server a player plays on. A Riot ID doesn't say which one, so the caller has to pick.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<LeagueRegion>))]
public enum LeagueRegion
{
    Na,
    Euw,
    Eune,
    Kr,
    Jp,
    Br,
    Lan,
    Las,
    Oce,
    Tr,
    Ru,
    Me,
    Sg,
    Tw,
    Vn
}

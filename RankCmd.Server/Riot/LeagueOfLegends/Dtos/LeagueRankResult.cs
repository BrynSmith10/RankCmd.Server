namespace RankCmd.Server.Riot.LeagueOfLegends.Dtos;

public enum LeagueRankStatus
{
    /// <summary>The player is ranked in that queue; <see cref="LeagueRankResult.Entry"/> is set.</summary>
    Found,

    /// <summary>No Riot account has that Riot ID.</summary>
    PlayerNotFound,

    /// <summary>The account exists but isn't ranked in that queue on that region this season.</summary>
    Unranked
}

/// <summary>
/// Result of <c>ILeagueOfLegendsService.GetRankAsync</c>. <see cref="Entry"/> is set only when <see cref="Status"/> is Found.
/// </summary>
public record LeagueRankResult(LeagueRankStatus Status, LeagueEntryDto? Entry = null);

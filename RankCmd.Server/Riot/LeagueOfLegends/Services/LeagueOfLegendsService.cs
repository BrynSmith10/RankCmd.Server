using System.Net;
using RankCmd.Server.Riot.LeagueOfLegends.Dtos;
using RankCmd.Server.Riot.Player.Services;

namespace RankCmd.Server.Riot.LeagueOfLegends.Services;

public class LeagueOfLegendsService(
    HttpClient httpClient,
    IRiotPlayerService riotPlayerService,
    ILogger<LeagueOfLegendsService> logger) : ILeagueOfLegendsService
{
    public async Task<LeagueRankResult> GetRankAsync(
        string gameName, string tagLine, LeagueRegion region, LeagueQueue queue,
        CancellationToken cancellationToken = default)
    {
        // Check these before calling Riot, so a bad value fails fast instead of after the account lookup.
        var platform = PlatformHost(region);
        var queueType = QueueType(queue);

        // Every league-v4 call needs the PUUID, so look up the Riot account first.
        var account = await riotPlayerService.GetAccountAsync(gameName, tagLine, cancellationToken);
        if (account is null)
            return new LeagueRankResult(LeagueRankStatus.PlayerNotFound);

        var entries = await GetEntriesAsync(platform, account.Puuid, cancellationToken);
        var entry = entries.FirstOrDefault(e => e.QueueType == queueType);

        return entry is null
            ? new LeagueRankResult(LeagueRankStatus.Unranked)
            : new LeagueRankResult(LeagueRankStatus.Found, entry);
    }

    /// <summary>GET lol/league/v4/entries/by-puuid/{puuid} on the player's platform. Empty if they're unranked.</summary>
    private async Task<IReadOnlyList<LeagueEntryDto>> GetEntriesAsync(
        string platform, string puuid, CancellationToken cancellationToken)
    {
        var url = $"https://{platform}.api.riotgames.com/lol/league/v4/entries/by-puuid/{Uri.EscapeDataString(puuid)}";
        using var response = await httpClient.GetAsync(url, cancellationToken);

        // Riot normally answers an unranked player with an empty list. A 404 here means the account has no League
        // data on this platform, which for a rank lookup is the same answer: unranked there.
        if (response.StatusCode == HttpStatusCode.NotFound)
            return [];

        if (!response.IsSuccessStatusCode)
        {
            // 401/403 almost always means the API key is missing or expired (dev keys last 24 hours).
            logger.LogWarning(
                "Riot league-v4 returned {StatusCode} on platform {Platform}",
                (int)response.StatusCode, platform);
            response.EnsureSuccessStatusCode();
        }

        return await response.Content.ReadFromJsonAsync<List<LeagueEntryDto>>(cancellationToken) ?? [];
    }

    /// <summary>The platform routing value for league-v4, e.g. "na1" in https://na1.api.riotgames.com.</summary>
    private static string PlatformHost(LeagueRegion region) => region switch
    {
        LeagueRegion.Na => "na1",
        LeagueRegion.Euw => "euw1",
        LeagueRegion.Eune => "eun1",
        LeagueRegion.Kr => "kr",
        LeagueRegion.Jp => "jp1",
        LeagueRegion.Br => "br1",
        LeagueRegion.Lan => "la1",
        LeagueRegion.Las => "la2",
        LeagueRegion.Oce => "oc1",
        LeagueRegion.Tr => "tr1",
        LeagueRegion.Ru => "ru",
        LeagueRegion.Me => "me1",
        LeagueRegion.Sg => "sg2",
        LeagueRegion.Tw => "tw2",
        LeagueRegion.Vn => "vn2",
        _ => throw new ArgumentOutOfRangeException(nameof(region), region, "Unknown region.")
    };

    private static string QueueType(LeagueQueue queue) => queue switch
    {
        LeagueQueue.Solo => "RANKED_SOLO_5x5",
        LeagueQueue.Flex => "RANKED_FLEX_SR",
        _ => throw new ArgumentOutOfRangeException(nameof(queue), queue, "Unknown queue.")
    };
}

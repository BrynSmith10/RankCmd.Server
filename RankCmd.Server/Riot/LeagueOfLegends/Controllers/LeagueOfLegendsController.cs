using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RankCmd.Server.Riot.LeagueOfLegends.Dtos;
using RankCmd.Server.Riot.LeagueOfLegends.Services;

namespace RankCmd.Server.Riot.LeagueOfLegends.Controllers;

[ApiController]
[Route("v1/lol/{region}/{gameName}/{tagLine}")]
public class LeagueOfLegendsController(ILeagueOfLegendsService leagueOfLegendsService) : ControllerBase
{
    // GET v1/lol/{region}/{gameName}/{tagLine}/{queue}   ->  "Gold II 45 LP"
    // region: na | euw | eune | kr | jp | br | lan | las | oce | tr | ru | me | sg | tw | vn (case-insensitive)
    // queue:  solo | flex (case-insensitive)
    [HttpGet("{queue}")]
    public async Task<IActionResult> GetRank(
        LeagueRegion region, string gameName, string tagLine, LeagueQueue queue,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(gameName) || string.IsNullOrWhiteSpace(tagLine))
            return BadRequest("Game name and tag line are required.");

        try
        {
            var result = await leagueOfLegendsService.GetRankAsync(gameName, tagLine, region, queue, cancellationToken);
            return result.Status switch
            {
                LeagueRankStatus.Found => Ok(result.Entry!.ToDisplayString()),
                LeagueRankStatus.PlayerNotFound => Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Player not found.",
                    detail: $"There's no Riot account named '{gameName}#{tagLine}'."),
                _ => Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Unranked.",
                    detail: $"{gameName}#{tagLine} is unranked in {QueueName(queue)} on {region.ToString().ToUpperInvariant()}.")
            };
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            // Riot answered with an unexpected status (401, 429, 5xx, ...), couldn't be reached, or sent a bad body.
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Riot request failed.",
                detail: "Couldn't get the rank from Riot. Try again later.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // HttpClient timed out (the caller didn't cancel).
            return Problem(
                statusCode: StatusCodes.Status504GatewayTimeout,
                title: "Riot request timed out.",
                detail: "Riot took too long to respond. Try again later.");
        }
    }

    private static string QueueName(LeagueQueue queue) => queue == LeagueQueue.Solo ? "Solo/Duo" : "Flex";
}

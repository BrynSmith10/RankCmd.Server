using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RankCmd.Server.Riot.Player.Services;

namespace RankCmd.Server.Riot.Player.Controllers;

[ApiController]
[Route("v1/riot/{gameName}/{tagLine}")]
public class RiotPlayerController(IRiotPlayerService riotPlayerService) : ControllerBase
{
    // GET v1/riot/{gameName}/{tagLine}/exists
    // The Riot ID "Hide on bush#KR1" is gameName "Hide on bush", tagLine "KR1".
    [HttpGet("exists")]
    public async Task<IActionResult> CheckPlayer(string gameName, string tagLine, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(gameName) || string.IsNullOrWhiteSpace(tagLine))
            return BadRequest("Game name and tag line are required.");

        try
        {
            var account = await riotPlayerService.GetAccountAsync(gameName, tagLine, cancellationToken);

            // When found, echo Riot's own spelling/casing of the Riot ID.
            return Ok(new
            {
                gameName = account?.GameName ?? gameName,
                tagLine = account?.TagLine ?? tagLine,
                exists = account is not null
            });
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            // Riot answered with an unexpected status (401, 429, 5xx, ...), couldn't be reached, or sent a bad body.
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Riot request failed.",
                detail: "Couldn't get the player from Riot. Try again later.");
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
}

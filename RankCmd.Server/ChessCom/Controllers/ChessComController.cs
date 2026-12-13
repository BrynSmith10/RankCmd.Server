using Microsoft.AspNetCore.Mvc;
using RankCmd.Server.ChessCom.Dtos;
using RankCmd.Server.ChessCom.Services;

namespace RankCmd.Server.ChessCom.Controllers;

[ApiController]
[Route("v1/chesscom/{username}")]
public class ChessComController(IChessComService chessComService) : ControllerBase
{
    // GET v1/chesscom/{username}/exists
    [HttpGet("exists")]
    public async Task<IActionResult> CheckPlayer(string username, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(username))
            return BadRequest("Username is required.");

        try
        {
            var exists = await chessComService.CheckPlayerAsync(username, cancellationToken);
            return Ok(new { username, exists });
        }
        catch (HttpRequestException)
        {
            // Chess.com answered with an unexpected status (429, 5xx, ...) or couldn't be reached.
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Chess.com request failed.",
                detail: "Couldn't check the player on Chess.com. Try again later.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // HttpClient timed out (the caller didn't cancel).
            return Problem(
                statusCode: StatusCodes.Status504GatewayTimeout,
                title: "Chess.com request timed out.",
                detail: "Chess.com took too long to respond. Try again later.");
        }
    }

    // GET v1/chesscom/{username}/{rankType}  (rankType: rapid | blitz | bullet | daily)
    [HttpGet("{rankType}")]
    public IActionResult GetRank(string username, ChessRankType rankType)
    {
        if (string.IsNullOrWhiteSpace(username))
            return BadRequest("Username is required.");

        // Placeholder response until a ChessCom service is wired up.
        return Ok(new { username, rankType, rating = 1200 });
    }
}

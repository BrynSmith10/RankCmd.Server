using System.Text.Json;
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

        return await CallChessComAsync(async () =>
        {
            var exists = await chessComService.CheckPlayerAsync(username, cancellationToken);
            return Ok(new { username, exists });
        }, cancellationToken);
    }

    // GET v1/chesscom/{username}/{rankType}            current rating
    // GET v1/chesscom/{username}/{rankType}?peak=true  best-ever rating
    // rankType: rapid | blitz | bullet | daily (case-insensitive)
    [HttpGet("{rankType}")]
    public async Task<IActionResult> GetRank(
        string username, ChessRankType rankType, [FromQuery] bool peak, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(username))
            return BadRequest("Username is required.");

        return await CallChessComAsync(async () =>
        {
            var result = await chessComService.GetRankAsync(username, rankType, peak, cancellationToken);
            return result.Status switch
            {
                ChessComRankStatus.Found => Ok(result.Rating),
                ChessComRankStatus.PlayerNotFound => Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Player not found.",
                    detail: $"There's no Chess.com account named '{username}'."),
                _ => Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "No rating.",
                    detail: $"{username} has no {(peak ? "peak " : "")}{rankType.ToString().ToLowerInvariant()} rating on Chess.com.")
            };
        }, cancellationToken);
    }

    /// <summary>Runs a Chess.com call and turns upstream failures into 502/504 problem responses.</summary>
    private async Task<IActionResult> CallChessComAsync(
        Func<Task<IActionResult>> action, CancellationToken cancellationToken)
    {
        try
        {
            return await action();
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            // Chess.com answered with an unexpected status (429, 5xx, ...), couldn't be reached, or sent a bad body.
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Chess.com request failed.",
                detail: "Couldn't get the player from Chess.com. Try again later.");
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
}

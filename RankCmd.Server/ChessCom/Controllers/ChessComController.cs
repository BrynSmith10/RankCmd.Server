using Microsoft.AspNetCore.Mvc;
using RankCmd.Server.ChessCom.Dtos;
using RankCmd.Server.ChessCom.Services;

namespace RankCmd.Server.ChessCom.Controllers;

[ApiController]
[Route("v1/chesscom/{username}")]
public class ChessComController(IChessComService chessComService) : ControllerBase
{
    // GET v1/chesscom/{username}/ping
    [HttpGet("ping")]
    public IActionResult Ping() => Ok(new { message = "pong" });

    // GET v1/chesscom/{username}/exists
    [HttpGet("exists")]
    public async Task<IActionResult> CheckPlayer(string username, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(username))
            return BadRequest("Username is required.");

        var exists = await chessComService.CheckPlayerAsync(username, cancellationToken);
        return Ok(new { username, exists });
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

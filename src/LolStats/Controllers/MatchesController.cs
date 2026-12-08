using LolStats.Clients;
using Microsoft.AspNetCore.Mvc;
using LolStats.DTOs;

namespace LolStats.Controllers;

[ApiController]
[Route("api/matches")]
public class MatchesController : ControllerBase
{
    private readonly RiotApiClient _riotApiClient;

    public MatchesController(RiotApiClient riotApiClient)
    {
        _riotApiClient = riotApiClient;
        
    }

    [HttpGet("{matchId}")]
    public async Task<ActionResult<MatchDto>> GetMatch(string matchId)
    {
        var match = await _riotApiClient.GetMatchAsync(matchId);

        if (match == null)
        {
            return NotFound();
        }
        return Ok(match);
        
    }
}

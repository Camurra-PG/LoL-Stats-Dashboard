using LolStats.Clients;
using LolStats.DTOs;
using LolStats.Models;
using LolStats.Services;
using Microsoft.AspNetCore.Mvc;

namespace LolStats.Controllers;

[ApiController]
[Route("api/players")]
public class PlayersController : ControllerBase
{
    
    private readonly RiotApiClient _riotApiClient;
    private readonly MatchService _matchService;

    public PlayersController(RiotApiClient riotApiClient, MatchService matchService)
    {
        _riotApiClient = riotApiClient;
        _matchService = matchService;
        
    }

    [HttpGet("{gameName}/{tagLine}")]
    public async Task<ActionResult<AccountDto>> GetAccount(string gameName, string tagLine)
    {
        var account = await _riotApiClient.GetAccountAsync(gameName, tagLine);
        if  (account == null)
        {
            return NotFound();
        }
        return account;
    }

    [HttpGet("{gamename}/{tagLine}/matches")]
    public async Task<ActionResult<List<string>>> GetMatches(string gameName, string tagLine, int count = 20)
    {
        var account = await _riotApiClient.GetAccountAsync(gameName, tagLine);

        if (account == null)
        {
            return NotFound();
        }

        var matchIds = await _riotApiClient.GetMatchIdsAsync(account.puuid, count);
        return Ok(matchIds);

    }

    [HttpGet("{gamename}/{tagLine}/history")]
    public async Task<ActionResult<List<Match>>> GetMatchHistory(string gameName, string tagLine, int count = 5)
    {
        var account = await _riotApiClient.GetAccountAsync(gameName, tagLine);

        if (account == null)
        {
            return NotFound();
        }
        
        var matches = await _matchService.GetRecentMatchesAsync(account.puuid, count);
        return Ok(matches);
    }
    
    
}
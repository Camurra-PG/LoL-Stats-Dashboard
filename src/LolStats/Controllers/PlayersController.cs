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
    
    private readonly IRiotApiClient _riotApiClient;
    private readonly PlayerStatsService _playerStatsService;

    public PlayersController(IRiotApiClient riotApiClient, PlayerStatsService playerStatsService)
    {
        _riotApiClient = riotApiClient;
        _playerStatsService = playerStatsService;
        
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

    [HttpGet("{gameName}/{tagLine}/matches")]
    public async Task<ActionResult<List<string>>> GetMatches(string gameName, string tagLine, int count = 20)
    {
        var account = await _riotApiClient.GetAccountAsync(gameName, tagLine);

        if (account == null)
        {
            return NotFound();
        }

        var matchIds = await _riotApiClient.GetMatchIdsAsync(account.Puuid, count);
        return Ok(matchIds);

    }

    [HttpGet("{gameName}/{tagLine}/history")]
    public async Task<ActionResult<List<PlayerMatchDto>>> GetMatchHistory(string gameName, string tagLine, int count = 5, int? queueId = null)
    {
        var account = await _riotApiClient.GetAccountAsync(gameName, tagLine);

        if (account == null)
        {
            return NotFound();
        }
        
        var matches = await _playerStatsService.GetPlayerMatchesAsync(account, count, queueId);
        return Ok(matches);
    }

    [HttpGet("{gameName}/{tagLine}/stats")]
    public async Task<ActionResult<PlayerStatsDto>> GetPlayerStats(string gameName, string tagLine, int count = 5, int? queueId = null)
    {
        var account = await _riotApiClient.GetAccountAsync(gameName, tagLine);

        if (account == null)
        {
            return NotFound();
        }
        var stats = await _playerStatsService.GetPlayerStatsAsync(account, count, queueId);
        return Ok(stats);
    }
    
    
}
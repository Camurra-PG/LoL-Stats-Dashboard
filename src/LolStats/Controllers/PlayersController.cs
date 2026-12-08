using LolStats.Clients;
using LolStats.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace LolStats.Controllers;

[ApiController]
[Route("api/players")]
public class PlayersController : ControllerBase
{
    
    private readonly RiotApiClient _riotApiClient;

    public PlayersController(RiotApiClient riotApiClient)
    {
        _riotApiClient = riotApiClient;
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
    
    
}
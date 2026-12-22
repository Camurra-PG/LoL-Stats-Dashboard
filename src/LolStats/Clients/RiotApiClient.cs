using System.Net;
using LolStats.DTOs;

namespace LolStats.Clients;

public class RiotApiClient : IRiotApiClient
{
    
    private readonly HttpClient _httpClient;
    
    public RiotApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    public async Task<AccountDto?> GetAccountAsync(string gameName, string tagLine)
    {
        var escapedName = Uri.EscapeDataString(gameName);
        var escapedTag = Uri.EscapeDataString(tagLine);
        var url = $"riot/account/v1/accounts/by-riot-id/{escapedName}/{escapedTag}";

        var response = await _httpClient.GetAsync(url);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        
        return await response.Content.ReadFromJsonAsync<AccountDto>();


    }

    public async Task<List<string>> GetMatchIdsAsync(string puuid, int count, int? queueId = null)
    {
        var url = $"lol/match/v5/matches/by-puuid/{puuid}/ids?start=0&count={count}";

        if (queueId != null)
        {
            url += $"&queue={queueId}";
        }
        var response = await _httpClient.GetAsync(url);

        
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<string>>() ?? [];

    }   

    public async Task<MatchDto?> GetMatchAsync(string matchId)
    {
        var url = $"lol/match/v5/matches/{matchId}";
        var response = await _httpClient.GetAsync(url);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<MatchDto>();
    }
    
}